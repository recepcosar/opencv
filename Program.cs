using System.Net.Http;
using OpenCvSharp;

const string cascadeFileName = "haarcascade_frontalface_default.xml";
var cascadePath = Path.Combine(AppContext.BaseDirectory, "Assets", cascadeFileName);

try
{
    await EnsureCascadeFileAsync(cascadePath);
}
catch (Exception ex)
{
    Console.WriteLine($"Cascade dosyası hazırlanırken hata oluştu: {ex.Message}");
    return;
}

using var capture = new VideoCapture(0);
if (!capture.IsOpened())
{
    Console.WriteLine("Kamera açılamadı. Lütfen bağlı olduğundan emin ol.");
    return;
}

using var cascade = new CascadeClassifier(cascadePath);
using var window = new Window("OpenCV Nesne Tanıma");
using var frame = new Mat();

Console.WriteLine("Kamera başlatıldı. Çıkmak için pencere odaklıyken 'ESC' ya da 'q' tuşuna bas.");

while (true)
{
    if (!capture.Read(frame) || frame.Empty())
    {
        Console.WriteLine("Kameradan görüntü alınamadı.");
        break;
    }

    using var gray = new Mat();
    Cv2.CvtColor(frame, gray, ColorConversionCodes.BGR2GRAY);
    Cv2.EqualizeHist(gray, gray);

    var faces = cascade.DetectMultiScale(
        image: gray,
        scaleFactor: 1.1,
        minNeighbors: 4,
        flags: HaarDetectionTypes.ScaleImage,
        minSize: new Size(30, 30));

    foreach (var face in faces)
    {
        Cv2.Rectangle(frame, face, Scalar.FromRgb(0, 255, 0), 2);
        Cv2.PutText(frame, "Face", new Point(face.X, face.Y - 10),
            HersheyFonts.HersheySimplex, 0.5, Scalar.FromRgb(255, 0, 0), 1);
    }

    window.ShowImage(frame);
    var key = Cv2.WaitKey(1);
    if (key == 27 || key == 'q')
    {
        break;
    }
}

static async Task EnsureCascadeFileAsync(string cascadePath)
{
    if (File.Exists(cascadePath))
    {
        return;
    }

    var directory = Path.GetDirectoryName(cascadePath);
    if (!string.IsNullOrEmpty(directory))
    {
        Directory.CreateDirectory(directory);
    }

    var cascadeUrl = "https://raw.githubusercontent.com/opencv/opencv/master/data/haarcascades/haarcascade_frontalface_default.xml";

    using var httpClient = new HttpClient();
    var cascadeBytes = await httpClient.GetByteArrayAsync(cascadeUrl);
    await File.WriteAllBytesAsync(cascadePath, cascadeBytes);
}
