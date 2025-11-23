using GameZone.Attributes;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Runtime.CompilerServices;

namespace GameZone.ViewModels
{
    public class CreateGamesOfViewModels:GameFormViewModels
    {

        //validate Extentions and size
        [AllowedExtentionsAttributes(FileSettings.allowedExtentions)
            ,MaxFileSize(FileSettings.MaxFileBytes)]
        
        public IFormFile Cover { get; set; } = default!;


    }
}
