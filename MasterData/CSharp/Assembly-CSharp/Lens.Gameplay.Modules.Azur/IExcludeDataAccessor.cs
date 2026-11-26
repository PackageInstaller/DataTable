namespace Lens.Gameplay.Modules.Azur;

public interface IExcludeDataAccessor
{
	EAOIExcludeType excludeType { get; }

	int excludeId { get; }
}
