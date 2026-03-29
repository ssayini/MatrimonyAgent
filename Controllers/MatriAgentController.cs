using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.OpenAI;
using OpenAI.Chat;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.OpenAI;
namespace MatriProfileService.Controllers
    {
    [Route("api/MatriAgent")]
    [ApiController]
    public class MatriAgentController : ControllerBase
        {
        private readonly Kernel _kernel;
        public MatriAgentController(Kernel kernel) => _kernel = kernel;       
        public record AgentRequest(string Prompt);
        [HttpPost("run")]
        public async Task<IActionResult> Run([FromBody] AgentRequest req)
            {
            var chat = _kernel.GetRequiredService<IChatCompletionService>();

            // Strong system instruction keeps the agent safe and on-task
            var history = new ChatHistory("""
You are an enterprise assistant. Use tools when needed.
Do not invent data. If a tool is required, call it. 
Return a concise final answer.
""");

            history.AddUserMessage(req.Prompt);

      var result = await chat.GetChatMessageContentAsync(
      history,
      new OpenAIPromptExecutionSettings
          {
          ToolCallBehavior = ToolCallBehavior.AutoInvokeKernelFunctions
          },
      _kernel
  );

            return Ok(new { answer = result.Content });
            }
        
    
        }
    }
