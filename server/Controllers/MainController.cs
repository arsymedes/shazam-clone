using Microsoft.AspNetCore.Mvc;
using ShazamClone.Models.Entities;
using ShazamClone.Models.Requests;
using ShazamClone.Services;
using ShazamClone.Helpers;

namespace server.Controllers
{
    [Route("api/v1")]
    [ApiController]
    public class MainController : ControllerBase
    {
        private readonly MainService _mainService;

        public MainController(MainService mainService)
        {
            _mainService = mainService;
        }

        [HttpGet("song")]
        public async Task<ActionResult<Page<SongEntity>>> GetSongs(int pageIndex, int pageSize)
        {
            return await _mainService.GetSongs(pageIndex, pageSize);
        }

        [HttpPost("song")]
        public async Task<ActionResult<int>> UploadSong(UploadSongRequest uploadRequest)
        {
            return await _mainService.ProcessNewSong(uploadRequest);
        }

        [HttpPost("match")]
        public async Task<ActionResult<List<SongEntity>>> FindMatches(IFormFile file)
        {
            return await _mainService.FindMatches(file);
        }
    }
}
