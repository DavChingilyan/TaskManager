using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManager.Api.DTOs;
using TaskManager.Api.Extensions;
using TaskManager.Api.Services;

namespace TaskManager.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/my-queries")]
public class MyQueriesController : ControllerBase
{
    private readonly IUserQueryService _service;

    public MyQueriesController(IUserQueryService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<UserQueryResponse>>> GetMine() =>
        Ok(await _service.GetMyQueriesAsync(User.GetUserId()));
}