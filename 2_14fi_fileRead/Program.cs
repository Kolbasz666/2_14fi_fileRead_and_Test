namespace _2_14fi_fileRead;
using System.Text;

public class Program
{
    static void Main(string[] args)
    {
        List<Car> data = FileRead("adat.txt");
        Console.WriteLine(String.Join('\n',data));
        Console.WriteLine(StrongestCar(data));
        Console.WriteLine(String.Join('\n',data.Where(x => x.year > 2000)));
        Console.WriteLine(data.Count + " darab autó van");
    }
    public static Car StrongestCar(List<Car> data) {
        return data.Where(x => x.power == data.Max(a => a.power)).First();
    }
    static List<Car> FileRead(string fileName) {
        List<Car> lines = new ();

        try
        {
        foreach (string line in File.ReadAllLines(fileName, Encoding.UTF8).Skip(1))
            {
                lines.Add(new Car(line.Split(';')));
            }
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }
        
        return lines;
    }
}
