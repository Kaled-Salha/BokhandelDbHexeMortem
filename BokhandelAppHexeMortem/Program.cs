using BokhandelDbHexeMortem.Data;
using BokhandelDbHexeMortem.Models;
using Microsoft.EntityFrameworkCore;


namespace BokhandelAppHexeMortem
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            var context = new BookstoreDbContext();
            var service = new BookstoreService(context);

            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== Bokhandel Admin Tools ===");
                Console.WriteLine("1. Show inventory for a store");
                Console.WriteLine("2. Add book to store");
                Console.WriteLine("3. Add new book to catalog");
                Console.WriteLine("4. Manage book in catalog (Edit/Delete)");
                Console.WriteLine("5. Manage book in store (Edit/Delete)");
                Console.WriteLine("6. Add Author");
                Console.WriteLine("7. Manage an author (Edit/Delete)");
                Console.WriteLine("8. Add Publisher");
                Console.WriteLine("9. List all books");
                Console.WriteLine("10. List all authors");
                Console.WriteLine("11. List all publishers");
                Console.WriteLine("0. Exit");
                Console.Write("Select option: ");



                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        await ShowInventoryForStore();
                        break;

                    case "2":
                        await AddBookToStore(service, context);
                        break;

                    case "3":
                        await AddNewBookToCatalog(service, context);
                        break;

                    case "4":
                        await ManageBookInCatalog(service);
                        break;

                    case "5":
                        await ManageBookInStore(service, context);
                        break;

                    case "6":
                        await AddAuthor(service);
                        break;

                    case "7":
                        await ManageAuthor(service);
                        break;

                    case "8":
                        await AddPublisher(service);
                        break;

                    case "9":
                        await ListAllBooks(context);
                        break;
                    case "10":
                        await ListAllAuthors(context);
                        break;
                    case "11":
                        await ListAllPublishers(context);
                        break;

                    case "0":
                        await Credits();
                        return;

                    default:
                        Console.WriteLine("Invalid option!");
                        Console.ReadKey();
                        break;
                }
            }






            static async Task ShowInventoryForStore()
            {
                var context = new BookstoreDbContext();

                Console.Write("Enter Store ID: ");
                if (!int.TryParse(Console.ReadLine(), out int storeId))
                {
                    Console.WriteLine("Invalid Store ID.");
                    Console.ReadKey();
                    return;
                }

                var inventoryItems = await context.Inventories
                    .Where(i => i.StoreId == storeId)
                    .ToListAsync();

                if (inventoryItems == null || inventoryItems.Count == 0)
                {
                    Console.WriteLine("No inventory found for this store.");
                    Console.ReadKey();
                    return;
                }

                Console.WriteLine($"Inventory for Store {storeId}:");

                foreach (var inv in inventoryItems)
                {
                    var book = await context.Books.FindAsync(inv.ISBN13);
                    var title = book?.Title ?? "(Unknown book)";
                    Console.WriteLine($"Title: {title} || Copies: {inv.Quantity}");
                }
                Console.WriteLine("Press any key to return...");
                Console.ReadKey();
            }

            static async Task AddBookToStore(BookstoreService service, BookstoreDbContext context)
            {
                Console.WriteLine("Add a book by filling out below");
                Console.Write("Enter Store ID: ");
                if (!int.TryParse(Console.ReadLine(), out int storeId))
                {
                    Console.WriteLine("Invalid Store ID.");
                    Console.ReadKey();
                    return;
                }
                Console.Write("Enter the ISBN13 of the book: ");
                var iSBN13 = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(iSBN13))
                {
                    Console.WriteLine("ISBN13 of the book not found/Can't be empty!");
                    Console.ReadKey();
                    return;
                }
                var book = await context.Books.FindAsync(iSBN13);
                if (book == null)
                {
                    Console.WriteLine("Book not found in catalog. Add it to the catalog first.");
                    Console.ReadKey();
                    return;
                }

                Console.WriteLine($"Found book: {book.Title}");

                Console.Write("Enter quantity: ");
                if (!int.TryParse(Console.ReadLine(), out int quantity) || quantity <= 0)
                {
                    Console.WriteLine("Invalid quantity. Must be a positive number.");
                    Console.ReadKey();
                    return;
                }

                var existing = await context.Inventories
                    .FirstOrDefaultAsync(i => i.StoreId == storeId && i.ISBN13 == iSBN13);
                if (existing != null)
                {
                    existing.Quantity += quantity;
                    await service.UpdateInventory(existing);
                    Console.WriteLine("Inventory updated! Press any key to return...");
                }
                else
                {
                    var inventory = new Inventory
                    {
                        StoreId = storeId,
                        ISBN13 = iSBN13,
                        Quantity = quantity
                    };

                    await service.AddInventory(inventory);
                    Console.WriteLine("Book Added. Press any key to return...");
                }
                Console.ReadKey();
            }

            static async Task ListAllBooks(BookstoreDbContext context)
            {
                Console.Clear();
                var books = await context.Books.ToListAsync();
                Console.WriteLine("=== All Books ===");
                foreach (var book in books)
                {
                    Console.WriteLine($"{book.ISBN13}: {book.Title} ({book.Language})");
                }
                Console.Write("\nPress any key to return...");
                Console.ReadKey();
            }

            static async Task ListAllAuthors(BookstoreDbContext context)
            {
                Console.Clear();
                var authors = await context.Authors.ToListAsync();
                Console.WriteLine("=== All Authors ===");
                foreach (var author in authors)
                {
                    Console.WriteLine($"{author.AuthorId}: {author.FirstName} {author.LastName} ({author.Birthdate:yyyy-MM-dd})");
                }
                Console.Write("\nPress any key to return...");
                Console.ReadKey();
            }

            static async Task ListAllPublishers(BookstoreDbContext context)
            {
                Console.Clear();
                var publishers = await context.Publishers.ToListAsync();
                Console.WriteLine("=== All Publishers ===");
                foreach (var pub in publishers)
                {
                    Console.WriteLine($"{pub.PublisherId}: {pub.Name} - {pub.Country} (Founded: {pub.Founded:yyyy})");
                }
                Console.Write("\nPress any key to return...");
                Console.ReadKey();
            }




            static async Task AddNewBookToCatalog(BookstoreService service, BookstoreDbContext context)
            {
                Console.Clear();
                Console.WriteLine("=== Add New Book to Catalog ===");

                Console.Write("Enter Title: ");
                var title = Console.ReadLine();

                Console.Write("Enter ISBN13: ");
                var isbn13 = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(isbn13))
                {
                    Console.WriteLine("ISBN13 cannot be empty.");
                    return;
                }
                if (await context.Books.AnyAsync(b => b.ISBN13 == isbn13))
                {
                    Console.WriteLine("A book with this ISBN already exists.");
                    Console.WriteLine("Press any key to return...");
                    Console.ReadKey();
                    return;
                }

                Console.Write("Enter Language: ");
                var language = Console.ReadLine();

                Console.Write("Enter Number of Pages: ");
                if (!int.TryParse(Console.ReadLine(), out int pages))
                {
                    Console.WriteLine("Invalid page number.");
                    return;
                }

                Console.Write("Enter Price: ");
                if (!decimal.TryParse(Console.ReadLine(), out decimal price))
                {
                    Console.WriteLine("Invalid price.");
                    return;
                }

                Console.Write("Enter Release Date (yyyy-mm-dd): ");
                if (!DateTime.TryParse(Console.ReadLine(), out DateTime releaseDate))
                {
                    Console.WriteLine("Invalid date.");
                    return;
                }


                var authors = await context.Authors.ToListAsync();
                if (!authors.Any())
                {
                    Console.WriteLine("No authors found. Add an author first.");
                    return;
                }

                Console.WriteLine("Select Author by ID:");
                foreach (var a in authors)
                    Console.WriteLine($"{a.AuthorId}. {a.FirstName} {a.LastName}");

                if (!int.TryParse(Console.ReadLine(), out int authorId))
                {
                    Console.WriteLine("Invalid author ID.");
                    return;
                }


                var publishers = await context.Publishers.ToListAsync();
                if (!publishers.Any())
                {
                    Console.WriteLine("No publishers found. Add a publisher first.");
                    return;
                }

                Console.WriteLine("Select Publisher by ID:");
                foreach (var p in publishers)
                    Console.WriteLine($"{p.PublisherId}. {p.Name}");

                if (!int.TryParse(Console.ReadLine(), out int publisherId))
                {
                    Console.WriteLine("Invalid publisher ID.");
                    return;
                }


                var book = new Book
                {
                    ISBN13 = isbn13,
                    Title = title,
                    Language = language,
                    Pages = pages,
                    Price = price,
                    ReleaseDate = releaseDate,
                    AuthorId = authorId,
                    PublisherId = publisherId
                };

                await service.AddBook(book);
                await context.SaveChangesAsync();
                Console.WriteLine("Book added to catalog. Press any key to return...");
                Console.ReadKey();
            }


            static async Task ManageBookInStore(BookstoreService service, BookstoreDbContext context)
            {
                Console.WriteLine("[1] Update quantity of book in store");
                Console.WriteLine("[2] Delete book from store");
                Console.Write("Choose option: ");
                var option = Console.ReadLine();

                Console.Write("Enter Store ID: ");
                if (!int.TryParse(Console.ReadLine(), out int storeId))
                {
                    Console.WriteLine("Invalid Store ID.");
                    return;
                }

                Console.Write("Enter ISBN13 of the book: ");
                var iSBN13 = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(iSBN13))
                {
                    Console.WriteLine("ISBN13 of the book can't be empty!");
                    return;
                }

                var inventory = await context.Inventories
                    .FirstOrDefaultAsync(
                    i => i.StoreId == storeId && i.ISBN13 == iSBN13);

                if (inventory == null)
                {
                    Console.WriteLine("Inventory not found.");
                    return;
                }

                if (option == "1")
                {
                    Console.WriteLine($"Current quantity in store: {inventory.Quantity}");
                    Console.WriteLine("[A] Add quantity");
                    Console.WriteLine("[S] Subtract quantity");
                    Console.Write("Choose operation (A/S) ps: as in Add Or Substract xD: ");
                    var action = Console.ReadLine()?.Trim().ToUpper();

                    if (action != "A" && action != "S")
                    {
                        Console.WriteLine("Invalid action.");
                        return;
                    }

                    Console.Write("Enter quantity: ");
                    if (!int.TryParse(Console.ReadLine(), out int quantity) || quantity <= 0)
                    {
                        Console.WriteLine("Invalid quantity.");
                        return;
                    }

                    if (action == "A")
                    {
                        inventory.Quantity += quantity;
                        await service.UpdateInventory(inventory);
                        Console.WriteLine("Inventory increased.");
                    }

                    // action == "S"
                    else
                    {
                        if (inventory.Quantity <= quantity)
                        {
                            await service.DeleteInventory(inventory);
                            Console.WriteLine("Book removed from inventory.");
                        }
                        else
                        {
                            inventory.Quantity -= quantity;
                            await service.UpdateInventory(inventory);
                            Console.WriteLine("Inventory quantity decreased.");
                        }
                    }
                }

                else if (option == "2")
                {
                    await service.DeleteInventory(inventory);
                    Console.WriteLine("Book removed from inventory.");
                }

                else
                {
                    Console.WriteLine("Invalid option.");
                }
                Console.Write("Press any key to return...");
                Console.ReadKey();
            }




            static async Task ManageBookInCatalog(BookstoreService service)
            {
                Console.WriteLine("[1]. Edit a book");
                Console.WriteLine("[2]. Delete a book");
                Console.Write("Choose option: ");
                var option = Console.ReadLine();

                if (option != "1" && option != "2")
                {
                    Console.WriteLine("Invalid option!");
                    return;
                }

                Console.Clear();
                Console.Write("Enter the ISBN13 of the book: ");
                var isbn13 = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(isbn13))
                {
                    Console.WriteLine("ISBN13 cannot be empty.");
                    return;
                }

                var book = await service.GetBookByISBN(isbn13);
                if (book == null)
                {
                    Console.WriteLine("Book not found.");
                    return;
                }

                if (option == "1")
                {
                    Console.WriteLine($"Current Title: {book.Title}");
                    Console.WriteLine($"Current Language: {book.Language}");
                    Console.WriteLine($"Current Pages: {book.Pages}");
                    Console.WriteLine($"Current Price: {book.Price}");
                    Console.WriteLine($"Current Release Date: {book.ReleaseDate:yyyy-MM-dd}");
                    Console.WriteLine($"Current Publisher ID: {book.PublisherId}");
                    Console.WriteLine("Leave field blank to keep current value.");

                    Console.Write("New Title: ");
                    var newTitle = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(newTitle))
                        book.Title = newTitle;

                    Console.Write("New Language: ");
                    var newLang = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(newLang))
                        book.Language = newLang;

                    Console.Write("New Pages: ");
                    var pagesInput = Console.ReadLine();
                    if (int.TryParse(pagesInput, out int pages))
                        book.Pages = pages;

                    Console.Write("New Price: ");
                    var priceInput = Console.ReadLine();
                    if (decimal.TryParse(priceInput, out decimal price))
                        book.Price = price;

                    Console.Write("New Release Date (yyyy-MM-dd): ");
                    var dateInput = Console.ReadLine();
                    if (DateTime.TryParse(dateInput, out DateTime newDate))
                        book.ReleaseDate = newDate;

                    Console.Write("New publisher ID: ");
                    var publisherInput = Console.ReadLine();
                    if (int.TryParse(publisherInput, out int newPublisher))
                        book.PublisherId = newPublisher;

                    await service.UpdateBook(book);
                    Console.WriteLine("Book updated! Press any key to return...");
                    Console.ReadKey();
                }
                else if (option == "2")
                {
                    Console.WriteLine($"Are you sure you want to delete the book \"{book.Title}\"?");
                    Console.Write("Type 'yes' to confirm: ");
                    var confirm = Console.ReadLine();

                    if (confirm?.Trim().ToLower() == "yes")
                    {
                        var success = await service.DeleteBook(book.ISBN13);
                        Console.WriteLine(success ? "Book deleted successfully." : "Failed to delete book.");
                    }
                    else
                    {
                        Console.WriteLine("Deletion cancelled.");
                    }

                    Console.Write(" Press any key to return...");
                    Console.ReadKey();
                }


            }


            static async Task AddAuthor(BookstoreService service)
            {
                Console.WriteLine("=== Add New Author ===");

                Console.Write("First Name: ");
                var firstName = Console.ReadLine();

                Console.Write("Last Name: ");
                var lastName = Console.ReadLine();

                Console.Write("Birthdate (yyyy-MM-dd): ");
                var birthInput = Console.ReadLine();
                if (!DateTime.TryParse(birthInput, out DateTime birthDate))
                {
                    Console.WriteLine("Invalid date format.");
                    return;
                }

                var author = new Author
                {
                    FirstName = firstName,
                    LastName = lastName,
                    Birthdate = birthDate
                };

                await service.AddAuthor(author);
                Console.WriteLine("Author added successfully.");
                Console.Write(" Press any key to return...");
                Console.ReadKey();
            }

            static async Task ManageAuthor(BookstoreService service)
            {
                Console.WriteLine("[1]. Edit an author?");
                Console.WriteLine("[2]. Delete an author?");
                Console.Write("Choose option: ");
                var option = int.Parse(Console.ReadLine());
                if (option != 1 && option != 2)
                {
                    Console.WriteLine("Invalid option!");
                    return;
                }

                if (option == 1)
                {
                    Console.Clear();
                    Console.WriteLine("Enter author's ID: ");

                    if (int.TryParse(Console.ReadLine(), out int id))
                    {
                        var author = await service.GetAuthorById(id);

                        if (author == null)
                        {
                            Console.WriteLine("Author not found.");

                        }
                        else
                        {
                            Console.WriteLine($"Current First Name: {author.FirstName}");
                            Console.WriteLine($"Current Last Name: {author.LastName}");
                            Console.WriteLine($"Current Birth Date: {author.Birthdate:yyyy-MM-dd}");
                            Console.WriteLine("Leave field blank to keep current value!");
                            Console.Write("New First Name: ");
                            var newFirstName = Console.ReadLine();
                            if (!string.IsNullOrWhiteSpace(newFirstName))
                            {
                                author.FirstName = newFirstName;
                            }

                            Console.Write("New Last Name: ");
                            var newLastName = Console.ReadLine();
                            if (!string.IsNullOrWhiteSpace(newLastName))
                            {
                                author.LastName = newLastName;
                            }


                            Console.Write("New Birth Date (yyyy-MM-dd): ");
                            var birthDateInput = Console.ReadLine();
                            if (!string.IsNullOrWhiteSpace(birthDateInput) && DateTime.TryParse(birthDateInput, out DateTime parsedDate))
                            {
                                author.Birthdate = parsedDate;
                            }

                            await service.UpdateAuthor(author);
                            Console.WriteLine("Author updated.");
                        }
                    }

                    else
                    {
                        Console.WriteLine("Invalid ID format.");
                    }


                }

                if (option == 2)
                {
                    Console.Clear();
                    Console.WriteLine("Enter the ID of the author you want to delete: ");

                    if (int.TryParse(Console.ReadLine(), out int id))
                    {
                        var author = await service.GetAuthorById(id);

                        if (author == null)
                        {
                            Console.WriteLine("Author not found.");
                        }
                        else
                        {
                            Console.WriteLine($"Are you sure you want to delete this author?");
                            Console.WriteLine($"Name: {author.FirstName} {author.LastName}, Birthdate: {author.Birthdate:yyyy-MM-dd}");
                            Console.Write("Type 'yes' to confirm: ");
                            var confirm = Console.ReadLine();

                            if (confirm?.Trim().ToLower() == "yes")
                            {
                                var success = await service.DeleteAuthor(id);

                                Console.WriteLine(success ? "Author deleted successfully." : "Failed to delete author.");
                            }
                            else
                            {
                                Console.WriteLine("Deletion cancelled.");
                            }
                        }
                    }
                    else
                    {
                        Console.WriteLine("Invalid ID format.");
                    }


                }
                Console.Write(" Press any key to return...");
                Console.ReadKey();
            }


            static async Task AddPublisher(BookstoreService service)
            {
                Console.WriteLine("=== Add New Publisher ===");

                Console.Write("Name: ");
                var name = Console.ReadLine();

                Console.Write("Country: ");
                var country = Console.ReadLine();

                Console.Write("Founded Year (yyyy-MM-dd): ");
                var foundedInput = Console.ReadLine();
                if (!DateTime.TryParse(foundedInput, out DateTime foundedDate))
                {
                    Console.WriteLine("Invalid date format.");
                    return;
                }

                var publisher = new Publisher
                {
                    Name = name,
                    Country = country,
                    Founded = foundedDate
                };

                await service.AddPublisher(publisher);
                Console.WriteLine("Publisher added successfully.");
                Console.Write(" Press any key to return...");
                Console.ReadKey();
            }


            static async Task Credits()
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Green;

             
                string[] pose1 = {
        "     (⌐■_■)   ",
        "      /▌   ",
        "      / \\   ",
    };

                string[] pose2 = {
        "     (ง'̀-'́)ง ",
        "      /▌\\   ",
        "      / \\   ",
    };

                string[] pose3 = {
        "      (x_x)   ",
        "      \\▌/   ",
        "       / \\   ",
    };

                
                void ShowPose(string[] pose)
                {
                    Console.Clear();
                    foreach (string line in pose)
                    {
                        Console.WriteLine(line);
                    }
                }

                ShowPose(pose1);
                Thread.Sleep(700);
                ShowPose(pose2);
                Thread.Sleep(700);
                ShowPose(pose3);
                Thread.Sleep(700);
                Console.Clear();

              
                int centerX = Console.WindowWidth / 2;
                void CenteredLine(string text, int delay = 10)
                {
                    int pad = Math.Max(0, centerX - (text.Length / 2));
                    Console.Write(new string(' ', pad));
                    foreach (char c in text)
                    {
                        Console.Write(c);
                        Thread.Sleep(delay);
                    }
                    Console.WriteLine();
                }

                void Pause(int ms) => Thread.Sleep(ms);

               
                CenteredLine("==== Thank you for testing my DB ====", 7);
                Pause(300);
                Console.WriteLine();
                Console.WriteLine();
                Pause(200);

                CenteredLine("       --- Made by ---       ", 12);
                Pause(200);
                CenteredLine("   ╔═════════════════════╗", 5);
                CenteredLine("   ║===  HEXE_MORTEM  ===║", 5);
                CenteredLine("   ╚═════════════════════╝", 5);
                Console.WriteLine();
                Pause(100);

                CenteredLine("   Press any key to close...", 10);
                BlinkingCursor();

                Console.ResetColor();
                Console.ReadKey();
                await Task.CompletedTask;
            }

            static void BlinkingCursor()
            {
                for (int i = 0; i < 5; i++)
                {
                    Console.Write("█");
                    Thread.Sleep(200);
                    Console.Write("\b \b");
                    Thread.Sleep(200);
                }
            }
            
        }
    }
}

