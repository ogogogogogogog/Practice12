namespace Practice12;

public class Book
{
    private readonly string _isbn;

    public string ISBN => _isbn;

    public string Title { get; set; }
    public string Author { get; set; }

    public Book(string isbn, string title, string author)
    {
        _isbn = isbn;
        Title = title;
        Author = author;
    }

    public void ShowInfo()
    {
        Console.WriteLine($"ISBN: {ISBN}, Title: {Title}, Author: {Author}");
    }
}
