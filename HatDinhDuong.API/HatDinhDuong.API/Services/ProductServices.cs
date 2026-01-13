using HatDinhDuong.API.Data;
using HatDinhDuong.API.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HatDinhDuong.API.Services
{
    public class ProductService : IProductServices
    {
        private readonly ApplicationDbContext _context;

        public ProductService(ApplicationDbContext context) => _context = context;

        public async Task<ServiceResult<IEnumerable<products>>> GetAllAsync()
        {
            try
            {
                var products = await _context.products
                                             .AsNoTracking()
                                             .Where(p => p.is_deleted == false)
                                             .ToListAsync();
                return ServiceResult<IEnumerable<products>>.Ok(products);
            }
            catch (Exception ex)
            {
                return ServiceResult<IEnumerable<products>>.Fail($"GetAllAsync failed: {ex.Message}");
            }
        }

        public async Task<ServiceResult<products?>> GetByIdAsync(int id)
        {
            try
            {
                var product = await _context.products.FindAsync(id);
                if (product is null)
                    return ServiceResult<products?>.Fail($"Product with id {id} not found");

                return ServiceResult<products?>.Ok(product);
            }
            catch (Exception ex)
            {
                return ServiceResult<products?>.Fail($"GetByIdAsync failed: {ex.Message}");
            }
        }

        public async Task<ServiceResult<products>> CreateAsync(products model)
        {
            try
            {
                model.created_at = DateTime.UtcNow;
                model.is_deleted = false;

                _context.products.Add(model);
                await _context.SaveChangesAsync();

                return ServiceResult<products>.Ok(model, "Product created successfully");
            }
            catch (Exception ex)
            {
                return ServiceResult<products>.Fail($"CreateAsync failed: {ex.Message}");
            }
        }

        public async Task<ServiceResult<bool>> UpdateAsync(int id, products model)
        {
            try
            {
                var existing = await _context.products.FindAsync(id);
                if (existing is null)
                    return ServiceResult<bool>.Fail($"Product with id {id} not found");

                existing.product_name = model.product_name;
                existing.description = model.description ?? existing.description;
                existing.price = model.price;
                existing.quantity = model.quantity;
                existing.minus_number = model.minus_number;
                existing.promotion_type = model.promotion_type ?? existing.promotion_type;
                existing.seq = model.seq;
                existing.start_date = model.start_date;
                existing.end_date = model.end_date;
                existing.status_cate_pro = model.status_cate_pro;
                existing.account_id = model.account_id;
                existing.updated_at = DateTime.UtcNow;
                existing.updated_by = model.updated_by ?? existing.updated_by;

                _context.products.Update(existing);
                await _context.SaveChangesAsync();

                return ServiceResult<bool>.Ok(true, "Product updated successfully");
            }
            catch (Exception ex)
            {
                return ServiceResult<bool>.Fail($"UpdateAsync failed: {ex.Message}");
            }
        }

        public async Task<ServiceResult<bool>> SoftDeleteAsync(int id, string? deletedBy = null)
        {
            try
            {
                var existing = await _context.products.FindAsync(id);
                if (existing is null)
                    return ServiceResult<bool>.Fail($"Product with id {id} not found");

                existing.is_deleted = true;
                existing.updated_at = DateTime.UtcNow;
                existing.updated_by = deletedBy ?? existing.updated_by;

                _context.products.Update(existing);
                await _context.SaveChangesAsync();

                return ServiceResult<bool>.Ok(true, "Product soft deleted successfully");
            }
            catch (Exception ex)
            {
                return ServiceResult<bool>.Fail($"SoftDeleteAsync failed: {ex.Message}");
            }
        }
    }
}