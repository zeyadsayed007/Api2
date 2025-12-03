using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Api2.Domain.Entities;

namespace Api2.Domain.Interfaces
{
    public interface ITypeRepository
    {
        Task<IEnumerable<Type>> GetAll();
    }
}

