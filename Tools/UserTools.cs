using Microsoft.SemanticKernel;
using System.ComponentModel;
namespace MatriProfileService.Tools
    {
    public class UserTools
        {
        [KernelFunction, Description("Get a user by email")]
        public async Task<string> GetUserByEmailAsync(
       [Description("Email address")] string email)
            {
            // TODO: query DB / call service
            return $"User found: {email}, Id=123, Role=Admin";
            }
        }
    }
