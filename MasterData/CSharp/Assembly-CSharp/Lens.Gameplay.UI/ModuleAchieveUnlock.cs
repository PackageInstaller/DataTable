using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class ModuleAchieveUnlock : BaseUIModulesUnlock
{
	public ModuleAchieveUnlock()
	{
		m_moduleName = "moduleAchieve";
	}

	public override void Register(bool isRegist)
	{
		base.Register(isRegist);
		if (isRegist)
		{
			EventAdapter<EAchievementEvent>.instance?.Listen(EAchievementEvent.RefreshTrackAchieve, refreshTrackAchieve);
		}
		else
		{
			EventAdapter<EAchievementEvent>.instance?.Cancel(EAchievementEvent.RefreshTrackAchieve, refreshTrackAchieve);
		}
	}

	public override bool IsUnlock()
	{
		return AchievementStore.GetStore().GetAchieveTrackID() != -1;
	}

	private void refreshTrackAchieve(EAchievementEvent id, VarList args)
	{
		if (!isUnlocked)
		{
			isUnlocked = AchievementStore.GetStore().GetAchieveTrackID() != -1;
		}
	}
}
