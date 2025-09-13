using Microsoft.AspNetCore.Mvc;
using DogApi.Models;
using DogApi.Services;

namespace DogApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DogsController : ControllerBase
    {
        private readonly IDogService _dogService;

        public DogsController(IDogService dogService)
        {
            _dogService = dogService;
        }

        /// <summary>
        /// Cria um novo cachorro
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<Dog>> CreateDog([FromBody] CreateDogRequest request)
        {
            if (string.IsNullOrEmpty(request.Nome) || string.IsNullOrEmpty(request.Apelido))
            {
                return BadRequest("Nome e Apelido são obrigatórios");
            }

            var dog = await _dogService.CreateDogAsync(request);
            return CreatedAtAction(nameof(GetDog), new { id = dog.Id }, dog);
        }

        /// <summary>
        /// Busca um cachorro por ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<Dog>> GetDog(int id)
        {
            var dog = await _dogService.GetDogByIdAsync(id);
            if (dog == null)
            {
                return NotFound($"Cachorro com ID {id} não encontrado");
            }
            return Ok(dog);
        }

        /// <summary>
        /// Lista todos os cachorros
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<List<Dog>>> GetAllDogs()
        {
            var dogs = await _dogService.GetAllDogsAsync();
            return Ok(dogs);
        }

        /// <summary>
        /// Atualiza nome e/ou apelido de um cachorro
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult<Dog>> UpdateDog(int id, [FromBody] UpdateDogRequest request)
        {
            var dog = await _dogService.UpdateDogAsync(id, request);
            if (dog == null)
            {
                return NotFound($"Cachorro com ID {id} não encontrado");
            }
            return Ok(dog);
        }

        /// <summary>
        /// Atualiza o status de um cachorro
        /// </summary>
        [HttpPatch("{id}/status")]
        public async Task<ActionResult<Dog>> UpdateDogStatus(int id, [FromBody] UpdateDogStatusRequest request)
        {
            var dog = await _dogService.UpdateDogStatusAsync(id, request);
            if (dog == null)
            {
                return NotFound($"Cachorro com ID {id} não encontrado");
            }
            return Ok(dog);
        }

        /// <summary>
        /// Deleta um cachorro
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteDog(int id)
        {
            var deleted = await _dogService.DeleteDogAsync(id);
            if (!deleted)
            {
                return NotFound($"Cachorro com ID {id} não encontrado");
            }
            return NoContent();
        }
    }
}
