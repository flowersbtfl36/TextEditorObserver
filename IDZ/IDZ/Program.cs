using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;


interface IObserver
{
    void Update(string message);
}

interface IObservable
{
    void Register(IObserver observer);
    void UnRegister(IObserver observer);
    void Notify(string message);
}

class FileObserver : IObserver
{
    public void Update(string message)
    {
        Console.WriteLine("НОВЕ СПОВІЩЕННЯ: " + message);
    }
}


class TextEditor: IObservable
{
    private List<IObserver> observers = new List<IObserver>();
    public string Content { get; set; } = "";

    public void Register(IObserver observer) => observers.Add(observer);
    public void UnRegister(IObserver observer) => observers.Remove(observer);

    public void Notify(string message)
    {
        foreach (var obs in observers)
        {
            obs.Update(message);
        }
    }

    public void Append(string text)
    {
        Content += text + "\n";

        //Розбиваємо текст на частини, пусті частини не враховуємо
        string[] parts = text.Split(new char[] { ' ', ',', '.', ';', ':', '!', '?' },
            StringSplitOptions.RemoveEmptyEntries);


        foreach (var p in parts)
        {
            if(double.TryParse(p, out double number))
            {
                Notify($"Введено нове ДІЙСНЕ число: {number}");
            }
        }
    }

    public void Save(ISaver saver, string path)
    {
        saver.Save(path, Content);
        Notify($"Дані у файлі: {path} оновлено."); 
    }
}


interface ILoader{
    string Load(string path);
}

interface ISaver
{
    void Save(string path, string content);

}

interface IFileFactory
{
    ILoader CreateLoader();
    ISaver CreateSaver();
}

class HTMLLoader : ILoader
{
    public string Load(string path)
    {
        string text = File.ReadAllText(path);
        text = Regex.Replace(text, "<(?!p|br).*?>", "");
        //НЕ <p> або <br> - замінити на порожнє місце

        text = text.Replace("<p>", "\n");
        text = text.Replace("<br>", "\n"); //на н п та бр

        return text.Trim();
        //підрізаємо
    }
}

class TXTLoader : ILoader
{
    public string Load(string path)
    {
        return File.ReadAllText(path);
    }
}

class BINLoader : ILoader
{
    public string Load(string path)
    {
        byte[] data = File.ReadAllBytes(path);
        return Encoding.UTF8.GetString(data);
    }
}

class HTMLSaver : ISaver
{
    public void Save(string path, string content)
    {
        File.WriteAllText(path, content);
    }
}


class TXTSaver : ISaver
{
    public void Save(string path, string content)
    {
        File.WriteAllText(path, content);
    }
}

class BINSaver : ISaver
{
    public void Save(string path, string content)
    {
        byte[] data = Encoding.UTF8.GetBytes(content);
        File.WriteAllBytes(path, data);
    }
}


class HTMLFactory : IFileFactory
{
    public ILoader CreateLoader() => new HTMLLoader();
    public ISaver CreateSaver() => new HTMLSaver();
}


class TXTFactory : IFileFactory
{
    public ILoader CreateLoader() => new TXTLoader();
    public ISaver CreateSaver() => new TXTSaver();
}

class BINFactory : IFileFactory
{
    public ILoader CreateLoader() => new BINLoader();
    public ISaver CreateSaver() => new BINSaver();
}


class FileFactoryProducer
{
    public static IFileFactory GetFactory(string path)
    {
        string ext = Path.GetExtension(path).ToLower();

        return ext switch
        {
            ".html" => new HTMLFactory(),
            ".txt" => new TXTFactory(),
            ".bin" => new BINFactory(),
            _ => throw new NotSupportedException("Unsupported file format: " +ext) //_ default case;
        };
    }
}


class Program
{
    static void Main()
    {
        Console.WriteLine("Please, enter file path! : ");
        string path = Console.ReadLine();

        //factory
        IFileFactory factory = FileFactoryProducer.GetFactory(path);

        ILoader loader = factory.CreateLoader();    
        ISaver saver = factory.CreateSaver();

        //observer and editor
        TextEditor editor = new TextEditor();
        editor.Register(new FileObserver());

        //file load
        string initial = loader.Load(path);
        editor.Append(initial);
        Console.WriteLine("\n___ LOADED CONTENT: ___");
        Console.WriteLine(initial);


        Console.WriteLine("\nEnter text to append. Type SAVE to save and exit!");

        while (true)
        {
            string input = Console.ReadLine();

            if (input.Trim().ToUpper() == "SAVE")
                break;

            editor.Append(input);
        }

        string savePath = Path.Combine(
            Path.GetDirectoryName(path)!,
            Path.GetFileNameWithoutExtension(path) + "_copy" + Path.GetExtension(path));
   
        editor.Save(saver, savePath);

        Console.WriteLine("Saved to" + savePath);
    
    }   
}