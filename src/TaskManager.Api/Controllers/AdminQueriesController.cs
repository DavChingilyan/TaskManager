using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManager.Api.DTOs;
using TaskManager.Api.Extensions;
using TaskManager.Api.Services;

namespace TaskManager.Api.Controllers;

[ApiController]
[Authorize(Roles = "Admin")]
[Route("api/admin/queries")]
public class AdminQueriesController : ControllerBase
{
    private readonly IUserQueryService _service;

    public AdminQueriesController(IUserQueryService service) => _service = service;

    [HttpPost]
    public async Task<ActionResult<IReadOnlyList<UserQueryResponse>>> Send(SendQueryRequest request)
    {
        var created = await _service.SendAsync(User.GetUserId(), request);
        return Ok(created);
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<UserQueryResponse>>> Search([FromQuery] UserQuerySearchRequest request) =>
        Ok(await _service.SearchAsync(request));
}