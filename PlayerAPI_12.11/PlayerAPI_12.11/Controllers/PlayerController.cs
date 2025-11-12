using Microsoft.AspNetCore.Mvc;
using PlayerAPI_12._11.Model;

namespace PlayerAPI_12._11.Controllers
{
    public class PlayerController : ControllerBase
    {
        public static List<Player> players = new List<Player>() {
            { new Player { id = "1", Vida = 3, QuantidadeItens = 0, PosicaoX = 0f, PosicaoY = 0f, PosicaoZ = 0f } },
        };

        [HttpGet]
        [Route("Player")]
        public IActionResult GetPlayers()
        {
            return Ok(players);
        }

        [HttpGet]
        [Route("Player/{id}")]
        public IActionResult GetPlayerByID(string id)
        {
            var player = players.FirstOrDefault(a => a.id == id);
            if (player == null)
            {
                return NotFound();
            }
            return Ok(player);
        }

        [HttpPost]
        [Route("Player")]
        public IActionResult AddPlayer([FromBody] Player newPlayer)
        {
            players.Add(newPlayer);
            return Ok(newPlayer);
        }

        [HttpPut]
        [Route("Player/{id}")]
        public IActionResult UpdatePlayer(string id, [FromBody] Player UpdatedPlayer)
        {
            var player = players.FirstOrDefault(a => a.id == id);
            if (player == null)
            {
                return NotFound();
            }
            player.Vida = UpdatedPlayer.Vida;
            player.QuantidadeItens = UpdatedPlayer.QuantidadeItens;
            player.PosicaoX = UpdatedPlayer.PosicaoX;
            player.PosicaoY = UpdatedPlayer.PosicaoY;
            player.PosicaoZ = UpdatedPlayer.PosicaoZ;
            return Ok(player);
        }

        [HttpDelete]
        [Route("Player/{Id}")]
        public IActionResult DeletePlayer(string id)
        {
            var player = players.FirstOrDefault(a => a.id == id);
            if (player == null)
            {
                return NotFound();
            }
            players.Remove(player);
            return Ok();
        }
    }
}
