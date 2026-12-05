using Microsoft.AspNetCore.Mvc;

namespace streaming_platform.api;

[ApiController]
[Route("api/[controller]")]
public class MediaController(IMediaRepository mediaRepository) : ControllerBase
{
	[HttpPost("prepare-upload")]
	public async Task<IActionResult> PrepareUpload([FromQuery] string name, CancellationToken ct)
	{
		if (string.IsNullOrWhiteSpace(name))
			return BadRequest("Media name is required");

		var mediaId = await mediaRepository.PrepareMediaUploadAsync(name, ct);

		return Ok(new
		{
			Id = mediaId,
			Name = name,
			Message = "Media upload prepared successfully."
		});
	}

	[HttpPut("{id:guid}/content")]
	public async Task<IActionResult> Upload(Guid id, CancellationToken ct)
	{
		await mediaRepository.UploadAsync(id, Request.Body, ct);

		return Ok(new
		{
			Id = id,
			Message = "Media uploaded successfully."
		});
	}

	[HttpGet("{id:guid}/content")]
	public async Task Download(Guid id, CancellationToken ct)
	{
		Response.ContentType = "application/octet-stream";

		await mediaRepository.DownloadAsync(id, Response.Body, ct);
	}
}