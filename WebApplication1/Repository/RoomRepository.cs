using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
using WebApplication1.Repository.Interface;

namespace WebApplication1.Repository;

public class RoomRepository : IRoomRepository
{
    private readonly AppDBContext _context;
    
    public RoomRepository(AppDBContext context)
    {
        _context = context;
    }
    
    public async Task<List<Room>> GetAllRooms()
    {
        return await _context.Rooms.ToListAsync();
    }
    
    public async Task AddRoom(Room room)
    {
        _context.Rooms.Add(room);
        await _context.SaveChangesAsync();
    }

    public async Task<Room?> GetRoomById(int id)
    {
        return _context.Rooms.Find(id);
    }

    public async Task UpdateRoom(Room room)
    {
        _context.Rooms.Update(room);
        _context.SaveChanges();
    }

    public async Task DeleteRoom(int id)
    {
        var room = _context.Rooms.Find(id);
        if (room == null) return;
        
        _context.Rooms.Remove(room);
        _context.SaveChanges();
    }
}