
interface IDeletable
{
    void Delete();
}

abstract class FileItem : IDeletable
{
    public string Name { get; set; }
    public double Size { get; set; }
    public double BazeOpenSpeed { get; set; }

    public FileItem(string name, double size, double bazeOpenSpeed)
    {
        Name = name;
        Size = size;
        BazeOpenSpeed = bazeOpenSpeed;
    }

    public abstract double CalculateLoadTime();

    public virtual string GetInfo()
    {
        return $"Файл: {Name}, Розмір: {Size}МБ";
    }

    public void Delete()
    {
        Console.WriteLine($"Файл {Name} видалено.");
    }
}

class TextFile : FileItem
{
    public TextFile(string name, double size, double bazeOpenSpeed) : base(name, size, bazeOpenSpeed)
    {
    }

    public override double CalculateLoadTime()
    {
        return BazeOpenSpeed;
    }

    public override string GetInfo()
    {
        return base.GetInfo() + "Тип: ТЕКСТ";
    }
}

class ImageFile : FileItem
{
    public int Resolution { get; set; }
    public ImageFile(string name, double size, double bazeOpenSpeed, int resolution) : base(name, size, bazeOpenSpeed)
    {
        Resolution = resolution;
    }

    public override double CalculateLoadTime()
    {
        return BazeOpenSpeed + (Resolution*0.005);
    }

    public override string GetInfo()
    {
        return base.GetInfo() +$"Тип: Зображення  з роздільною здатністю {Resolution}";
    }
}

class VideoFile : FileItem
{
    public int Time { get; set; }
    public VideoFile(string name, double size, double bazeOpenSpeed, int time) : base(name, size, bazeOpenSpeed)
    {
        Time = time;
    }

    public override double CalculateLoadTime()
    {
        return BazeOpenSpeed + (Time * 0.005);
    }

    public override string GetInfo()
    {
        return base.GetInfo() + $"Тип: Відео  з тривалістю {Time}";
    }
}

class Program
{
    static void Main()
    {
        List<FileItem> files = new List<FileItem>()
        {
            new TextFile("KPI",  100, 3000),
            new TextFile("TIMUR",  100, 2000),
            new TextFile("GURTOZHYTOK",  100, 1000),
            new ImageFile("FOTKA", 1234, 321, 1080),
            new VideoFile("VIDOS", 2345, 432, 10)
        };

        double totalTime = 0;
        double maxTime = 0;
        FileItem slowestFile = null;

        foreach (var file in files)
        {
            Console.WriteLine(file.GetInfo());

            double currentTime = file.CalculateLoadTime();
            Console.WriteLine($"Час обробки: {currentTime} секунд"); 

            totalTime += currentTime;
            if (currentTime > maxTime)
            {
                maxTime = currentTime; 
                slowestFile = file;    
            }
        }

        double averageTime = totalTime / files.Count;
        Console.WriteLine($"Середній час відкриття файлів: {averageTime} секунд");

        Console.WriteLine($"Файл шо завантажується найдовше: {slowestFile.Name} (Час: {maxTime} сек)");
        
        Console.WriteLine("Видаляєм найповільніший файл ");
        slowestFile.Delete();
    }
}
