using ImageCompresserApi.Data;
using Microsoft.AspNetCore.Mvc;


[ApiController]
[Route("api/[controller]")]
public class ImagesController : ControllerBase
{
    private readonly ImageService _imageService;
    private readonly ImageRepository _imageRepository;

    public ImagesController(ImageService imageService, ImageRepository imageRepository)
    {
        _imageService = imageService;
        _imageRepository = imageRepository;
    }

    [HttpPost]
    public async Task<IActionResult> Upload(IFormFile file)
    {
        if (file == null || file.Length == 0)
            return BadRequest("No file uploaded.");

        // Validate file type (only allow JPG/PNG)
        var allowedTypes = new[] { "image/jpeg", "image/png" };
        if (!allowedTypes.Contains(file.ContentType))
            return BadRequest("Only JPG and PNG files are allowed.");

        // Convert IFormFile to byte[]
        using var ms = new MemoryStream();
        await file.CopyToAsync(ms);
        var imageBytes = ms.ToArray();

        // Compress and resize
        var compressedBytes = await _imageService.CompressAndResizeAsync(imageBytes);

        // Save to DB
        var id = await _imageRepository.SaveImageAsync(compressedBytes);

        return Ok(new { Message = "Image uploaded successfully", ImageId = id });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetImage(int id)
    {
        var imageBytes = await _imageRepository.GetImageByIdAsync(id);
        if (imageBytes == null)
            return NotFound();

        // Return as file so Postman/browser can render it
        return File(imageBytes, "image/jpeg");
    }
}
