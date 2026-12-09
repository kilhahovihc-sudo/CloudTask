
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Microsoft.AspNetCore.Mvc;

namespace CloudTask.Controllers;

[ApiController]
[Route("api/files")]
public class FilesController : ControllerBase
{
    private readonly BlobContainerClient _container;

    public FilesController(BlobServiceClient client)
    {
        _container = client.GetBlobContainerClient("attachments");
    }

    [HttpPost]
    [RequestSizeLimit(6 * 1024 * 1024)]
    public async Task<IActionResult> Upload(
        [FromForm] IFormFile file, CancellationToken ct)
    {
        if (file.Length == 0 || file.Length > 5 * 1024 * 1024)
            return BadRequest("File must be between 1 byte and 5 MB");

        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();

        if (ext is not (".txt" or ".pdf" or ".png" or ".jpg"))
            return BadRequest("Unsupported extension");

        await _container.CreateIfNotExistsAsync(
            PublicAccessType.None, cancellationToken: ct);

        var name = Guid.NewGuid().ToString("N") + ext;
        var blob = _container.GetBlobClient(name);

        await using var stream = file.OpenReadStream();

        await blob.UploadAsync(stream, new BlobUploadOptions
        {
            HttpHeaders = new BlobHttpHeaders
            {
                ContentType = "application/octet-stream"
            }
        }, ct);

        return CreatedAtAction(nameof(Download), new { name },
            new { name, size = file.Length });
    }

    [HttpGet]
    public async Task<IActionResult> List(CancellationToken ct)
    {
        var names = new List<string>();

        if (!(await _container.ExistsAsync(ct)).Value)
            return Ok(names);

        await foreach (var item in _container.GetBlobsAsync(
            cancellationToken: ct))
            names.Add(item.Name);

        return Ok(names);
    }

    [HttpGet("{name}")]
    public async Task<IActionResult> Download(
        string name, CancellationToken ct)
    {
        var blob = _container.GetBlobClient(name);

        try
        {
            var result = await blob.DownloadStreamingAsync(
                cancellationToken: ct);

            return File(result.Value.Content,
                "application/octet-stream", name);
        }
        catch (Azure.RequestFailedException ex) when (ex.Status == 404)
        {
            return NotFound();
        }
    }

    [HttpDelete("{name}")]
    public async Task<IActionResult> Delete(
        string name, CancellationToken ct)
    {
        var blob = _container.GetBlobClient(name);

        var deleted = await blob.DeleteIfExistsAsync(
            cancellationToken: ct);

        return deleted.Value ? NoContent() : NotFound();
    }
}
