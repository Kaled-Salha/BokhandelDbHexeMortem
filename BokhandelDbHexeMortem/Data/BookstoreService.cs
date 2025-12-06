using BokhandelDbHexeMortem.Models;
using Microsoft.EntityFrameworkCore;

namespace BokhandelDbHexeMortem.Data
{
    public class BookstoreService
    {
        private readonly BookstoreDbContext _context;
        public BookstoreService(BookstoreDbContext context)
        {
            _context = context;
        }


        //Author
        public async Task<Author> AddAuthor(Author author)
        {
            _context.Authors.Add(author);
            await _context.SaveChangesAsync();
            return author;
        }

        public async Task<List<Author>> GetAuthors()
        {
            return await _context.Authors.ToListAsync();
        }

        public async Task<Author> GetAuthorById(int id)
        {
            return await _context.Authors.FindAsync(id);
        }

        public async Task<Author> UpdateAuthor(Author updatedAuthor)
        {
            _context.Authors.Update(updatedAuthor);
            await _context.SaveChangesAsync();
            return updatedAuthor;
        }

        public async Task<bool> DeleteAuthor(int id)
        {
            var author = await _context.Authors.FindAsync(id);
            if (author == null)
            {
                return false;
            }
            _context.Authors.Remove(author);
            await _context.SaveChangesAsync();
            return true;
        }

        //Book
        public async Task<Book> AddBook(Book book)
        {
            _context.Books.Add(book);
            await _context.SaveChangesAsync();
            return book;
        }

        public async Task<List<Book>> GetBooks()
        {
            return await _context.Books.ToListAsync();
        }

        public async Task<Book> GetBookByISBN(string isbn13)
        {
            return await _context.Books.FindAsync(isbn13);
        }

        public async Task<Book> UpdateBook(Book updatedBook)
        {
            _context.Books.Update(updatedBook);
            await _context.SaveChangesAsync();
            return updatedBook;
        }

        public async Task<bool> DeleteBook(string isbn13)
        {
            var book = await _context.Books.FindAsync(isbn13);
            if (book == null)
            {
                return false;
            }
            _context.Books.Remove(book);
            await _context.SaveChangesAsync();
            return true;
        }

        //Store
        public async Task<Store> AddStore(Store store)
        {
            _context.Stores.Add(store);
            await _context.SaveChangesAsync();
            return store;
        }

        public async Task<List<Store>> GetStores()
        {
            return await _context.Stores.ToListAsync();
        }

        public async Task<Store> GetStoreById(int id)
        {
            return await _context.Stores.FindAsync(id);
        }

        public async Task<Store> UpdateStore(Store updatedStore)
        {
            _context.Stores.Update(updatedStore);
            await _context.SaveChangesAsync();
            return updatedStore;
        }

        public async Task<bool> DeleteStore(int id)
        {
            var store = await _context.Stores.FindAsync(id);
            if (store == null)
            {
                return false;
            }
            _context.Stores.Remove(store);
            await _context.SaveChangesAsync();
            return true;
        }

        //Inventory
        public async Task<Inventory> AddInventory(Inventory inventory)
        {
            _context.Inventories.Add(inventory);
            await _context.SaveChangesAsync();
            return inventory;
        }

        public async Task<List<Inventory>> GetInventories()
        {
            return await _context.Inventories.ToListAsync();
        }

        public async Task<Inventory> GetInventoryById(int id)
        {
            return await _context.Inventories.FindAsync(id);
        }

        public async Task<Inventory> UpdateInventory(Inventory updatedInventory)
        {
            _context.Inventories.Update(updatedInventory);
            await _context.SaveChangesAsync();
            return updatedInventory;
        }

        public async Task<bool> DeleteInventory(Inventory inventory)
        {
            _context.Inventories.Remove(inventory);
            await _context.SaveChangesAsync();
            return true;
        }

        //Customer
        public async Task<Customer> AddCustomer(Customer customer)
        {
            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();
            return customer;
        }

        public async Task<List<Customer>> GetCustomers()
        {
            return await _context.Customers.ToListAsync();
        }

        public async Task<Customer> GetCustomerById(int id)
        {
            return await _context.Customers.FindAsync(id);
        }

        public async Task<Customer> UpdateCustomer(Customer updatedCustomer)
        {
            _context.Customers.Update(updatedCustomer);
            await _context.SaveChangesAsync();
            return updatedCustomer;
        }

        public async Task<bool> DeleteCustomer(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null)
            {
                return false;
            }
            _context.Customers.Remove(customer);
            await _context.SaveChangesAsync();
            return true;
        }

        //Order
        public async Task<Order> AddOrder(Order order)
        {
            _context.Orders.Add(order);
            await _context.SaveChangesAsync();
            return order;
        }

        public async Task<List<Order>> GetOrders()
        {
            return await _context.Orders.ToListAsync();
        }

        public async Task<Order> GetOrderById(int id)
        {
            return await _context.Orders.FindAsync(id);
        }

        public async Task<Order> UpdateOrder(Order updatedOrder)
        {
            _context.Orders.Update(updatedOrder);
            await _context.SaveChangesAsync();
            return updatedOrder;
        }

        public async Task<bool> DeleteOrder(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null)
            {
                return false;
            }
            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();
            return true;
        }

        //OrderItem
        public async Task<OrderItem> AddOrderItem(OrderItem orderItem)
        {
            _context.OrderItems.Add(orderItem);
            await _context.SaveChangesAsync();
            return orderItem;
        }

        public async Task<List<OrderItem>> GetOrderItems()
        {
            return await _context.OrderItems.ToListAsync();
        }

        public async Task<OrderItem> GetOrderItemById(int id)
        {
            return await _context.OrderItems.FindAsync(id);
        }

        public async Task<OrderItem> UpdateOrderItem(OrderItem updatedOrderItem)
        {
            _context.OrderItems.Update(updatedOrderItem);
            await _context.SaveChangesAsync();
            return updatedOrderItem;
        }

        public async Task<bool> DeleteOrderItem(int id)
        {
            var item = await _context.OrderItems.FindAsync(id);
            if (item == null)
            {
                return false;
            }
            _context.OrderItems.Remove(item);
            await _context.SaveChangesAsync();
            return true;
        }

        //Publisher
        public async Task<Publisher> AddPublisher(Publisher publisher)
        {
            _context.Publishers.Add(publisher);
            await _context.SaveChangesAsync();
            return publisher;
        }

        public async Task<List<Publisher>> GetPublishers()
        {
            return await _context.Publishers.ToListAsync();
        }

        public async Task<Publisher> GetPublisherById(int id)
        {
            return await _context.Publishers.FindAsync(id);
        }

        public async Task<Publisher> UpdatePublisher(Publisher updatedPublisher)
        {
            _context.Publishers.Update(updatedPublisher);
            await _context.SaveChangesAsync();
            return updatedPublisher;
        }

        public async Task<bool> DeletePublisher(int id)
        {
            var publisher = await _context.Publishers.FindAsync(id);
            if (publisher == null)
            {
                return false;
            }
            _context.Publishers.Remove(publisher);
            await _context.SaveChangesAsync();
            return true;
        }


    }
}
