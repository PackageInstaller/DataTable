using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class ModuleMultiMainEnterUnlock : BaseUIModulesUnlock
{
	private MultiTeamStore m_MultiTeamStore => StoreManager.GetStore<MultiTeamStore>();

	public ModuleMultiMainEnterUnlock()
	{
		m_moduleName = "ModuleMultiMainEnter";
	}

	public override void Register(bool isRegist)
	{
		base.Register(isRegist);
		if (isRegist)
		{
			EventAdapter<EMultiTeamEvents>.instance?.Listen(EMultiTeamEvents.MultiTeamInOutTeam, UpdateMatching);
			EventAdapter<EMultiTeamEvents>.instance?.Listen(EMultiTeamEvents.MultiTeamCityShow, ShowTeam);
		}
		else
		{
			EventAdapter<EMultiTeamEvents>.instance?.Cancel(EMultiTeamEvents.MultiTeamInOutTeam, UpdateMatching);
			EventAdapter<EMultiTeamEvents>.instance?.Cancel(EMultiTeamEvents.MultiTeamCityShow, ShowTeam);
		}
	}

	public override bool IsUnlock()
	{
		return false;
	}

	private void UpdateMatching(EMultiTeamEvents id, VarList varList)
	{
		bool flag = varList.GetBool(0);
		isUnlocked = flag;
	}

	private void ShowTeam(EMultiTeamEvents id, VarList varList)
	{
		int teamCount = m_MultiTeamStore.GetTeamCount();
		isUnlocked = teamCount != 0;
	}
}
