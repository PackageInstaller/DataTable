using Azur.Gameplay.PlayerModule;

namespace Lens.Gameplay.Modules.BigWorld;

public class SwitchHeroTransmitArgs : BaseTransmitArgs
{
	public int lastId;

	public int switchHeroId;

	public bool freezeEnterSkill;

	public bool freezeLeaveSkill;

	public ESwitchSource switchSource;

	public override void OnReset()
	{
		lastId = 0;
		switchHeroId = 0;
		freezeEnterSkill = false;
		freezeLeaveSkill = false;
		switchSource = ESwitchSource.Normal;
		base.OnReset();
	}
}
