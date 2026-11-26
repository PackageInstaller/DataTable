using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.WorldAbility;

public class TagAbilityParamsData : ITransmitArgs
{
	public int abilityRid;

	public bool isResult;

	public void OnReset()
	{
		abilityRid = 0;
		isResult = false;
	}
}
