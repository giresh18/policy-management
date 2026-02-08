using DotNetApp.Data;
using DotNetApp.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DotNetApp.Services
{
    public class PolicyService
    {
        private readonly AppDbContext _context;
        public PolicyService(AppDbContext context) { _context = context; }

        public async Task<List<Policy>> GetAllAsync() => await _context.Policies.ToListAsync();
        public async Task<Policy> GetByIdAsync(int id) => await _context.Policies.FindAsync(id);
        public async Task<Policy> CreateAsync(Policy policy)
        {
            _context.Policies.Add(policy);
            await _context.SaveChangesAsync();
            return policy;
        }
        public async Task UpdateAsync(Policy policy)
        {
            _context.Policies.Update(policy);
            await _context.SaveChangesAsync();
        }
        public async Task DeleteAsync(int id)
        {
            var policy = await _context.Policies.FindAsync(id);
            if (policy != null)
            {
                _context.Policies.Remove(policy);
                await _context.SaveChangesAsync();
            }
        }
    }
}