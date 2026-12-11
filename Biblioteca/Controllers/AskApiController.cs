using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.AI;

namespace Biblioteca.Controllers;

[ApiController]
[Route("api/ask")]
public class AskApiController(DocumentIndex index, [FromKeyedServices("ollama")] IChatClient chat) : ControllerBase
{
    private const double WinningThreshold = 0.65;

    public record AskApiRequest(string Question);
    public record AskApiResponse(string Answer, double TopScore, bool Answered, string? SourceTitle);

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] AskApiRequest req, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(req.Question))
            return BadRequest("Întrebarea nu poate fi goală.");

        var hits = await index.SearchAsync(req.Question, 3, "regulament", ct);
        double topScore = hits.FirstOrDefault()?.Score ?? 0.0;
        var validHits = hits.Where(h => h.Score >= WinningThreshold).ToList();

        if (validHits.Count == 0)
        {
            return Ok(new AskApiResponse(
                Answer: "Regulamentul nu precizează. Întrebați personalul bibliotecii.",
                TopScore: topScore,
                Answered: false,
                SourceTitle: null));
        }

        var fragmente = string.Join("\n\n",
            validHits.Select((s, i) => $"[{i + 1}] {s.Title}\n{s.Text}"));

        List<ChatMessage> messages =
        [
            new(ChatRole.System,
                "Ești asistentul Bibliotecii FSEGA. Răspunzi în limba română, DOAR pe baza fragmentelor primite. " +
                "Citează fragmentele cu [1], [2]. Dacă răspunsul nu există, spune: „Regulamentul nu precizează.”"),
            new(ChatRole.User, $"Fragmente:\n{fragmente}\n\nÎntrebare: {req.Question}")
        ];

        var response = await chat.GetResponseAsync(messages, cancellationToken: ct);
        return Ok(new AskApiResponse(
            Answer: response.Text ?? "",
            TopScore: topScore,
            Answered: true,
            SourceTitle: validHits[0].Title));
    }
}