using Azur.Gameplay.PlayerModule;

namespace Lens.Gameplay.Modules.BigWorld;

public class SwitchHeroEventArgs : BaseEventArgs
{
	public int currentControlHeroId;

	public int switchHeroId;

	public bool force;

	public bool freezeEnterSkill;

	public bool freezeLeaveSkill;

	public ESwitchSource switchSource;

	public override void OnReset()
	{
		currentControlHeroId = 0;
		switchHeroId = 0;
		force = false;
		switchSource = ESwitchSource.Normal;
		base.OnReset();
	}
}
