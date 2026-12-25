using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class ActivityCampDataContainerBase : IActivityCampDataContainerBase
{
	private ActivityCampDataSectionBase _0024asb;

	public virtual void _0024vfD(ActivityCampDataSectionBase p1)
	{
		_0024asb = p1;
	}

	public int _0024Qte(int p1)
	{
		if (_0024asb.m_campInfos.ContainsKey(p1))
		{
			return _0024asb.m_campInfos.get_Item(p1).Level;
		}
		return 0;
	}

	public void _0024rte(int p1, int p2)
	{
		_0024otc(p1);
		_0024asb.m_campInfos.get_Item(p1).Level = p2;
		_0024asb._0024wHd();
	}

	public int _0024Rte(int p1)
	{
		if (_0024asb.m_campInfos.ContainsKey(p1))
		{
			return _0024asb.m_campInfos.get_Item(p1).LastLevelRank;
		}
		return 0;
	}

	public void _0024ste(int p1, int p2)
	{
		_0024otc(p1);
		_0024asb.m_campInfos.get_Item(p1).LastLevelRank = p2;
		_0024asb._0024wHd();
	}

	public int _0024Ste(int p1)
	{
		if (_0024asb.m_campInfos.ContainsKey(p1))
		{
			return _0024asb.m_campInfos.get_Item(p1).Exp;
		}
		return 0;
	}

	public void _0024tte(int p1, int p2)
	{
		_0024otc(p1);
		_0024asb.m_campInfos.get_Item(p1).Exp = p2;
		_0024asb._0024wHd();
	}

	public void _0024Tte(int p1, int p2, sbyte p3)
	{
		ActivityOperationInCampInfo activityOperationInCampInfo = new ActivityOperationInCampInfo(p2);
		activityOperationInCampInfo.CharInCampId = p1;
		activityOperationInCampInfo.SelectIndex = p3;
		_0024asb.m_operationInCampInfos.set_Item(p2, activityOperationInCampInfo);
		if (!_0024asb.m_charInCamp2ShowTypes.ContainsKey(p1))
		{
			_0024asb.m_charInCamp2ShowTypes.set_Item(p1, new List<ActivityDialogueShowTypeEnum>());
		}
		ConfigDataActivityOperationInCamp configDataActivityOperationInCamp = ConfigDataLoader.Instance.GetConfigDataActivityOperationInCamp(p2);
		_0024asb.m_charInCamp2ShowTypes.get_Item(p1).Add(configDataActivityOperationInCamp.ShowType);
		_0024asb._0024wHd();
	}

	public bool _0024ute(int p1, ActivityDialogueShowTypeEnum p2)
	{
		if (!_0024asb.m_charInCamp2ShowTypes.TryGetValue(p1, out var value))
		{
			return false;
		}
		return value.Contains(p2);
	}

	public void _0024Ute(int p1)
	{
		if (!_0024asb.m_timelineId2PlayTimes.ContainsKey(p1))
		{
			_0024asb.m_timelineId2PlayTimes.set_Item(p1, 0);
		}
		Dictionary<int, int> timelineId2PlayTimes = _0024asb.m_timelineId2PlayTimes;
		int value = timelineId2PlayTimes.get_Item(p1) + 1;
		timelineId2PlayTimes.set_Item(p1, value);
		_0024asb._0024wHd();
	}

	public int _0024vte(int p1)
	{
		if (_0024asb.m_timelineId2PlayTimes.ContainsKey(p1))
		{
			return _0024asb.m_timelineId2PlayTimes.get_Item(p1);
		}
		return 0;
	}

	public bool _0024Vte(int p1)
	{
		return _0024asb.m_operationInCampInfos.ContainsKey(p1);
	}

	public bool _0024wte(int p1)
	{
		return _0024asb.m_rewardReceivedCollection.Contains(p1);
	}

	public void _0024Wte(int p1)
	{
		if (!_0024asb.m_rewardReceivedCollection.Contains(p1))
		{
			_0024asb.m_rewardReceivedCollection.Add(p1);
			_0024asb._0024wHd();
		}
	}

	protected void _0024otc(int p1)
	{
		if (!_0024asb.m_campInfos.ContainsKey(p1))
		{
			_0024asb.m_campInfos.set_Item(p1, new ActivityCampUnitInfo(p1));
		}
	}
}
