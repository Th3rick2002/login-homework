using WebApplication1.Models;

namespace WebApplication1.Repository.Interface;

public interface IRoomRepository
{
    Task<List<Room>> GetAllRooms();
    Task AddRoom(Room room);
    
    Task<Room?> GetRoomById(int id);
    Task UpdateRoom(Room room);
    Task DeleteRoom(int id);
}