using AutoMapper;
using CommandsService.Data;
using CommandsService.DTOs;
using CommandsService.Models;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.Design;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;
using Command = CommandsService.Models.Command;

namespace CommandsService.Controllers
{
    [Route("api/c/platforms/{platformId}/[controller]")]
    [ApiController]
    public class CommandsController : ControllerBase
    {
        private readonly ICommandRepository _repository;
        private readonly IMapper _mapper;

        public CommandsController(ICommandRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }


        [HttpGet]
        public ActionResult<IEnumerable<CommandReadDTO>> GetCommandsForPlatform(int platformId)
        {
            Console.WriteLine($"--> Hit GetCommandsOfPlatform: {platformId}");
            if (!_repository.PlatformExists(platformId))
            {
                return NotFound();
            }

            var PlatformCommands = _repository.GetCommandsForPlatform(platformId);

            return Ok(_mapper.Map<CommandReadDTO>(PlatformCommands));
        }


        [HttpGet("{commandId}", Name = "GetCommandForPlatform")]

        public ActionResult<CommandReadDTO> GetCommandForPlatform(int platformId, int commandId)
        {
            Console.WriteLine($"--> Hit GetCommandForPlatform: {platformId} / {commandId}");
            if (!_repository.PlatformExists(platformId))
            {
                return NotFound();
            }

            var command = _repository.GetCommand(platformId, commandId);

            return Ok(_mapper.Map<CommandReadDTO>(command));
        }


        [HttpPost]

        public ActionResult<CommandReadDTO> CreateCommandForPlatform(CommandCreateDTO commandCreateDTO, int platformId)
        {
            Console.WriteLine($"--> Hit CreateCommandForPlatform: {platformId}");
            if (!_repository.PlatformExists(platformId))
            {
                return NotFound();
            }

            var command = _mapper.Map<Command>(commandCreateDTO);

            _repository.CreateCommand(command, platformId);
            _repository.SaveChanges();

            var CommandReadDTO = _mapper.Map<CommandReadDTO>(command);

            return CreatedAtAction(nameof(GetCommandForPlatform), new { platformId = platformId, commandid = CommandReadDTO.Id }, CommandReadDTO);
        }
    }
}