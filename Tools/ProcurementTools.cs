using Microsoft.SemanticKernel;
using System.ComponentModel;
namespace MatriProfileService.Tools
    {
    public class ProcurementTools
        {
        [KernelFunction, Description("Check if a budget code has funds")]
        public async Task<string> CheckBudgetAsync(
       [Description("Budget code")] string budgetCode)
            {
            // TODO: call finance microservice
            return $"Budget {budgetCode}: AvailableFunds=2500";
            }
        }
    }
