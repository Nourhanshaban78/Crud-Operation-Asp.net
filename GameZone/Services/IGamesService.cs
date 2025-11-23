namespace GameZone.Services
{
    public interface IGamesService
    {
        IEnumerable<Game> getAll();
        Game? GetById(int id);
        Task Create(CreateGamesOfViewModels model);
        Task <Game?> update(EditGamesOfViewModels model);
        bool Delete (int id);
    }
}
