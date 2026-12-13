using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class ActivityCampDataContainerBase : IActivityCampDataContainerBase
{
	private ActivityCampDataSectionBase _0024hOb;

	public virtual void _0024Vzd(ActivityCampDataSectionBase _1)
	{
		_0024hOb = _1;
	}

	public int _0024HLe(int _1)
	{
		if (_0024hOb.m_campInfos.ContainsKey(_1))
		{
			return _0024hOb.m_campInfos.get_Item(_1).Level;
		}
		return 0;
	}

	public void _0024iLe(int _1, int _1)
	{
		_0024cOc(_1);
		_0024hOb.m_campInfos.get_Item(_1).Level = _1;
		_0024hOb._0024scd();
	}

	public int _0024ILe(int _1)
	{
		if (_0024hOb.m_campInfos.ContainsKey(_1))
		{
			return _0024hOb.m_campInfos.get_Item(_1).LastLevelRank;
		}
		return 0;
	}

	public void _0024jLe(int _1, int _1)
	{
		_0024cOc(_1);
		_0024hOb.m_campInfos.get_Item(_1).LastLevelRank = _1;
		_0024hOb._0024scd();
	}

	public int _0024JLe(int _1)
	{
		if (_0024hOb.m_campInfos.ContainsKey(_1))
		{
			return _0024hOb.m_campInfos.get_Item(_1).Exp;
		}
		return 0;
	}

	public void _0024kLe(int _1, int _1)
	{
		_0024cOc(_1);
		_0024hOb.m_campInfos.get_Item(_1).Exp = _1;
		_0024hOb._0024scd();
	}

	public void _0024KLe(int _1, int _1, sbyte _1)
	{
		ActivityOperationInCampInfo activityOperationInCampInfo = new ActivityOperationInCampInfo(_1);
		activityOperationInCampInfo.CharInCampId = _1;
		activityOperationInCampInfo.SelectIndex = _1;
		_0024hOb.m_operationInCampInfos.set_Item(_1, activityOperationInCampInfo);
		if (!_0024hOb.m_charInCamp2ShowTypes.ContainsKey(_1))
		{
			_0024hOb.m_charInCamp2ShowTypes.set_Item(_1, new List<ActivityDialogueShowTypeEnum>());
		}
		ConfigDataActivityOperationInCamp configDataActivityOperationInCamp = ConfigDataLoader.Instance.GetConfigDataActivityOperationInCamp(_1);
		_0024hOb.m_charInCamp2ShowTypes.get_Item(_1).Add(configDataActivityOperationInCamp.ShowType);
		_0024hOb._0024scd();
	}

	public bool _0024lLe(int _1, ActivityDialogueShowTypeEnum _1)
	{
		if (!_0024hOb.m_charInCamp2ShowTypes.TryGetValue(_1, out var value))
		{
			return false;
		}
		return value.Contains(_1);
	}

	public void _0024LLe(int _1)
	{
		if (!_0024hOb.m_timelineId2PlayTimes.ContainsKey(_1))
		{
			_0024hOb.m_timelineId2PlayTimes.set_Item(_1, 0);
		}
		Dictionary<int, int> timelineId2PlayTimes = _0024hOb.m_timelineId2PlayTimes;
		int value = timelineId2PlayTimes.get_Item(_1) + 1;
		timelineId2PlayTimes.set_Item(_1, value);
		_0024hOb._0024scd();
	}

	public int _0024mLe(int _1)
	{
		if (_0024hOb.m_timelineId2PlayTimes.ContainsKey(_1))
		{
			return _0024hOb.m_timelineId2PlayTimes.get_Item(_1);
		}
		return 0;
	}

	public bool _0024MLe(int _1)
	{
		return _0024hOb.m_operationInCampInfos.ContainsKey(_1);
	}

	public bool _0024nLe(int _1)
	{
		return _0024hOb.m_rewardReceivedCollection.Contains(_1);
	}

	public void _0024NLe(int _1)
	{
		if (!_0024hOb.m_rewardReceivedCollection.Contains(_1))
		{
			_0024hOb.m_rewardReceivedCollection.Add(_1);
			_0024hOb._0024scd();
		}
	}

	protected void _0024cOc(int _1)
	{
		if (!_0024hOb.m_campInfos.ContainsKey(_1))
		{
			_0024hOb.m_campInfos.set_Item(_1, new ActivityCampUnitInfo(_1));
		}
	}
}
