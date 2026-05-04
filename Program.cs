using PuppeteerSharp;
using PuppeteerSharp.Media;

try
{
	var chromiumPath = Environment.GetEnvironmentVariable("PdfEngine__ChromiumPath");

	if (string.IsNullOrWhiteSpace(chromiumPath))
	{
		throw new InvalidOperationException("Chromium path was not configured.");
	}

	var browser = await Puppeteer.LaunchAsync(new LaunchOptions
	{
		Headless = true,
		ExecutablePath = chromiumPath,
		Args =
		[
			"--no-sandbox",
			"--disable-setuid-sandbox",
			"--disable-dev-shm-usage"
		]
	});

	await using var page = await browser.NewPageAsync();

	await page.SetContentAsync("<h1>Hello, World!</h1>");

	var pdf = await page.PdfDataAsync(new PdfOptions
	{
		Format = PaperFormat.A4,
		PrintBackground = true
	});

	await browser.CloseAsync();

	var result = pdf;

	Console.WriteLine($"PDF generated successfully! Size: {pdf.Length} bytes");
}
catch (Exception ex)
{
	Console.WriteLine($"Error: {ex.GetType().Name}");
	Console.WriteLine($"Message: {ex.Message}");
	Console.WriteLine($"Stack: {ex.StackTrace}");
	throw;
}


