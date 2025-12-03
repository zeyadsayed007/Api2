using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Api2.Domain.Interfaces;
using Api2.Shared;
using Api2.Services.Interfaces;

namespace Api2.Services.Implementation
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repo;

        public ProductService(IProductRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<ProductDto>> GetAll()
        {
            var data = await _repo.GetAll();
            return data.Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                PictureUrl = p.PictureUrl,
                BrandId = p.BrandId,
                TypeId = p.TypeId
            });
        }

        public async Task<ProductDto> GetById(int id)
        {
            var p = await _repo.GetById(id);
            if (p == null) return null;

            return new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                PictureUrl = p.PictureUrl,
                BrandId = p.BrandId,
                TypeId = p.TypeId
            };
        }
    }
}

