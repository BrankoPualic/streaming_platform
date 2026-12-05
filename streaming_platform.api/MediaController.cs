using Microsoft.AspNetCore.Mvc;

namespace streaming_platform.api;

[ApiController]
[Route("api/[controller]")]
public class MediaController(IMediaRepository mediaRepository) : ControllerBase
{
	[HttpPost("prepare-upload")]
	public async Task<IActionResult> PrepareUpload([FromQuery] string name)
	{
		if (string.IsNullOrWhiteSpace(name))
			return BadRequest("Media name is required");

		var mediaId = await mediaRepository.PrepareMediaUploadAsync(name);

		return Ok(new
		{
			Id = mediaId,
			Name = name,
			Message = "Media upload prepared successfully"
		});
	}
}