using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class LBFeiHuaLingOperationalActivity : LBOperationalActivityBase
{
	public LBFeiHuaLingOperationalActivity(OperationalActivityInfoBase _1, ILBOperationalActivityEnv _1)
		: base(_1, _1)
	{
	}

	public override bool _0024mCe(int _1, out int _1)
	{
		int activityId = m_readOnlyBase.ActivityId;
		Dictionary<int, ConfigDataFeiHuaLingInfo> allConfigDataFeiHuaLingInfo = ConfigDataLoader.Instance.GetAllConfigDataFeiHuaLingInfo();
		if (allConfigDataFeiHuaLingInfo == null)
		{
			_1 = 6907;
			return false;
		}
		KeyValuePair<int, ConfigDataFeiHuaLingInfo> keyValuePair = allConfigDataFeiHuaLingInfo.FirstOrDefault((KeyValuePair<int, ConfigDataFeiHuaLingInfo> keyValuePair2) => keyValuePair2.Value.RelatedActivityId == activityId && keyValuePair2.Value.MissionId == _1);
		if (keyValuePair.Value == null)
		{
			_1 = 6907;
			return false;
		}
		DateTime dateTime = UnnaturalTimeCalculator._0024rMb(m_readOnlyBase.OperationStartTime).AddDays(keyValuePair.Value.OpenDay);
		if (m_env._0024oDe() >= dateTime)
		{
			_1 = 0;
			return true;
		}
		_1 = 6907;
		return false;
	}

	public override void _0024MCe()
	{
		base._0024MCe();
		int activityId = m_readOnlyBase.ActivityId;
		Dictionary<int, ConfigDataFeiHuaLingInfo> allConfigDataFeiHuaLingInfo = ConfigDataLoader.Instance.GetAllConfigDataFeiHuaLingInfo();
		if (allConfigDataFeiHuaLingInfo == null)
		{
			return;
		}
		DateTime dateTime = m_env._0024oDe();
		DateTime dateTime2 = UnnaturalTimeCalculator._0024rMb(m_readOnlyBase.OperationStartTime);
		foreach (KeyValuePair<int, ConfigDataFeiHuaLingInfo> item in allConfigDataFeiHuaLingInfo)
		{
			ConfigDataFeiHuaLingInfo value = item.Value;
			if (value.RelatedActivityId == activityId)
			{
				DateTime dateTime3 = dateTime2.AddDays(value.OpenDay);
				if (!(dateTime < dateTime3))
				{
					m_env._0024QDe(value.MissionId, out var _, out var _);
				}
			}
		}
	}
}
