using api.Dtos.Comments;
using api.models;

namespace api.Mappers
{
    public static class CommentMapper
    {
        public static CommentDto ToCommentDto(this Comment c)
        {
            return new CommentDto
            {
                Id = c.Id,
                Title = c.Title,
                Content = c.Content,
                CreatedOn = c.CreatedOn
            };
        }

        public static Comment ToCommentFromCreateDto(this CreateCommentDto dto)
        {
            return new Comment
            {
                Title = dto.Title,
                Content = dto.Content,
                StockId = dto.StockId,
                CreatedOn = DateTime.Now
            };
        }

        public static Comment ToCommentFromUpdateDto(this UpdateCommentDto dto)
        {
            return new Comment
            {
                Title = dto.Title,
                Content = dto.Content,
                StockId = dto.StockId,
                CreatedOn = DateTime.Now // Optional: preserve old date if needed
            };
        }
    }
}
