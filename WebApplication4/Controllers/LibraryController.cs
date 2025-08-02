using Microsoft.AspNetCore.Mvc;

public class LibraryController : Controller
{
    public IActionResult Index()
    {
        var books = new List<Book>
        {
            new Book { Title = "LOTR", Author = "J.R.R. Tolkien", Genre = "Kids", IsAvailable = true },
            new Book { Title = "Harry Puto", Author = "H.K Rowling", Genre = "Scifi", IsAvailable = true },
            new Book { Title = "DDS: Anthology", Author = "J.R.R. Abante", Genre = "Kids", IsAvailable = true },
            new Book { Title = "Iron Man", Author = "J.R. Mustafa", Genre = "Horror", IsAvailable = true },
            new Book { Title = "Marvelous", Author = "Hulk Hogan", Genre = "Educational", IsAvailable = true },
            new Book { Title = "Prince of Darkness", Author = "Ozzy Osbourne", Genre = "Kids", IsAvailable = true }
        };

        return View(books);
    }
}
