using Microsoft.EntityFrameworkCore;
using DogApi.Models;
using DogApi.Data;

namespace DogApi.Services
{
    public interface IDogService
    {
        Task<Dog> CreateDogAsync(CreateDogRequest request);
        Task<Dog?> GetDogByIdAsync(int id);
        Task<List<Dog>> GetAllDogsAsync();
        Task<Dog?> UpdateDogAsync(int id, UpdateDogRequest request);
        Task<Dog?> UpdateDogStatusAsync(int id, UpdateDogStatusRequest request);
        Task<bool> DeleteDogAsync(int id);
    }

    public class DogService : IDogService
    {
        private readonly DogDbContext _context;

        public DogService(DogDbContext context)
        {
            _context = context;
        }

        public async Task<Dog> CreateDogAsync(CreateDogRequest request)
        {
            var dog = new Dog
            {
                Nome = request.Nome,
                Apelido = request.Apelido,
                StatusAtual = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Dogs.Add(dog);
            await _context.SaveChangesAsync();
            return dog;
        }

        public async Task<Dog?> GetDogByIdAsync(int id)
        {
            return await _context.Dogs.FindAsync(id);
        }

        public async Task<List<Dog>> GetAllDogsAsync()
        {
            return await _context.Dogs.ToListAsync();
        }

        public async Task<Dog?> UpdateDogAsync(int id, UpdateDogRequest request)
        {
            var dog = await _context.Dogs.FindAsync(id);
            if (dog == null)
                return null;

            if (!string.IsNullOrEmpty(request.Nome))
                dog.Nome = request.Nome;

            if (!string.IsNullOrEmpty(request.Apelido))
                dog.Apelido = request.Apelido;

            dog.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return dog;
        }

        public async Task<Dog?> UpdateDogStatusAsync(int id, UpdateDogStatusRequest request)
        {
            var dog = await _context.Dogs.FindAsync(id);
            if (dog == null)
                return null;

            dog.StatusAtual = request.StatusAtual;
            dog.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return dog;
        }

        public async Task<bool> DeleteDogAsync(int id)
        {
            var dog = await _context.Dogs.FindAsync(id);
            if (dog == null)
                return false;

            _context.Dogs.Remove(dog);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
