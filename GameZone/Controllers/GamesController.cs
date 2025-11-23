using GameZone.Services;

namespace GameZone.Controllers
{
    public class GamesController : Controller
    {

        private readonly ICategoriesService _categoriesServices;
        private readonly IDevicesService _devicesService;
        private readonly IGamesService _gamesServices;
        

        public GamesController(ICategoriesService categoriesServices, IDevicesService devicesService, IGamesService gamesServices)
        {
            _categoriesServices = categoriesServices;
            _devicesService = devicesService;
            _gamesServices = gamesServices;
        }

        public IActionResult Index()
        {
            var games = _gamesServices.getAll();
            return View(games);
        }

        public IActionResult Details(int id)
        {
            var game = _gamesServices.GetById(id);
            if (game == null)
                return NotFound();

            return View(game);
        }





        [HttpGet]
        public IActionResult Create()
        {

            CreateGamesOfViewModels viewModels = new() {
                Categories = _categoriesServices.selectListItems(),
               Devices = _devicesService.selectListItems()

            };

            return View(viewModels);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task <IActionResult> Create(CreateGamesOfViewModels model)
        {
            if (!ModelState.IsValid)
            {
                model.Categories = _categoriesServices.selectListItems();
                model.Devices = _devicesService.selectListItems();
              return View(model);

            }

            await _gamesServices.Create(model);

            return  RedirectToAction(nameof(Index));

        }


        [HttpGet]
        public IActionResult Edit(int id)
        {
            var game = _gamesServices.GetById(id);
            if (game == null)
                return NotFound();

            EditGamesOfViewModels viewModels = new()
            {
                Id = id,
                Name = game.Name,
                Description = game.Description,
                CategoryId = game.CategoryId,
                SelectedDevices = game.Devices.Select(d => d.DeviceId).ToList(),
                Categories = _categoriesServices.selectListItems(),
                Devices = _devicesService.selectListItems(),
                CurrentCover = game.Cover
            };
            return View(viewModels);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditGamesOfViewModels model)
        {
            if (!ModelState.IsValid)
            {
                model.Categories = _categoriesServices.selectListItems();
                model.Devices = _devicesService.selectListItems();
                return View(model);

            }

            var game = await _gamesServices.update(model);
                if (game is null)
                return BadRequest();


            return RedirectToAction(nameof(Index));

        }


        [HttpDelete]
        public IActionResult Delete(int id)
        {
            var isDeleted = _gamesServices.Delete(id);
            return isDeleted ? Ok() : BadRequest();

        }
    }
}
