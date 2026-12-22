using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace SFA.DAS.EmployerAccounts.Services;

public class PdfService : AzureServiceBase<string, PdfService>, IPdfService
{
    public override string ConfigurationName => "legal-agreements";
    public sealed override ILogger<PdfService> Logger { get; set; }

    public PdfService(
        ILogger<PdfService> logger,
        IConfiguration configuration) 
        : base(configuration)
    {
        Logger = logger;
    }

    public async Task<MemoryStream> SubstituteValuesForPdf(string fileName)
    {
        var returnValue = await SubstituteValuesForPdf(fileName, new Dictionary<string, string>());
        return returnValue;
    }

    public async Task<MemoryStream> SubstituteValuesForPdf(string fileName, Dictionary<string,string> valuesToSubstitute )
    {
        var pdfStream = await StreamDataFromBlobStorage(ConfigurationName, fileName);
            
        await SetPdfLicense();

        var pdfDocument = new Document(pdfStream);

        foreach (var key in valuesToSubstitute)
        {

            var textFragmentAbsorber = new TextFragmentAbsorber($"__{key.Key}__")
            {
                TextSearchOptions = new TextSearchOptions(true)
            };

            pdfDocument.Pages[1].Accept(textFragmentAbsorber);

            // Get the extracted text fragments
            var textFragmentCollection = textFragmentAbsorber.TextFragments;

            // Loop through the fragments
            foreach (TextFragment textFragment in textFragmentCollection)
            {
                // Update text and other properties
                textFragment.Text = key.Value;
                textFragment.TextState.FontStyle = FontStyles.Bold;
            }
        }
            
        var streamOutput = new MemoryStream();
        pdfDocument.Save(streamOutput);

        return streamOutput;
    }

    private async Task SetPdfLicense()
    {
        using (var licenseStream = await StreamDataFromBlobStorage(ConfigurationName, "Aspose.Pdf.lic"))
        {
            var license = new License();
            licenseStream.Position = 0;
            license.SetLicense(licenseStream);
        }
    }
}