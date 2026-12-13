using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleAchievement
{
	public int m_achievementId;

	public ConfigDataBattleAchievementInfo m_confInfo;

	private List<int> _0024zU;

	private int _0024ZU;

	public bool m_isMatch;

	public bool m_isFail;

	public int _0024awA()
	{
		if (_0024zU == null)
		{
			return 0;
		}
		return _0024zU.Count;
	}

	public void _0024AwA(int _1)
	{
		_0024ewA(_0024ZU);
		_0024zU.set_Item(_0024ZU, _1);
		_0024ZU++;
	}

	public bool _0024bwA(int _1)
	{
		if (_0024zU == null)
		{
			return false;
		}
		return _0024zU.Contains(_1);
	}

	public void _0024BwA()
	{
		if (_0024zU != null)
		{
			for (int i = 0; i < _0024zU.Count; i++)
			{
				_0024zU.set_Item(i, 0);
			}
		}
		_0024ZU = 0;
	}

	public int _0024cwA(int _1)
	{
		_0024ewA(_1);
		return _0024zU.get_Item(_1);
	}

	public void _0024CwA(int _1, int _1)
	{
		_0024ewA(_1);
		_0024zU.set_Item(_1, _1);
	}

	public void _0024dwA(int _1, int _1 = 1)
	{
		_0024ewA(_1);
		_0024zU.get_Item(_1) += _1;
	}

	public void _0024DwA(int _1, int _1 = 1)
	{
		_0024ewA(_1);
		_0024zU.get_Item(_1) -= _1;
	}

	private void _0024ewA(int _1)
	{
		if (_0024zU == null)
		{
			int num = 16;
			_0024zU = new List<int>(num);
			for (int i = 0; i < num; i++)
			{
				_0024zU.Add(0);
			}
		}
		if (_1 >= _0024zU.Count)
		{
			int count = _0024zU.Count;
			for (int j = 0; j < count; j++)
			{
				_0024zU.Add(0);
			}
		}
	}

	public bool _0024EwA()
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
