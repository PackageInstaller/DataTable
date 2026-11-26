namespace Azur.Gameplay.WorldAbility.Ecology;

public interface IEcologyActionDataManager
{
	void SetGroupData(IEcologyData data);

	bool GetGroupData(int ecologyId, out IEcologyActionData data);
}
