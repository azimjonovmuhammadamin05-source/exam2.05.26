// 6
// Library library = new Library();

// library.AddBook(1, "Шекспир", "книга");
// library.AddBook(2, "Чеки чан", "карате");
// library.DisplayBooks();
// library.UpdateBook(1, "Гамлет", "Шекспир");
// library.DisplayBooks();
// library.DeleteBook(2);
// library.DisplayBooks();
// library.SearchByTitle("Гамлет");
// library.SearchByAuthor("Шекспир");

// System.Console.WriteLine(library.SearchByTitle("Гамлет").Title);


// 5
Stack<int> stack = new Stack<int>();
stack.Push(1);
stack.Push(2);
stack.Push(4);
stack.Pop();
System.Console.WriteLine(stack.Peek());