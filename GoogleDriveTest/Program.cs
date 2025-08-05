using Google.Apis.Auth.OAuth2;
using Google.Apis.Drive.v3;
using Google.Apis.Services;

namespace GoogleDriveTest;

class Program
{
    static async Task Main()
    {
        string fileId = "";
        string destinationFolderId = "";
        string credentialsPath = "";

        try
        {
            var service = CreateDriveService(credentialsPath);
            await CopyFileToFolder(service, fileId, destinationFolderId);
            Console.WriteLine("File copied successfully!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    private static DriveService CreateDriveService(string credentialsPath)
    {
        var credential = GoogleCredential.FromFile(credentialsPath)
            .CreateScoped(DriveService.Scope.Drive);

        return new DriveService(new BaseClientService.Initializer()
        {
            HttpClientInitializer = credential,
            ApplicationName = "Google Drive Test"
        });
    }

    static async Task CopyFileToFolder(DriveService service, string fileId, string destinationFolderId)
    {
        var copyRequest = new Google.Apis.Drive.v3.Data.File
        {
            Parents = new List<string> { destinationFolderId }
        };

        var request = service.Files.Copy(copyRequest, fileId);
        request.SupportsAllDrives = true;
        request.SupportsTeamDrives = true;
        var copiedFile = await request.ExecuteAsync();

        Console.WriteLine($"File copied with new ID: {copiedFile.Id}");
    }
}