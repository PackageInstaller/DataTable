using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleAchievement
{
	public int m_achievementId;

	public ConfigDataBattleAchievementInfo m_confInfo;

	private List<int> _0024Kv;

	private int _0024lv;

	public bool m_isMatch;

	public bool m_isFail;

	public int _0024uwA()
	{
		if (_0024Kv == null)
		{
			return 0;
		}
		return _0024Kv.Count;
	}

	public void _0024UwA(int p1)
	{
		_0024ywA(_0024lv);
		_0024Kv.set_Item(_0024lv, p1);
		_0024lv++;
	}

	public bool _0024vwA(int p1)
	{
		if (_0024Kv == null)
		{
			return false;
		}
		return _0024Kv.Contains(p1);
	}

	public void _0024VwA()
	{
		if (_0024Kv != null)
		{
			for (int i = 0; i < _0024Kv.Count; i++)
			{
				_0024Kv.set_Item(i, 0);
			}
		}
		_0024lv = 0;
	}

	public int _0024wwA(int p1)
	{
		_0024ywA(p1);
		return _0024Kv.get_Item(p1);
	}

	public void _0024WwA(int p1, int p2)
	{
		_0024ywA(p1);
		_0024Kv.set_Item(p1, p2);
	}

	public void _0024xwA(int p1, int p2 = 1)
	{
		_0024ywA(p1);
		_0024Kv.get_Item(p1) += p2;
	}

	public void _0024XwA(int p1, int p2 = 1)
	{
		_0024ywA(p1);
		_0024Kv.get_Item(p1) -= p2;
	}

	private void _0024ywA(int p1)
	{
		if (_0024Kv == null)
		{
			int num = 16;
			_0024Kv = new List<int>(num);
			for (int i = 0; i < num; i++)
			{
				_0024Kv.Add(0);
			}
		}
		if (p1 >= _0024Kv.Count)
		{
			int count = _0024Kv.Count;
			for (int j = 0; j < count; j++)
			{
				_0024Kv.Add(0);
			}
		}
	}

	public bool _0024YwA()
	{
		if (m_isMatch)
		{
			return true;
		}
		if (m_isFail)
		{
			return false;
		}
		if (m_confInfo == null)
		{
			return false;
		}
		ConfigDataBattleAchievementCondition achievementCondition = m_confInfo.AchievementCondition;
		if (achievementCondition.ConditionType == BattleAchievementConditionType.BattleAchievementConditionType_ActorAttachBuf)
		{
			if (achievementCondition.ConditionParam4.Count > 0 && achievementCondition.ConditionParam4.get_Item(0) == 0)
			{
				return true;
			}
		}
		else
		{
			if (achievementCondition.ConditionType == BattleAchievementConditionType.BattleAchievementConditionType_MultiTriggerTotalTriggerTimesLessBeforeTurn || achievementCondition.ConditionType == BattleAchievementConditionType.BattleAchievementConditionType_CharFlagCountLessEqual || achievementCondition.ConditionType == BattleAchievementConditionType.BattleAchievementConditionType_ActorFlagCountLessEqual)
			{
				return true;
			}
			if (achievementCondition.ConditionType == BattleAchievementConditionType.BattleAchievementConditionType_CampActorAttachBuf && achievementCondition.ConditionParam4.Count > 0 && achievementCondition.ConditionParam4.get_Item(0) == 0)
			{
				return true;
			}
		}
		return false;
	}
}
