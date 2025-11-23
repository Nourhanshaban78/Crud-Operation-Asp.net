using GameZone.Attributes;

namespace GameZone.ViewModels
{
    public class EditGamesOfViewModels : GameFormViewModels
    {
        public int Id { get; set; }
        public string? CurrentCover { get; set; }

        [AllowedExtentionsAttributes(FileSettings.allowedExtentions)
          , MaxFileSize(FileSettings.MaxFileBytes)]

        public IFormFile? Cover { get; set; } = default!;  // Note ? ==> nullable Can edit or not 
    }
}
