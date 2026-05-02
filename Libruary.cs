// 6
// public class Book
// {
//     public int Id { get; set; }
//     public string Title { get; set; }
//     public string Author { get; set; }

//     public Book(int id, string title, string author)
//     {
//         Id = id;
//         Title = title;
//         Author = author;
//     }

// }
// public interface ILibrary
// {
//     void AddBook(Book book);
//     void DisplayBooks();
//     void UpdateBook(int id, string title, string author);
//     void DeleteBook(int id);
//     Book SearchByTitle(string title);
//     List<Book> SearchByAuthor(string author);

// }
// public class Library
// {
//     List<Book> books = new List<Book>();
//     public void AddBook(int id, string author, string title)
//     {
//         try
//         {
//             books.Add(new Book(id, author, title));
//             System.Console.WriteLine("Book is added");
//         }
//         catch
//         {
//             System.Console.WriteLine("Book is not add");
//         }
//     }

//     public void DisplayBooks()
//     {
//         try
//         {
//             if (books.Count == 0)
//             {
//                 System.Console.WriteLine("Library is empty");
//             }
//             foreach (var book in books)
//             {
//                 System.Console.WriteLine($"Id: {book.Id} Author: {book.Author} Title: {book.Title}");
//             }
//         }
//         catch
//         {
//             System.Console.WriteLine("Error: book not finded");
//         }
//     }
//     public void UpdateBook(int id, string newtitle, string newAuthor)
//     {
//         try
//         {
//             var book = books.Find(b => b.Id == id);
//             book.Title = newtitle;
//             book.Author = newAuthor;
//             System.Console.WriteLine("Book updated succecfully");
//         }
//         catch
//         {
//             System.Console.WriteLine("Book's Id not founded");
//         }
//     }
//     public void DeleteBook(int id)
//     {
//         try
//         {
//             var book = books.Find(b => b.Id == id);
//             books.Remove(book);
//             System.Console.WriteLine("book is removed");
//         }
//         catch
//         {
//             System.Console.WriteLine("Book's Id not founded");
//         }
//     }
//     public Book SearchByTitle(string title)
//     {
//         try
//         {
//             var book = books.Find(x => x.Title == title);
//             return book;
//         }
//         catch
//         {
//             System.Console.WriteLine("Book is not founded");
//             return null;
//         }
//     }
//     public List<Book> SearchByAuthor(string author)
//     {
//         try
//         {
//             var book = books.FindAll(x => x.Author == author);
//             return book;
//         }
//         catch
//         {
//             System.Console.WriteLine("Book is not founded");
//             return new List<Book>();
//         }
//     }
// }



// 5
public class Stack<T>
{
    private List<T> items = new List<T>();

    public void Push(T item)
    {
        items.Add(item);
    }

    public T Pop()
    {
        if (items.Count == 0)
        {
            System.Console.WriteLine("Stack is empty");
        }
        T item = items[items.Count - 1];
        items.RemoveAt(items.Count - 1);
        return item;
    }

    public T Peek()
    {
        if (items.Count == 0)
        {
            System.Console.WriteLine("Stack is empty");
        }
        return items[items.Count - 1];
    }
}