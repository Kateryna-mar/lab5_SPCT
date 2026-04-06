using System.Text;

//патерн 1
/*
public class DatabaseConnection
{
    private static DatabaseConnection instance;
    private string connectionString;
    private DatabaseConnection()
    {
        connectionString = "Server=localhost;Database=MyDB;Trusted_Connection=True;";
    }
    public static DatabaseConnection Instance
    {
        get
        {
            if (instance == null)
            {
                instance = new DatabaseConnection();
            }
            return instance;
        }
    }
    public void Connect()
    {
        Console.WriteLine("Підключення до бази даних: " + connectionString);
    }
}

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.WriteLine("Singleton");
        var db1 = DatabaseConnection.Instance;
        var db2 = DatabaseConnection.Instance;

        Console.WriteLine("Один об'єкт: " + object.ReferenceEquals(db1, db2));
        Console.WriteLine("Hash1: " + db1.GetHashCode());
        Console.WriteLine("Hash2: " + db2.GetHashCode());
    }
}

//патерн 2
public class FacebookAPI
{
    public string GetFacebookPosts()
    {
        return "Пости з Facebook";
    }
}
public class TwitterAPI
{
    public string GetTweets()
    {
        return "Твіти з Twitter";
    }
}

public class InstagramAPI
{
    public string GetInstagramPosts()
    {
        return "Пости з Instagram";
    }
}

public interface ISocialMedia
{
    string GetPosts();
}


public class SocialMediaAdapter : ISocialMedia
{
    private readonly object _api;

    public SocialMediaAdapter(object api)
    {
        _api = api;
    }

    public string GetPosts()
    {
        if (_api is FacebookAPI facebook)
        {
            return facebook.GetFacebookPosts();
        }
        else if (_api is TwitterAPI twitter)
        {
            return twitter.GetTweets();
        }
        else if (_api is InstagramAPI instagram)
        {
            return instagram.GetInstagramPosts();
        }
        else
        {
            throw new Exception("Невідомий тип API");
        }
    }
}
class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.WriteLine("Adapter");

        ISocialMedia facebook = new SocialMediaAdapter(new FacebookAPI());
        ISocialMedia twitter = new SocialMediaAdapter(new TwitterAPI());
        ISocialMedia instagram = new SocialMediaAdapter(new InstagramAPI());

        Console.WriteLine(facebook.GetPosts());
        Console.WriteLine(twitter.GetPosts());
        Console.WriteLine(instagram.GetPosts());
    }
}
*/
//патерн 3

public interface IObserver
{
    void Update(string stockName, float price);
}

public class Stock
{
    private List<IObserver> _observers = new List<IObserver>();
    private string _stockName;
    private float _price;

    public Stock(string stockName)
    {
        _stockName = stockName;
    }

    public void AddObserver(IObserver observer)
    {
        _observers.Add(observer);
    }

    public void RemoveObserver(IObserver observer)
    {
        _observers.Remove(observer);
    }

    public void SetPrice(float price)
    {
        _price = price;
        NotifyObservers();
    }

    private void NotifyObservers()
    {
        foreach (var observer in _observers)
        {
            observer.Update(_stockName, _price);
        }
    }
}

public class Investor : IObserver
{
    private string _name;

    public Investor(string name)
    {
        _name = name;
    }

    public void Update(string stockName, float price)
    {
        Console.WriteLine($"{_name} отримав сповіщення: {stockName} = {price}$");
    }
}
// Клієнтський код
class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.WriteLine("Observer");
        Stock stock = new Stock("AAPL");

        Investor investor1 = new Investor("Іван");
        Investor investor2 = new Investor("Марія");

        stock.AddObserver(investor1);
        stock.AddObserver(investor2);

        stock.SetPrice(100);
        stock.SetPrice(120);

        Console.WriteLine("Відписка Івана...\n");
        stock.RemoveObserver(investor1);

        stock.SetPrice(130);
    }
}
