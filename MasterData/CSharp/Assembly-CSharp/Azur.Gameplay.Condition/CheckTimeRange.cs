using System.Collections.Generic;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Condition;

public class CheckTimeRange : WorldCondBase
{
	private int m_StartHour;

	private int m_EndHour;

	protected override ECondType OnGetCondType()
	{
		return ECondType.CheckTimeRange;
	}

	protected override void OnInit(List<int> cond)
	{
		if (cond == null || cond.Count <= 2)
		{
			MJLog.LogError("ConditionManager.Condition_CheckTimeRange failed, args.count != 2");
			return;
		}
		m_StartHour = cond.SafeGetDataSlient(1, 0);
		m_EndHour = cond.SafeGetDataSlient(2, 0);
	}

	protected override bool OnCheckCond()
	{
		int nowHour = GameTime.GetNowHour();
		if (m_StartHour < m_EndHour)
		{
			if (nowHour >= m_StartHour)
			{
				return nowHour < m_EndHour;
			}
			return false;
		}
		if (m_StartHour > m_EndHour)
		{
			bool num = nowHour >= m_StartHour && nowHour <= 24;
			bool flag = nowHour >= 0 && nowHour < m_EndHour;
			return num | flag;
		}
		return true;
	}

	protected override void OnClear()
	{
		m_StartHour = 0;
		m_EndHour = 0;
	}
}
