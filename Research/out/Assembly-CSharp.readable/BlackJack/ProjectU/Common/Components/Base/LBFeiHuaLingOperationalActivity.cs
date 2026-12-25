using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class LBFeiHuaLingOperationalActivity : LBOperationalActivityBase
{
	public LBFeiHuaLingOperationalActivity(OperationalActivityInfoBase p1, ILBOperationalActivityEnv p2)
		: base(p1, p2)
	{
	}

	public override bool _0024nke(int p1, out int p2)
	{
		int activityId = m_readOnlyBase.ActivityId;
		Dictionary<int, ConfigDataFeiHuaLingInfo> allConfigDataFeiHuaLingInfo = ConfigDataLoader.Instance.GetAllConfigDataFeiHuaLingInfo();
		if (allConfigDataFeiHuaLingInfo == null)
		{
			p2 = 6907;
			return false;
		}
		KeyValuePair<int, ConfigDataFeiHuaLingInfo> keyValuePair = allConfigDataFeiHuaLingInfo.FirstOrDefault((KeyValuePair<int, ConfigDataFeiHuaLingInfo> keyValuePair2) => keyValuePair2.Value.RelatedActivityId == activityId && keyValuePair2.Value.MissionId == p1);
		if (keyValuePair.Value == null)
		{
			p2 = 6907;
			return false;
		}
		DateTime dateTime = UnnaturalTimeCalculator._0024ANb(m_readOnlyBase.OperationStartTime).AddDays(keyValuePair.Value.OpenDay);
		if (m_env._0024ple() >= dateTime)
		{
			p2 = 0;
			return true;
		}
		p2 = 6907;
		return false;
	}

	public override void _0024Nke()
	{
		base._0024Nke();
		int activityId = m_readOnlyBase.ActivityId;
		Dictionary<int, ConfigDataFeiHuaLingInfo> allConfigDataFeiHuaLingInfo = ConfigDataLoader.Instance.GetAllConfigDataFeiHuaLingInfo();
		if (allConfigDataFeiHuaLingInfo == null)
		{
			return;
		}
		DateTime dateTime = m_env._0024ple();
		DateTime dateTime2 = UnnaturalTimeCalculator._0024ANb(m_readOnlyBase.OperationStartTime);
		foreach (KeyValuePair<int, ConfigDataFeiHuaLingInfo> item in allConfigDataFeiHuaLingInfo)
		{
			ConfigDataFeiHuaLingInfo value = item.Value;
			if (value.RelatedActivityId == activityId)
			{
				DateTime dateTime3 = dateTime2.AddDays(value.OpenDay);
				if (!(dateTime < dateTime3))
				{
					m_env._0024Rle(value.MissionId, out var _, out var _);
				}
			}
		}
	}
}
