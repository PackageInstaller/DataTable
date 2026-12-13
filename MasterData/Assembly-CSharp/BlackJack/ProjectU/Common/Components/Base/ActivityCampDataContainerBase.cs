using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class ActivityCampDataContainerBase : IActivityCampDataContainerBase
{
	private ActivityCampDataSectionBase _0024DRb;

	public virtual void _0024teD(ActivityCampDataSectionBase _1)
	{
		_0024DRb = _1;
	}

	public int _0024Bse(int _1)
	{
		if (_0024DRb.m_campInfos.ContainsKey(_1))
		{
			return _0024DRb.m_campInfos.get_Item(_1).Level;
		}
		return 0;
	}

	public void _0024cse(int _1, int _1)
	{
		_0024usc(_1);
		_0024DRb.m_campInfos.get_Item(_1).Level = _1;
		_0024DRb._0024uGd();
	}

	public int _0024Cse(int _1)
	{
		if (_0024DRb.m_campInfos.ContainsKey(_1))
		{
			return _0024DRb.m_campInfos.get_Item(_1).LastLevelRank;
		}
		return 0;
	}

	public void _0024dse(int _1, int _1)
	{
		_0024usc(_1);
		_0024DRb.m_campInfos.get_Item(_1).LastLevelRank = _1;
		_0024DRb._0024uGd();
	}

	public int _0024Dse(int _1)
	{
		if (_0024DRb.m_campInfos.ContainsKey(_1))
		{
			return _0024DRb.m_campInfos.get_Item(_1).Exp;
		}
		return 0;
	}

	public void _0024ese(int _1, int _1)
	{
		_0024usc(_1);
		_0024DRb.m_campInfos.get_Item(_1).Exp = _1;
		_0024DRb._0024uGd();
	}

	public void _0024Ese(int _1, int _1, sbyte _1)
	{
		ActivityOperationInCampInfo activityOperationInCampInfo = new ActivityOperationInCampInfo(_1);
		activityOperationInCampInfo.CharInCampId = _1;
		activityOperationInCampInfo.SelectIndex = _1;
		_0024DRb.m_operationInCampInfos.set_Item(_1, activityOperationInCampInfo);
		if (!_0024DRb.m_charInCamp2ShowTypes.ContainsKey(_1))
		{
			_0024DRb.m_charInCamp2ShowTypes.set_Item(_1, new List<ActivityDialogueShowTypeEnum>());
		}
		ConfigDataActivityOperationInCamp configDataActivityOperationInCamp = ConfigDataLoader.Instance.GetConfigDataActivityOperationInCamp(_1);
		_0024DRb.m_charInCamp2ShowTypes.get_Item(_1).Add(configDataActivityOperationInCamp.ShowType);
		_0024DRb._0024uGd();
	}

	public bool _0024fse(int _1, ActivityDialogueShowTypeEnum _1)
	{
		if (!_0024DRb.m_charInCamp2ShowTypes.TryGetValue(_1, out var value))
		{
			return false;
		}
		return value.Contains(_1);
	}

	public void _0024Fse(int _1)
	{
		if (!_0024DRb.m_timelineId2PlayTimes.ContainsKey(_1))
		{
			_0024DRb.m_timelineId2PlayTimes.set_Item(_1, 0);
		}
		Dictionary<int, int> timelineId2PlayTimes = _0024DRb.m_timelineId2PlayTimes;
		int value = timelineId2PlayTimes.get_Item(_1) + 1;
		timelineId2PlayTimes.set_Item(_1, value);
		_0024DRb._0024uGd();
	}

	public int _0024gse(int _1)
	{
		if (_0024DRb.m_timelineId2PlayTimes.ContainsKey(_1))
		{
			return _0024DRb.m_timelineId2PlayTimes.get_Item(_1);
		}
		return 0;
	}

	public bool _0024Gse(int _1)
	{
		return _0024DRb.m_operationInCampInfos.ContainsKey(_1);
	}

	public bool _0024hse(int _1)
	{
		return _0024DRb.m_rewardReceivedCollection.Contains(_1);
	}

	public void _0024Hse(int _1)
	{
		if (!_0024DRb.m_rewardReceivedCollection.Contains(_1))
		{
			_0024DRb.m_rewardReceivedCollection.Add(_1);
			_0024DRb._0024uGd();
		}
	}

	protected void _0024usc(int _1)
	{
		if (!_0024DRb.m_campInfos.ContainsKey(_1))
		{
			_0024DRb.m_campInfos.set_Item(_1, new ActivityCampUnitInfo(_1));
		}
	}
}
