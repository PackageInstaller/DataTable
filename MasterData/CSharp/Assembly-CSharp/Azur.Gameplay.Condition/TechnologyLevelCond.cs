using System.Collections.Generic;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;

namespace Azur.Gameplay.Condition;

public class TechnologyLevelCond : WorldCondBase
{
	private int techTreeId;

	private int techTreeLevel;

	protected override ECondType OnGetCondType()
	{
		return ECondType.TechnologyLevel;
	}

	protected override void OnInit(List<int> cond)
	{
		if (cond == null || cond.Count < 3)
		{
			MJLog.LogError("ConditionManager.TechnologyLevelCond failed, args.count != 3");
			return;
		}
		techTreeId = cond.SafeGetDataSlient(1, 0);
		techTreeLevel = cond.SafeGetDataSlient(2, 0);
	}

	protected override bool OnCheckCond()
	{
		return StoreManager.GetStore<TechnologyStore>().getCurTechnologyMaxLevelById(techTreeId) >= techTreeLevel;
	}

	protected override string OnShowMsg()
	{
		return base.OnShowMsg();
	}

	protected override void OnClear()
	{
	}
}
