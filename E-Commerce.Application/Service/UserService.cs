
using Application.Dtos;
using Domain.Interface;
using E_Commerce.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace Application.Services
{
    public class UserService
    {
        private readonly IUserRepository _repository;
        private readonly IPasswordHasher<User> _passwordHasher;
        private readonly TokenService _tokenService;

        public UserService(
            IUserRepository repository,
            IPasswordHasher<User> passwordHasher,
            TokenService tokenService)
        {
            _repository = repository;
            _passwordHasher = passwordHasher;
            _tokenService = tokenService;
        }

        // Register
        public async Task<UserDto?> RegisterAsync(RegisterUserDto dto)
        {
            var existingUser =
                await _repository.GetUserByEmailAsync(dto.Email);

            if (existingUser != null)
                return null;

            var user = new User
            {
                Name = dto.Name,
                Email = dto.Email
            };

            user.PasswordHash =
                _passwordHasher.HashPassword(user, dto.Password);

            await _repository.AddAsync(user);

            return MapToDto(user);
        }

        // Login
        public async Task<LoginResponseDto?> LoginAsync(LoginUserDto dto)
        {
            var user =
                await _repository.GetUserByEmailAsync(dto.Email);

            if (user == null)
                return null;

            var result = _passwordHasher.VerifyHashedPassword(
                user,
                user.PasswordHash,
                dto.Password
            );

            if (result == PasswordVerificationResult.Failed)
                return null;

            var token = _tokenService.GenerateToken(user);

            return new LoginResponseDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Token = token
            };
        }

        // Get User
        public async Task<UserDto?> GetByIdAsync(int id)
        {
            var user = await _repository.GetUserAsync(id);

            if (user == null)
                return null;

            return MapToDto(user);
        }

        // Update
        public async Task<bool> UpdateAsync(int id, UpdateUserDto dto)
        {
            var user = await _repository.GetUserAsync(id);

            if (user == null)
                return false;

            var existingEmail =
                await _repository.GetUserByEmailAsync(dto.Email);

            if (existingEmail != null && existingEmail.Id != id)
                return false;

            user.Name = dto.Name;
            user.Email = dto.Email;

            await _repository.UpdateAsync(user);

            return true;
        }

        // Delete
        public async Task<bool> DeleteAsync(int id)
        {
            var user = await _repository.GetUserAsync(id);

            if (user == null)
                return false;

            await _repository.DeleteAsync(user);

            return true;
        }

        private UserDto MapToDto(User user)
        {
            return new UserDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email
            };
        }
    }
}
