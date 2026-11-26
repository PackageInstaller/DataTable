using Azur.Core.MMap;

namespace Lens.Gameplay.Modules.BigWorld;

public class PetHenshinTransmitArgs : BaseTransmitArgs
{
	public bool isStart;

	public ConfigTPetHenshinElementParams elementConfig;

	public int targetPetConfigID;

	public int endSkillID;

	public override void OnReset()
	{
		base.OnReset();
		isStart = false;
		elementConfig = default;
		targetPetConfigID = 0;
		endSkillID = 0;
	}
}
