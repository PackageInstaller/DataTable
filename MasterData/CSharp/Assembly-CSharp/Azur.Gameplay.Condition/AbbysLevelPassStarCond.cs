using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;

namespace Azur.Gameplay.Condition;

public class AbbysLevelPassStarCond : WorldCondBase
{
	private int m_abbysLevelId;

	private int m_targetStarNum;

	protected override ECondType OnGetCondType()
	{
		return ECondType.AbbysLevelPassStar;
	}

	protected override void OnInit(List<int> cond)
	{
		if (cond == null || cond.Count <= 2)
		{
			MJLog.LogError("ConditionManager.AbbysLevelPassStarCond failed, args.count != 3");
			return;
		}
		m_abbysLevelId = cond.SafeGetDataSlient(1, 0);
		m_targetStarNum = cond.SafeGetDataSlient(2, 0);
	}

	protected override bool OnCheckCond()
	{
		bool result = false;
		if (StoreManager.GetStore<AbbysStore>().HasLevelPassed(m_abbysLevelId) && StoreManager.GetStore<AbbysStore>().OnLevelMaxStar(m_abbysLevelId) >= m_targetStarNum)
		{
			result = true;
		}
		return result;
	}

	protected override void OnClear()
	{
		m_abbysLevelId = 0;
		m_targetStarNum = 0;
	}
}
