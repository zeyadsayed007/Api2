using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Api2.Services.Interfaces;
using Api2.Domain.Interfaces;
using Api2.Shared;

namespace Api2.Services.Implementation
{
    public class TypeService : ITypeService
    {
        private readonly ITypeRepository _repo;

        public TypeService(ITypeRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<TypeDto>> GetAll()
        {
            var data = await _repo.GetAll();
            return data.Select(t => new TypeDto { Id = t.Id, Name = t.Name });
        }
    }
}

