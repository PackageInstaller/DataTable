namespace Azur.Gameplay.WorldAbility.Ecology;

public interface IEcologyManager
{
	bool StartEcology(IEcologyData data, out int ecologyId);

	bool StopEcology(EcologyActionType type, int ecologyId);
}
