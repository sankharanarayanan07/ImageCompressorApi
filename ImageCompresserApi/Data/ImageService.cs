using SixLabors.ImageSharp; //core library for working with images
using SixLabors.ImageSharp.Processing; //for image processing operations like resizing
using SixLabors.ImageSharp.Formats.Jpeg; //for saving images in JPEG format with compression options

public class ImageService
{
    public async Task<byte[]> CompressAndResizeAsync(byte[] imageBytes) //async Task<byte[]> → asynchronous method that returns a byte[]
    {
        using var inputStream = new MemoryStream(imageBytes); //Converts the byte array into a MemoryStream so it can be read by ImageSharp
        using var image = await Image.LoadAsync(inputStream); //loads the image into memory as an Image object

        image.Mutate(x => x.Resize(new ResizeOptions
        {
            Mode = ResizeMode.Max,
            Size = new Size(800, 600)
        })); // Resize to max 800x600

        using var ms = new MemoryStream(); //creates a new MemoryStream to hold the compressed image data
        await image.SaveAsJpegAsync(ms, new JpegEncoder { Quality = 75 }); // saves the image into the stream as JPEG.
        return ms.ToArray();
    }
}

/* A MemoryStream in .NET is a special type of stream that stores data in memory (RAM) instead of on disk.
 * You already have data in memory (like an uploaded image).
   You want to avoid temporary files.
   you need fast, in-memory processing.
 */