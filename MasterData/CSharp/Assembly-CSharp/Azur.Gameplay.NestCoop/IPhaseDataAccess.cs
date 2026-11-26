namespace Azur.Gameplay.NestCoop;

public interface IPhaseDataAccess
{
	NestCoopDataHandler DataHandler { get; }

	NestCoopModuleAdapter ModuleAdapter { get; }
}
