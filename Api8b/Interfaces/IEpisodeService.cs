using Api8b.Models;

namespace Api8b.Interfaces
{
    public interface IEpisodeService
    {
        Task<List<Episode>> GetEpisodesAsync();
    }
}
