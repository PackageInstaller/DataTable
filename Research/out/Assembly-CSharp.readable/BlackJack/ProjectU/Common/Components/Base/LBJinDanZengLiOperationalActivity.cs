using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class LBJinDanZengLiOperationalActivity : LBOperationalActivityBase, ILBJinDanZengLiOperationalActivityBase, ILBOperationalActivityBase
{
	public LBJinDanZengLiOperationalActivity(OperationalActivityInfoBase p1, ILBOperationalActivityEnv p2)
		: base(p1, p2)
	{
	}

	public override bool _0024nke(int p1, out int p2)
	{
		p2 = 0;
		int activityId = m_readOnlyBase.ActivityId;
		Dictionary<int, ConfigDataJinDanZengLiInfo> allConfigDataJinDanZengLiInfo = ConfigDataLoader.Instance.GetAllConfigDataJinDanZengLiInfo();
		if (allConfigDataJinDanZengLiInfo == null)
		{
			p2 = 6907;
			return false;
		}
		if (allConfigDataJinDanZengLiInfo.FirstOrDefault((KeyValuePair<int, ConfigDataJinDanZengLiInfo> keyValuePair) => keyValuePair.Value.RelatedActivityId == activityId && keyValuePair.Value.MissionId == p1).Value == null)
		{
			p2 = 6907;
			return false;
		}
		return true;
	}

	public bool _0024Rke()
	{
		foreach (KeyValuePair<int, ConfigDataJinDanZengLiInfo> item in ConfigDataLoader.Instance.GetAllConfigDataJinDanZengLiInfo())
		{
			ConfigDataJinDanZengLiInfo value = item.Value;
			if (value.RelatedActivityId == m_readOnlyBase.ActivityId && !m_env._0024Ple(value.MissionId))
			{
				return false;
			}
		}
		return true;
	}
}
