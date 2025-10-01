namespace TestProject2;
using _2_14fi_fileRead;

public class Tests
{
    List<Car> allCar = new();
    //NUnit 3
    [SetUp]
    public void Setup()
    {
        //initialize list
        allCar.Add(new Car(["Honda", "Civic", "1992", "125"]));
        allCar.Add(new Car(["Honda", "Accord", "1992", "136"]));
        allCar.Add(new Car(["Honda", "Integra", "1992", "190"]));
    }

    [Test]//innét tudja hogy ez egy teszt amit futtatni kell
    public void StrongestCarTest()
    {
        Assert.AreEqual(allCar[2], Program.StrongestCar(allCar));
    }

    [Test]//innét tudja hogy ez egy teszt amit futtatni kell
    public void Test2()
    {
        //az elsõ szám nagyobb mint a második
        Assert.Greater(10,8);
    }
    [Test]//innét tudja hogy ez egy teszt amit futtatni kell
    public void Test3()
    {
        //az elsõ szám nagyobb mint a második
        Assert.IsEmpty(new List<string>() { "alma" });
    }
}