using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;
using WebApplication1.Repository.Interface;

namespace WebApplication1.Controllers;

[Authorize]
public class RoomController : Controller
{
    private readonly IRoomRepository _roomRepository;
    
    public RoomController(IRoomRepository roomRepository)
    {
        _roomRepository = roomRepository;
    }
    
    public async Task<IActionResult> Index()
    {
        var rooms = await _roomRepository.GetAllRooms();
        return View(rooms);
    }
    
    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Room room)
    {
        if (!ModelState.IsValid)
            return View(room);

        await _roomRepository.AddRoom(room);
        return RedirectToAction("Index");
    }


    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var room = await _roomRepository.GetRoomById(id);
        if (room == null) return NotFound();
        
        return View(room);
    }
    
    [HttpPost]
    public async Task<IActionResult> Edit(Room room)
    {
        if (!ModelState.IsValid)
            return View(room);

        await _roomRepository.UpdateRoom(room);
        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult Delete(int id)
    {
        _roomRepository.DeleteRoom(id);
        return RedirectToAction("Index");
    }
}