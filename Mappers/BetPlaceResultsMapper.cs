using Betting.Application.BetResult;
using Microsoft.AspNetCore.Mvc;

namespace Betting.Api.Mappers
{
    public static class BetPlaceResultsMapper
    {
        public static IActionResult MapToHttpResult(this ControllerBase controller, PlaceBetResult placeBetResult)
        {
            return placeBetResult switch
            {
                PlaceBetAlreadyPlaced alreadyPlaced => controller.Ok(),
                PlaceBetInsufficientFunds => controller.Problem(statusCode: 422, title: "Insufficient funds for placing the bet"),
                PlaceBetNotFound => controller.Problem(statusCode: 404, title: "Bet not found"),
                PlaceBetMismatch => controller.Problem(statusCode: 422, title: "Bet mismatch"),
                PlaceBetDataInconsistency => controller.Problem(statusCode: 500, title: "Data inconsistency detected"),
                PlaceBetInProgress => controller.Problem(statusCode: 409, title: "Bet placement in progress"),
                _ => throw new InvalidOperationException($"Unmapped result: {placeBetResult.GetType().Name}")
            };
        }
    }
}
