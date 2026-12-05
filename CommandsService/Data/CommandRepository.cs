using CommandsService.Models;
using System.Runtime.InteropServices;

namespace CommandsService.Data
{
    public class CommandRepository : ICommandRepository
    {
        private readonly AppDbContext _context;

        public CommandRepository(AppDbContext context)
        {
            _context = context;
        }
        public void CreateCommand(Command command, int PlatformId)
        {
            if (command == null)
            {
                throw new ArgumentNullException(nameof(command));
            }

            command.PlatformId = PlatformId;
            _context.Commands.Add(command);
        }

        public void CreatePlatform(Platform platform)
        {
            if (platform == null)
            {
                throw new ArgumentNullException(nameof(platform));
            }
            _context.Platforms.Add(platform);
        }

        public IEnumerable<Platform> GetAllPlatforms()
        {
            return _context.Platforms.ToList();
        }

        public Command GetCommand(int PlatformId, int CommandId)
        {
            return _context.Commands.Where(c => c.PlatformId == PlatformId && c.Id == CommandId).FirstOrDefault();
        }

        public IEnumerable<Command> GetCommandsForPlatform(int PlatformId)
        {
            return(_context.Commands.Where(c => c.PlatformId == PlatformId));
        }

        public bool PlatformExists(int PlatformId)
        {
            return (_context.Commands.Any(c => c.PlatformId == PlatformId));
        }

        public bool SaveChanges()
        {
            return(_context.SaveChanges() > 0);
        }
    }
}
