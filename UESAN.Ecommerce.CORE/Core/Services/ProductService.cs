using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UESAN.Ecommerce.CORE.Core.DTOs;
using UESAN.Ecommerce.CORE.Core.Entities;
using UESAN.Ecommerce.CORE.Core.Interfaces;

namespace UESAN.Ecommerce.CORE.Core.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;

        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<IEnumerable<ProductListDTO>> GetAllProducts()
        {
            var products = await _productRepository.GetProducts();
            var productDTOS = new List<ProductListDTO>();

            foreach (var product in products)
            {
                var productDTO = new ProductListDTO();
                productDTO.Id = product.Id;
                productDTO.Description = product.Description;
                productDTO.ImageUrl = product.ImageUrl;
                productDTO.Stock = product.Stock;
                productDTO.Price = product.Price;
                productDTO.Discount = product.Discount;
                productDTO.CategoryId = product.CategoryId;
                productDTOS.Add(productDTO);
            }

            return productDTOS;
        }

        public async Task<ProductListDTO> GetProductById(int id)
        {
            var product = await _productRepository.GetProductById(id);
            if (product == null)
            {
                return null;
            }
            var productDTO = new ProductListDTO();
            productDTO.Id = product.Id;
            productDTO.Description = product.Description;
            productDTO.ImageUrl = product.ImageUrl;
            productDTO.Stock = product.Stock;
            productDTO.Price = product.Price;
            productDTO.Discount = product.Discount;
            productDTO.CategoryId = product.CategoryId;

            return productDTO;
        }

        public async Task<int> InsertProduct(ProductCreateDTO productCreateDTO)
        {
            var product = new Product();
            product.Description = productCreateDTO.Description;
            product.ImageUrl = productCreateDTO.ImageUrl;
            product.Stock = productCreateDTO.Stock;
            product.Price = productCreateDTO.Price;
            product.Discount = productCreateDTO.Discount;
            product.CategoryId = productCreateDTO.CategoryId;
            product.IsActive = true; // Por defecto, al crear un producto, se establece como activo.
            var newProductId = await _productRepository.InsertProduct(product);
            return newProductId;
        }

        public async Task UpdateProduct(int id, ProductUpdateDTO productUpdateDTO)
        {
            var product = new Product();
            product.Id = id;
            product.Description = productUpdateDTO.Description;
            product.ImageUrl = productUpdateDTO.ImageUrl;
            product.Stock = productUpdateDTO.Stock;
            product.Price = productUpdateDTO.Price;
            product.Discount = productUpdateDTO.Discount;
            product.CategoryId = productUpdateDTO.CategoryId;
            product.IsActive = true; // Mantener activo al actualizar
            await _productRepository.UpdateProduct(product);
        }

        public async Task DeleteProduct(int id)
        {
            await _productRepository.DeleteProduct(id);
        }

        public async Task DeleteProductLogic(int id)
        {
            await _productRepository.DeleteProductLogic(id);
        }
    }
}
