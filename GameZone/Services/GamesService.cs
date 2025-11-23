


using Microsoft.EntityFrameworkCore;

namespace GameZone.Services
{
    public class GamesService : IGamesService
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly string _imagespath;

        public GamesService(ApplicationDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
            _imagespath = $"{_webHostEnvironment.WebRootPath}{FileSettings.imagesPath}"; // path of images 
        }
        public async Task Create(CreateGamesOfViewModels model)
        {
            var CoverName = await SaveCover(model.Cover);
            // stream.Dispose();  we can't use dispose because we use (using)

            Game game = new() {
                Name = model.Name,
                CategoryId = model.CategoryId,
                Description = model.Description,
                Cover = CoverName,
                Devices = model.SelectedDevices.Select(d => new GameDevice { DeviceId = d }).ToList()
            };
            _context.Add(game);
            _context.SaveChanges();

        }

        public async Task<Game?> update(EditGamesOfViewModels model)
        {
            var game = _context.Games.
                Include(g => g.Devices).
                SingleOrDefault(g => g.Id == model.Id);

            if (game is null)
                return null;

            var hasnewCover = model.Cover is not null; // to add a new cover
            var oldCover = game.Cover;   // to keep the old cover name to deleted form server

            game.Name = model.Name;
            game.Description = model.Description;
            game.CategoryId = model.CategoryId;
            game.Devices = model.SelectedDevices.Select(d => new GameDevice { DeviceId = d }).ToList();

            if (hasnewCover)    // chech if add  a new cover or not 
            {
                 game.Cover = await SaveCover(model.Cover!);   // to save a new cover in server
            }

            var effectedRows = _context.SaveChanges(); //  to save all  data with a new cover

            if(effectedRows > 0) //check if effectrow >0 it's main that we add a new data
            {
                if (hasnewCover) // check the server if add a new cover  
                {
                    var cover = Path.Combine(_imagespath, oldCover); // if yes delete a old cover name from database and server
                    File.Delete(cover);
                }
                return game;
            }
            else
            {
                var cover = Path.Combine(_imagespath,game.Cover); 
                File.Delete(cover);
                return null;
            }




        }

        private async Task<string> SaveCover(IFormFile cover){
            var CoverName = $"{Guid.NewGuid()} {Path.GetExtension(cover.FileName)} "; //name of file 
            var path = Path.Combine(_imagespath, CoverName); // root path

            using var stream = File.Create(path);
            await cover.CopyToAsync(stream);
            return CoverName;


        }



        public IEnumerable<Game> getAll()
        {
            return _context.Games.
                Include(g=>g.Category).
                Include(g=>g.Devices).
                ThenInclude(d=>d.Device).
                AsNoTracking().ToList();

        }

        public Game? GetById(int id)
        {
            return _context.Games.
                Include(g => g.Category).
                Include(g => g.Devices).
                ThenInclude(d => d.Device).
                SingleOrDefault(g=>g.Id== id);
        }

        public bool Delete(int id)
        {
            var isDeleted = false;  // is delete not true 
            var game = _context.Games.Find(id); // find id that i need to deleted 

            if (game is null)  //check if id null or not
                return isDeleted;   //null is deleted
            _context.Remove(game); // no it's not null  remove id 
            var effectedRow = _context.SaveChanges();  // save all changes 
            if (effectedRow > 0)   // check row show if id  was deleted or not 

            {
                isDeleted = true;   // ture   
                var cover = Path.Combine(_imagespath, game.Cover);  //find cover name and path 
                File.Delete(cover);   // delete it 
            }
            return isDeleted;  // return that id was deleted 

        }
    }
}
