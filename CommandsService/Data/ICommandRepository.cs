using CommandsService.Models;

namespace CommandsService.Data
{
    public interface ICommandRepository
    {
        bool SaveChanges();

        //Platforms
        IEnumerable<Platform> GetAllPlatforms();
        bool PlatformExists(int PlatformId);
        bool ExternalPlatformExists(int ExternalPlatformId);
        void CreatePlatform(Platform platform);

        //Commands
        IEnumerable<Command> GetCommandsForPlatform(int PlatformId);
        Command GetCommand(int PlatformId, int CommandId);
        void CreateCommand(Command command, int PlatformId);
    }
}
