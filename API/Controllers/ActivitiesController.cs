using System;
using Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Persistence;

namespace API.Controllers;

public class ActivitiesController : BaseAPIController
{
    private readonly AppDBContext _context;
    public ActivitiesController(AppDBContext context) 
    {
        this._context = context;
    }
    [HttpGet]
    [Route("activities")]
    public async Task<ActionResult<List<Activity>>> GetActivities()
    {
        return await _context.Activities.ToListAsync();  
    }
    [HttpGet("{id}")]
    public async Task<ActionResult<Activity>> GetActivityDetails(string id)
    {
        var activity = await _context.Activities.FindAsync(id);
        if (activity == null) return NotFound();
        return activity;
    }
    [HttpGet("bytitle/{title}")]
    public async Task<ActionResult<Activity>> GetActivityByTitle(string title)
    {
        var activity = await _context.Activities.FirstOrDefaultAsync(a => a.Title == title);
        if (activity == null) return NotFound();
        return activity;
    }
}
