using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace FCamara.CommissionCalculator.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CommisionController : ControllerBase
    {
        private const decimal FCamaraLocalRate = 0.20m;
        private const decimal FCamaraForeignRate = 0.35m;
        private const decimal CompetitorLocalRate = 0.02m;
        private const decimal CompetitorForeignRate = 0.0755m;

        [ProducesResponseType(typeof(CommissionCalculationResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost]
        public IActionResult Calculate([FromBody] CommissionCalculationRequest calculationRequest)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);


            var fCamaraLocalCommission = calculationRequest.LocalSalesCount * calculationRequest.AverageSaleAmount * FCamaraLocalRate;
            var fCamaraForeignCommission = calculationRequest.ForeignSalesCount * calculationRequest.AverageSaleAmount * FCamaraForeignRate;
            var fCamaraTotal = fCamaraLocalCommission + fCamaraForeignCommission;

        
            var competitorLocalCommission = calculationRequest.LocalSalesCount * calculationRequest.AverageSaleAmount * CompetitorLocalRate;
            var competitorForeignCommission = calculationRequest.ForeignSalesCount * calculationRequest.AverageSaleAmount * CompetitorForeignRate;
            var competitorTotal = competitorLocalCommission + competitorForeignCommission;

            var response = new CommissionCalculationResponse
            {
                FCamaraCommissionAmount = Math.Round(fCamaraTotal, 2, MidpointRounding.AwayFromZero),
                CompetitorCommissionAmount = Math.Round(competitorTotal, 2, MidpointRounding.AwayFromZero)
            };

            return Ok(response);
        }
    }

    public class CommissionCalculationRequest
    {
        [Range(0, int.MaxValue, ErrorMessage = "The number of local sales must be greater than or equal to zero.")]
        public int LocalSalesCount { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "The number of international sales must be greater than or equal to zero.")]
        public int ForeignSalesCount { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "The average sales value be greater than zero.")]
        public decimal AverageSaleAmount { get; set; }
    }

    public class CommissionCalculationResponse
    {
        public decimal FCamaraCommissionAmount { get; set; }
        public decimal CompetitorCommissionAmount { get; set; }
    }
}
