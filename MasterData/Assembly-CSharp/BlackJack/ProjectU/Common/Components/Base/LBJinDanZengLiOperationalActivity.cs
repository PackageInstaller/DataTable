using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class LBJinDanZengLiOperationalActivity : LBOperationalActivityBase, ILBJinDanZengLiOperationalActivityBase, ILBOperationalActivityBase
{
	public LBJinDanZengLiOperationalActivity(OperationalActivityInfoBase _1, ILBOperationalActivityEnv _1)
		: base(_1, _1)
	{
	}

	public override bool _0024mCe(int _1, out int _1)
	{
		_1 = 0;
		int activityId = m_readOnlyBase.ActivityId;
		Dictionary<int, ConfigDataJinDanZengLiInfo> allConfigDataJinDanZengLiInfo = ConfigDataLoader.Instance.GetAllConfigDataJinDanZengLiInfo();
		if (allConfigDataJinDanZengLiInfo == null)
		{
			_1 = 6907;
			return false;
		}
		if (allConfigDataJinDanZengLiInfo.FirstOrDefault((KeyValuePair<int, ConfigDataJinDanZengLiInfo> keyValuePair) => keyValuePair.Value.RelatedActivityId == activityId && keyValuePair.Value.MissionId == _1).Value == null)
		{
			_1 = 6907;
			return false;
		}
		return true;
	}

	public bool _0024QCe()
	{
		foreach (KeyValuePair<int, ConfigDataJinDanZengLiInfo> item in ConfigDataLoader.Instance.GetAllConfigDataJinDanZengLiInfo())
		{
			ConfigDataJinDanZengLiInfo value = item.Value;
			if (value.RelatedActivityId == m_readOnlyBase.ActivityId && !m_env._0024ODe(value.MissionId))
			{
				return false;
			}
		}
		return true;
	}
}
