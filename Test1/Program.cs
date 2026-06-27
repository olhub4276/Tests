using System.Globalization;
using System.Drawing;
using System.Drawing.Imaging;

var folderPath = @"C:\Users\alexe\OneDrive\Зображення\Знімки екрана"; 

var imageFiles = Directory.GetFiles(folderPath, "*.*", SearchOption.TopDirectoryOnly);
foreach (var file in imageFiles)
{
    var extension = Path.GetExtension(file).ToLower();
    if (extension != ".jpg" && extension != ".jpeg" && extension != ".png") continue;

    DateTime dateTaken = GetDateTaken(file) ?? File.GetLastWriteTime(file);
    var newName = dateTaken.ToString("yyyy-MM-dd_HHmmss");
    var newFilePath = Path.Combine(folderPath, newName + extension);

    // Handle duplicates
    var counter = 1;
    while (File.Exists(newFilePath))
    {
        newFilePath = Path.Combine(folderPath, $"{newName}_{counter}{extension}");
        counter++;
    }

    File.Move(file, newFilePath);
    Console.WriteLine($"Renamed: {Path.GetFileName(file)} -> {Path.GetFileName(newFilePath)}");
}

Console.WriteLine("Done.");

static DateTime? GetDateTaken(string path)
{
    try
    {
        using (var image = Image.FromFile(path))
        {
            const int PropertyTagExifDTOrig = 0x9003;
            if (image.PropertyIdList.Contains(PropertyTagExifDTOrig))
            {
                PropertyItem propItem = image.GetPropertyItem(PropertyTagExifDTOrig);
                string dateTakenStr = System.Text.Encoding.ASCII.GetString(propItem.Value).Trim();
                // Format: "YYYY:MM:DD HH:MM:SS"
                if (DateTime.TryParseExact(dateTakenStr, "yyyy:MM:dd HH:mm:ss", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out DateTime dateTaken))
                {
                    return dateTaken;
                }
            }
        }
    }
    catch
    {
        // Ignore unreadable files
    }
    return null;
}

