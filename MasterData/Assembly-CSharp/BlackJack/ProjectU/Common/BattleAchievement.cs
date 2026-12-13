using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleAchievement
{
	public int m_achievementId;

	public ConfigDataBattleAchievementInfo m_confInfo;

	private List<int> _0024VU;

	private int _0024wU;

	public bool m_isMatch;

	public bool m_isFail;

	public int _0024YVA()
	{
		if (_0024VU == null)
		{
			return 0;
		}
		return _0024VU.Count;
	}

	public void _0024zVA(int _1)
	{
		_0024CwA(_0024wU);
		_0024VU.set_Item(_0024wU, _1);
		_0024wU++;
	}

	public bool _0024ZVA(int _1)
	{
		if (_0024VU == null)
		{
			return false;
		}
		return _0024VU.Contains(_1);
	}

	public void _0024awA()
	{
		if (_0024VU != null)
		{
			for (int i = 0; i < _0024VU.Count; i++)
			{
				_0024VU.set_Item(i, 0);
			}
		}
		_0024wU = 0;
	}

	public int _0024AwA(int _1)
	{
		_0024CwA(_1);
		return _0024VU.get_Item(_1);
	}

	public void _0024bwA(int _1, int _1)
	{
		_0024CwA(_1);
		_0024VU.set_Item(_1, _1);
	}

	public void _0024BwA(int _1, int _1 = 1)
	{
		_0024CwA(_1);
		_0024VU.get_Item(_1) += _1;
	}

	public void _0024cwA(int _1, int _1 = 1)
	{
		_0024CwA(_1);
		_0024VU.get_Item(_1) -= _1;
	}

	private void _0024CwA(int _1)
	{
		if (_0024VU == null)
		{
			int num = 16;
			_0024VU = new List<int>(num);
			for (int i = 0; i < num; i++)
			{
				_0024VU.Add(0);
			}
		}
		if (_1 >= _0024VU.Count)
		{
			int count = _0024VU.Count;
			for (int j = 0; j < count; j++)
			{
				_0024VU.Add(0);
			}
		}
	}

	public bool _0024dwA()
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
