using Microsoft.AspNetCore.Mvc;
using api.Interfaces;
using api.Mappers;
using api.models;
using api.Dtos.Comments;
using api.Repositories;

namespace api.Controllers
{
    [Route("api/comment")]
    [ApiController]
    public class CommentController : ControllerBase
    {
        private readonly ICommentRepository _commentRepo;
        private readonly IStockRepository _stockRepo;

        public CommentController(ICommentRepository commentRepo, IStockRepository stockRepo)
        {
            _commentRepo = commentRepo;
            _stockRepo = stockRepo;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var comments = await _commentRepo.GetAllAsync();
            var commentDtos = comments.Select(c => c.ToCommentDto());
            return Ok(commentDtos);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var comment = await _commentRepo.GetByIdAsync(id);
            if (comment == null) return NotFound();

            return Ok(comment.ToCommentDto());
        }

        [HttpPost("{stockId}")]
        public async Task<IActionResult> Create([FromRoute] int stockId, [FromBody] CreateCommentDto commentDto)
        {
            // Validate that stock exists
            var stock = await _stockRepo.GetByIdAsync(stockId);
            if (stock == null)
            {
                return NotFound($"Stock with ID {stockId} not found.");
            }

            // Map and set stock ID
            var model = commentDto.ToCommentFromCreateDto();
            model.StockId = stockId;

            var created = await _commentRepo.CreateAsync(model);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created.ToCommentDto());
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateCommentDto dto)
        {
            var updatedModel = dto.ToCommentFromUpdateDto();
            var updated = await _commentRepo.UpdateAsync(id, updatedModel);

            if (updated == null) return NotFound();

            return Ok(updated.ToCommentDto());
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _commentRepo.DeleteAsync(id);
            if (!deleted) return NotFound();

            return NoContent();
        }
    }
}
