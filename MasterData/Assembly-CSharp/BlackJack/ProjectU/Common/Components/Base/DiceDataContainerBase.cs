using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class DiceDataContainerBase : IDiceDataContainerBase
{
	protected DiceDataSectionBase m_dsBase;

	public void _0024xQe(DiceDataSectionBase _1)
	{
		m_dsBase = _1;
	}

	public int _0024XQe()
	{
		return m_dsBase.m_diceInfo.FreeCount;
	}

	public int _0024yQe()
	{
		return m_dsBase.m_diceInfo.LuckyValue;
	}

	public void _0024YQe(int _1)
	{
		m_dsBase.m_diceInfo.LuckyValue = _1;
		m_dsBase._0024scd();
	}

	public int _0024zQe()
	{
		return m_dsBase.m_diceInfo.CurrentSlot;
	}

	public void _0024ZQe(int _1)
	{
		m_dsBase.m_diceInfo.CurrentSlot = _1;
		m_dsBase._0024scd();
	}

	public int _0024are()
	{
		return m_dsBase.m_diceInfo.DiceRound;
	}

	public void _0024Are(int _1)
	{
		m_dsBase.m_diceInfo.DiceRound += _1;
		m_dsBase._0024scd();
	}

	public void _0024bre(int _1)
	{
		m_dsBase.m_diceInfo.FreeCount = _1;
		m_dsBase._0024scd();
	}

	public int _0024Bre()
	{
		return m_dsBase.m_diceInfo.DailyRollCount;
	}

	public void _0024cre(int _1)
	{
		m_dsBase.m_diceInfo.DailyRollCount = _1;
		m_dsBase._0024scd();
	}

	public virtual bool _0024Cre(int _1, out int _1)
	{
		if (m_dsBase.m_diceInfo.DiceRound < _1)
		{
			_1 = 9301;
			return false;
		}
		if (m_dsBase.m_diceInfo.ClaimedRoundList.IndexOf(_1) >= 0)
		{
			_1 = 9303;
			return false;
		}
		if (ConfigDataDiceInfoHelper.GetAroundRewardInfo(m_dsBase.m_diceInfo.ActivityId, _1) == null)
		{
			_1 = 9302;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024dre(int _1)
	{
		if (m_dsBase.m_diceInfo.ClaimedRoundList.IndexOf(_1) < 0)
		{
			m_dsBase.m_diceInfo.ClaimedRoundList.Add(_1);
			m_dsBase._0024scd();
		}
	}

	public List<int> _0024Dre()
	{
		return m_dsBase.m_diceInfo.ClaimedRoundList;
	}

	public void _0024ere(List<BagItem> _1, long _1, int _1)
	{
		foreach (BagItem item2 in _1)
		{
			DiceHistoryInfo item = new DiceHistoryInfo
			{
				RewardId = item2.m_itemId,
				RewardCount = item2.m_count,
				RewardTime = _1
			};
			m_dsBase.m_diceInfo.DiceHistoryList.Add(item);
		}
		int count = m_dsBase.m_diceInfo.DiceHistoryList.Count;
		if (count > _1)
		{
			int count2 = count - _1;
			m_dsBase.m_diceInfo.DiceHistoryList.RemoveRange(0, count2);
		}
		m_dsBase._0024scd();
	}

	public List<DiceHistoryInfo> _0024Ere()
	{
		return m_dsBase.m_diceInfo.DiceHistoryList;
	}

	public int _0024fre()
	{
		return m_dsBase.m_diceInfo.ActivityId;
	}

	public void _0024Fre(int _1)
	{
		m_dsBase.m_diceInfo._0024sGb(_1);
		m_dsBase._0024scd();
	}
}
