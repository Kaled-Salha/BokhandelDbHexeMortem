using BokhandelDbHexeMortem.Data;

namespace BokhandelDbHexeMortem
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            var context = new BookstoreDbContext();
            var service = new BookstoreService(context);


        }
    }
}
