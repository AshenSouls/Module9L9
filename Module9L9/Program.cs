using System;
using System.Collections.Generic;

public class AudioSystem
{
    public void TurnOn() { Console.WriteLine("Audio system is turned on."); }
    public void SetVolume(int level) { Console.WriteLine($"Audio volume is set to {level}."); }
    public void TurnOff() { Console.WriteLine("Audio system is turned off."); }
}

public class VideoProjector
{
    public void TurnOn() { Console.WriteLine("Video projector is turned on."); }
    public void SetResolution(string resolution) { Console.WriteLine($"Video resolution is set to {resolution}."); }
    public void TurnOff() { Console.WriteLine("Video projector is turned off."); }
}

public class LightingSystem
{
    public void TurnOn() { Console.WriteLine("Lights are turned on."); }
    public void SetBrightness(int level) { Console.WriteLine($"Lights brightness is set to {level}."); }
    public void TurnOff() { Console.WriteLine("Lights are turned off."); }
}

public class HomeTheaterFacade
{
    
    private AudioSystem _audioSys;
    private VideoProjector _projector;
    private LightingSystem _lighting;

    public HomeTheaterFacade(AudioSystem audioSysParam, VideoProjector projectorParam, LightingSystem lightingParam)
    {
        _audioSys = audioSysParam;
        _projector = projectorParam;
        _lighting = lightingParam;
    }

    public void StartMovie()
    {
        Console.WriteLine("Preparing to start the movie...");
        _lighting.TurnOn();
        _lighting.SetBrightness(5);
        _audioSys.TurnOn();
        _audioSys.SetVolume(8);
        _projector.TurnOn();
        _projector.SetResolution("HD");
        Console.WriteLine("Movie started.");
    }

    public void EndMovie()
    {
        Console.WriteLine("Shutting down movie...");
        _projector.TurnOff();
        _audioSys.TurnOff();
        _lighting.TurnOff();
        Console.WriteLine("Movie ended.");
    }
}

public abstract class FileSystemComponent
{
    protected string _componentName;
    public FileSystemComponent(string name) { _componentName = name; }
    public abstract void Display(int depth);
    public virtual void Add(FileSystemComponent component) { throw new NotImplementedException(); }
    public virtual void Remove(FileSystemComponent component) { throw new NotImplementedException(); }
    public virtual FileSystemComponent GetChild(int index) { throw new NotImplementedException(); }
}

public class File : FileSystemComponent
{
    public File(string name) : base(name) { }
    public override void Display(int depth) { Console.WriteLine(new string('-', depth) + " File: " + _componentName); }
}

public class Directory : FileSystemComponent
{
    private List<FileSystemComponent> _items = new List<FileSystemComponent>();
    public Directory(string name) : base(name) { }
    public override void Add(FileSystemComponent component) { _items.Add(component); }
    public override void Remove(FileSystemComponent component) { _items.Remove(component); }
    public override FileSystemComponent GetChild(int index) { return _items[index]; }
    public override void Display(int depth)
    {
        Console.WriteLine(new string('-', depth) + " Directory: " + _componentName);
        foreach (var component in _items) component.Display(depth + 2);
    }
}

class Program
{
    static void Main(string[] args)
    {
        AudioSystem audioSys = new AudioSystem();
        VideoProjector projector = new VideoProjector();
        LightingSystem lighting = new LightingSystem();
        HomeTheaterFacade theaterFacade = new HomeTheaterFacade(audioSys, projector, lighting);
        theaterFacade.StartMovie();
        Console.WriteLine();
        theaterFacade.EndMovie();
        Console.WriteLine();
        Directory rootDir = new Directory("Root");
        File firstFile = new File("File1.txt");
        File secondFile = new File("File2.txt");
        Directory childDir = new Directory("SubDirectory");
        File childFile = new File("SubFile1.txt");
        rootDir.Add(firstFile);
        rootDir.Add(secondFile);
        childDir.Add(childFile);
        rootDir.Add(childDir);
        rootDir.Display(1);
    }
}