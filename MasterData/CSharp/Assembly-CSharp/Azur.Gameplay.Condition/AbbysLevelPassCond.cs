using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;

namespace Azur.Gameplay.Condition;

public class AbbysLevelPassCond : WorldCondBase
{
	private int m_abbysLevelId;

	protected override ECondType OnGetCondType()
	{
		return ECondType.AbbysLevelPass;
	}

	protected override void OnInit(List<int> cond)
	{
		if (cond == null || cond.Count <= 1)
		{
			MJLog.LogError("ConditionManager.CheckPlayerLevel failed, args.count != 2");
		}
		else
		{
			m_abbysLevelId = cond.SafeGetDataSlient(1, 0);
		}
	}

	protected override bool OnCheckCond()
	{
		return StoreManager.GetStore<AbbysStore>().HasLevelPassed(m_abbysLevelId);
	}

	protected override void OnClear()
	{
		m_abbysLevelId = 0;
	}
}
