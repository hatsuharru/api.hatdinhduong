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

        public async Task<IEnumerable<products>> GetAllAsync() =>
            await _context.products.AsNoTracking().Where(p => (bool)!p.is_deleted).ToListAsync();

        public async Task<products?> GetByIdAsync(int id) =>
            await _context.products.FindAsync(id);

        public async Task<products> CreateAsync(products model)
        {
            model.created_at = DateTime.UtcNow;
            model.is_deleted = false;
            _context.products.Add(model);
            await _context.SaveChangesAsync();
            return model;
        }

        public async Task<bool> UpdateAsync(int id, products model)
        {
            var existing = await _context.products.FindAsync(id);
            if (existing is null) return false;

            // update allowed fields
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
            return true;
        }

        public async Task<bool> SoftDeleteAsync(int id, string? deletedBy = null)
        {
            var existing = await _context.products.FindAsync(id);
            if (existing is null) return false;

            existing.is_deleted = true;
            existing.updated_at = DateTime.UtcNow;
            existing.updated_by = deletedBy ?? existing.updated_by;

            _context.products.Update(existing);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}