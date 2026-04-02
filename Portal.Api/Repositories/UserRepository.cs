using SinavPortali.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using _20201132039_SinavPortali.Repositories;

public class UserRepository : GenericRepository<AppUser>
{
    private readonly UserManager<AppUser> _userManager;
    public UserRepository(UserManager<AppUser> userManager, AppDbContext context) : base(context)
    {
        _userManager = userManager;

    }
    public async Task<AppUser> GetByIdAsync(string id)
    {
        return await _userManager.Users.SingleOrDefaultAsync(u => u.Id == id);
    }

    public async Task<List<AppUser>> GetAllAsync()
    {
        return await _userManager.Users.ToListAsync();
    }

    public async Task<IList<string>> GetRolesAsync(AppUser user)
    {
        return await _userManager.GetRolesAsync(user);
    }

    public async Task<IdentityResult> AddToRoleAsync(AppUser user, string role)
    {
        return await _userManager.AddToRoleAsync(user, role);
    }

    public async Task<IdentityResult> RemoveFromRoleAsync(AppUser user, string role)
    {
        return await _userManager.RemoveFromRoleAsync(user, role);
    }

    public async Task<IList<string>> GetUserRolesAsync(AppUser user)
    {
        return await _userManager.GetRolesAsync(user);
    }

    public async Task<IdentityResult> UpdateAsync(AppUser user)
    {
        return await _userManager.UpdateAsync(user);
    }
}
