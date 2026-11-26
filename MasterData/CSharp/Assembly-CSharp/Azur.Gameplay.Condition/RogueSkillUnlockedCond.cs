using System.Collections.Generic;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Condition;

public class RogueSkillUnlockedCond : WorldCondBase
{
	private int m_skillId;

	protected override ECondType OnGetCondType()
	{
		return ECondType.RogueSkillUnlocked;
	}

	protected override void OnInit(List<int> cond)
	{
		if (cond == null || cond.Count <= 1)
		{
			MJLog.LogError("ConditionManager.CheckPlayerLevel failed, args.count != 2");
		}
		else
		{
			m_skillId = cond.SafeGetDataSlient(1, 0);
		}
	}

	protected override bool OnCheckCond()
	{
		return AzurWorld.rogueMgr.rogueGlobalData.rogueSkillData.GetSkillHasUnlocked(m_skillId);
	}

	protected override void OnClear()
	{
		m_skillId = 0;
	}
}
