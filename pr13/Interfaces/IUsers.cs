using pr13.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pr13.Interfaces
{
    public interface IUsers
    {
        void All(out List<Users> Users);
    }
}
