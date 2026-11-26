using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Condition;

public class TimeLimitOpenCond : WorldCondBase
{
	private int m_TimelimitId;

	protected override ECondType OnGetCondType()
	{
		return ECondType.TimelimitOpen;
	}

	protected override void OnInit(List<int> cond)
	{
		if (cond == null || cond.Count < 2)
		{
			MJLog.LogError("TimelimitOpenCond 参数不足，需要 condType#timelimitId", ELogModule.Condition);
		}
		else
		{
			m_TimelimitId = cond.get_Item(1);
		}
	}

	protected override bool OnCheckCond()
	{
		double nowServer = TimeUtility.NowServer;
		return AzurWorld.CommonTimeManager.IsTimeLimitOnline(m_TimelimitId, nowServer);
	}

	protected override void OnClear()
	{
		m_TimelimitId = 0;
	}
}
