using System.Collections.Generic;
using System.Threading.Tasks;
using DevTetsing.Models;

namespace DevTetsing.Interface
{
    public interface IBooks
    {
        Task<IEnumerable<Books>> fetch();
        Task<Books> save(Books data);
    }
}
