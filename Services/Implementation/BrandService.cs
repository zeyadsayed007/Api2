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
    public class BrandService : IBrandService
    {
        private readonly IBrandRepository _repo;

        public BrandService(IBrandRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<BrandDto>> GetAll()
        {
            var data = await _repo.GetAll();
            return data.Select(b => new BrandDto { Id = b.Id, Name = b.Name });
        }
    }
}

