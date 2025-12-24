using HatDinhDuong.API.Data;
using HatDinhDuong.API.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HatDinhDuong.API.Services;

public class CategoryService : ICategoryServices
{
    private readonly ApplicationDbContext _context;

    public CategoryService(ApplicationDbContext context) => _context = context;

    public async Task<IEnumerable<categories>> GetAllAsync() =>
        await _context.categories.AsNoTracking().Where(c => !c.is_deleted).ToListAsync();

    public async Task<categories?> GetByIdAsync(int id) =>
        await _context.categories.FindAsync(id);

    public async Task<categories> CreateAsync(categories model)
    {
        model.created_at = DateTime.UtcNow;
        model.is_deleted = false;
        _context.categories.Add(model);
        await _context.SaveChangesAsync();
        return model;
    }

    public async Task<bool> UpdateAsync(int id, categories model)
    {
        var existing = await _context.categories.FindAsync(id);
        if (existing is null) return false;
        existing.category_name = model.category_name;
        existing.account_id = model.account_id;
        existing.updated_at = DateTime.UtcNow;
        existing.updated_by = model.updated_by ?? existing.updated_by;

        _context.categories.Update(existing);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> SoftDeleteAsync(int id, string? deletedBy = null)
    {
        var existing = await _context.categories.FindAsync(id);
        if (existing is null) return false;

        existing.is_deleted = true;
        existing.updated_at = DateTime.UtcNow;
        existing.updated_by = deletedBy ?? existing.updated_by;

        _context.categories.Update(existing);
        await _context.SaveChangesAsync();
        return true;
    }
}
