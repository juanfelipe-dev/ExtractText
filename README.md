# ExtractText Demo

This is a minimal ASP.NET Core sample demonstrating how to upload a JPG/PNG/PDF file, extract text using OCR or PDF parsing, and display the results in a web UI.

## Features

- Upload image files (JPEG, PNG, BMP, TIFF) or PDF documents
- Use Tesseract OCR for image text extraction
- Use PdfPig to read text from PDFs (no external API, exe, or installation required)
- Simple MVC UI

## Setup

1. Ensure you have .NET 8 SDK installed on your machine.
2. Place the Tesseract `*.traineddata` files you need under `wwwroot/tessdata` (at least `eng.traineddata`). You can download data from the official tessdata repository.

```bash
# from project root
mkdir -p wwwroot/tessdata
# copy eng.traineddata into that folder
```

3. Restore packages and run the app:

```bash
dotnet restore
dotnet run
```

4. Open browser at `https://localhost:5001` (or output URL). The default route is `/Ocr/Index`.

---

### Deploying to Render.com

Render hosts .NET apps using `dotnet` commands. Add the following **Start Command** in your Render service settings:

```bash
# ensure the app listens on the port Render provides via PORT environment variable
dotnet run --urls "http://0.0.0.0:$PORT"
```

Render will set the `PORT` environment variable automatically. Make sure the project is pushed to a Git repository that Render can access (GitHub/GitLab/Bitbucket).

## Integration

- Copy `OcrController` and its view into your existing ASP.NET Core project.
- Add the NuGet references shown in the `.csproj` above.
- Ensure `wwwroot/tessdata` contains your language files.
- Modify route or UI as needed.

## Notes

- OCR operates purely in managed code with the Tesseract NuGet package, no external executables or services are called.
- PDF text extraction works for digital PDFs. Scanned PDFs require OCR, which you could render to images and pass into Tesseract similarly.
