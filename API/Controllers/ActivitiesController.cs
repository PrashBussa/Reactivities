using System;
using Application.Activities.Commands;
using Application.Activities.Queries;
using Domain;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Persistence;
using SQLitePCL;

namespace API.Controllers;

public class ActivitiesController : BaseAPIController
{   
   
    [HttpGet]
    [Route("activities")]
    public async Task<ActionResult<List<Activity>>> GetActivities()
    {
       // return await _context.Activities.ToListAsync();  
       return await Mediator.Send(new GetActivities.Query());
    }
    [HttpGet("{id}")]
    public async Task<ActionResult<Activity>> GetActivityDetails(string id)
    {
        //var activity = await _context.Activities.FindAsync(id);
        //if (activity == null) return NotFound();
        //return activity;
        return await Mediator.Send(new GetActivityDetails.Query{Id = id});
    }
    // [HttpGet("bytitle/{title}")]
    // public async Task<ActionResult<Activity>> GetActivityByTitle(string title)
    // {
    //     var activity = await _context.Activities.FirstOrDefaultAsync(a => a.Title == title);
    //     if (activity == null) return NotFound();
    //     return activity;
    // }

    [HttpPost]
    public async Task<ActionResult<string>> CreateActivity(Activity activity)
    {
        return await Mediator.Send(new CreateActivity.Command{Activity = activity});
    }

    [HttpPut]
    public async Task<ActionResult> EditActivity(Activity activity)
    {
       await (Mediator.Send(new EditActivity.Command{Activity = activity}));
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteActivity(string id)
    {
        await Mediator.Send(new DeleteActivity.Command{Id = id});
        return NoContent();
    }
}
