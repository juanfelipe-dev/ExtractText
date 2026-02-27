// Example ASP.NET Core MVC controller for extracting text from images/PDF
// Requires NuGet packages: Tesseract (https://www.nuget.org/packages/Tesseract/)
//                              UglyToad.PdfPig (https://www.nuget.org/packages/UglyToad.PdfPig/)
// Put traineddata files under wwwroot/tessdata (e.g. eng.traineddata)

using System.IO;
using System.Drawing;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Tesseract;
using UglyToad.PdfPig;
using UglyToad.PdfPig.Content;

namespace YourApp.Controllers
{
    public class OcrController : Controller
    {
        // GET: /Ocr/
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            string extracted = string.Empty;

            if (file != null && file.Length > 0)
            {
                var ext = Path.GetExtension(file.FileName).ToLowerInvariant();

                if (ext == ".pdf")
                {
                    // For PDF simply pull text - no OCR required unless PDF is scanned image
                    using var ms = new MemoryStream();
                    await file.CopyToAsync(ms);
                    ms.Position = 0;

                    using (var pdf = PdfDocument.Open(ms))
                    {
                        foreach (var page in pdf.GetPages())
                        {
                            extracted += page.Text + "\n";
                        }
                    }
                }
                else if (ext == ".jpg" || ext == ".jpeg" || ext == ".png" || ext == ".bmp" || ext == ".tiff")
                {
                    // Image OCR
                    using var img = Image.FromStream(file.OpenReadStream());

                    // ensure the tessdata folder is reachable
                    using var engine = new TesseractEngine(Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "tessdata"), "eng", EngineMode.Default);
                    using var pix = PixConverter.ToPix((Bitmap)img);
                    using var pageOcr = engine.Process(pix);
                    extracted = pageOcr.GetText();
                }
                else
                {
                    extracted = "Unsupported file type";
                }
            }

            ViewBag.ExtractedText = extracted;
            return View("Index");
        }
    }
}
