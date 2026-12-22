using Betting.Api.DTOs;
using Betting.Api.Mappers;
using Betting.Application;
using Betting.Application.BetResult;
using Betting.Application.Commands;
using Betting.Application.Services;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Betting.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class BettingController : ControllerBase
    {
        private readonly ILogger<BettingController> _logger;
        private readonly IBettingService _bettingService;
        private readonly IUserService _userService;

        public BettingController(ILogger<BettingController> logger, IBettingService bettingService, IUserService userService)
        {
            _logger = logger;
            _bettingService = bettingService;
            _userService = userService;
        }

        [HttpPost]
        public async Task<IActionResult> PlaceBet([FromBody] PlacedBetRequest request, [FromHeader] Guid IdempotencyKey, [FromHeader] Guid UserId, CancellationToken cancellationToken)
        {
            var user = await _userService.GetUserByIdAsync(UserId, cancellationToken);

            if(user == null)
            {
                return Problem(statusCode: 404, title: "User not found");
            }

            var command = new PlacedBetCommand(request.SelectionId, request.Stake, request.Odds, UserId, IdempotencyKey, user.WalletId, Model.BetStatus.Open, RequestParser.ParseRequestHash(JsonConvert.SerializeObject(request)));
            var betPlacedResult = await _bettingService.PlaceBetAsync(command, cancellationToken);

            if (betPlacedResult is PlaceBetPlaced placed)
            {
                return CreatedAtAction(nameof(GetPlacedBetById), new { id = placed.PlacedBet.PlacedBetId }, placed.PlacedBetResponse());
            }

            return this.MapToHttpResult(betPlacedResult);               
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetPlacedBetById(Guid id, CancellationToken cancellationToken)
        {
            var placedBet = await _bettingService.GetPlacedBetByIdAsync(id, cancellationToken);
            if (placedBet == null)
            {
                return NotFound();
            }
            return Ok(placedBet);
        }
    }
}
