using SinavPortali.Dtos;
using SinavPortali.Models;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace SinavPortali.Controllers
{
    [Authorize]
    [Route("api/User/[action]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly UserRepository _userRepository;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IMapper _mapper;
        Response _resultDto = new Response();

        public UserController(UserRepository userRepository, RoleManager<IdentityRole> roleManager, IMapper mapper)
        {
            _userRepository = userRepository;
            _roleManager = roleManager;
            _mapper = mapper;
        }

        [HttpGet("{id}")]
        public async Task<UserDto> GetUserById(string id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            return _mapper.Map<UserDto>(user);
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        [Route("GetAll")]
        public async Task<List<AppUser>> GetUsers()
        {
            return await _userRepository.GetAllAsync();
        }

        [HttpPut]
        [Authorize(Roles = "Admin")]
        [Route("ChangeRole/{id}")]
        public async Task<Response> ChangeUserRole(string id, string role)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
            {
                return new Response { Status = false, Message = "Kullanıcı Bulunamadı!" };
            }

            if (!await _roleManager.RoleExistsAsync(role))
            {
                return new Response { Status = false, Message = "Rol Bulunamadı!" };
            }

            var roles = await _userRepository.GetRolesAsync(user);
            foreach (var r in roles)
            {
                await _userRepository.RemoveFromRoleAsync(user, r);
            }

            await _userRepository.AddToRoleAsync(user, role);
            return new Response { Status = true, Message = "Rol Değiştirildi!" };
        }

        [HttpPut]
        public async Task<Response> Update(UserDto dto)
        {
            var user = await _userRepository.GetByIdAsync(dto.Id);
            if (user == null)
            {
                return new Response { Status = false, Message = "Kullanıcı Bulunamadı!" };
            }

            user.UserName = dto.UserName;
            user.FullName = dto.FullName;
            user.Email = dto.Email;

            await _userRepository.UpdateAsync(user);

            return new Response { Status = true, Message = "Kullanıcı bilgileri değiştirildi veya eklendi!" };
        }

        [HttpPost]
        public async Task<Response> ToggleAdminRole([FromBody] string userId)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
                return new Response { Status = false, Message = "Kullanıcı bulunamadı!" };

            var isAdmin = (await _userRepository.GetRolesAsync(user)).Contains("Admin");

            IdentityResult result;
            if (isAdmin)
                result = await _userRepository.RemoveFromRoleAsync(user, "Admin");
            else
                result = await _userRepository.AddToRoleAsync(user, "Admin");

            if (!result.Succeeded)
            {
                return new Response
                {
                    Status = false,
                    Message = $"Rol değiştirilirken hata: {string.Join(", ", result.Errors.Select(e => e.Description))}"
                };
            }

            return new Response
            {
                Status = true,
                Message = $"Kullanıcı {(isAdmin ? "artık admin değil" : "başarıyla admin yapıldı")}!"
            };
        }

        [HttpGet]
        public async Task<IActionResult> GetUserRoles(string userId)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null) return NotFound();
            var roles = await _userRepository.GetUserRolesAsync(user);
            return Ok(roles);
        }
    }

}
