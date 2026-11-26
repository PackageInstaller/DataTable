namespace Azur.Gameplay.WorldAbility.Ecology;

public interface IEcologyData
{
	EcologyActionType GetEcologyActionType();

	int GetEcologyId();

	void SetEcologyId(int id);
}
