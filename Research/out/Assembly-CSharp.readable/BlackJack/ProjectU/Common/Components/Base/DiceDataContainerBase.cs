using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class DiceDataContainerBase : IDiceDataContainerBase
{
	protected DiceDataSectionBase m_dsBase;

	public void _0024gYe(DiceDataSectionBase p1)
	{
		m_dsBase = p1;
	}

	public int _0024GYe()
	{
		return m_dsBase.m_diceInfo.FreeCount;
	}

	public int _0024hYe()
	{
		return m_dsBase.m_diceInfo.LuckyValue;
	}

	public void _0024HYe(int p1)
	{
		m_dsBase.m_diceInfo.LuckyValue = p1;
		m_dsBase._0024wHd();
	}

	public int _0024iYe()
	{
		return m_dsBase.m_diceInfo.CurrentSlot;
	}

	public void _0024IYe(int p1)
	{
		m_dsBase.m_diceInfo.CurrentSlot = p1;
		m_dsBase._0024wHd();
	}

	public int _0024jYe()
	{
		return m_dsBase.m_diceInfo.DiceRound;
	}

	public void _0024JYe(int p1)
	{
		m_dsBase.m_diceInfo.DiceRound += p1;
		m_dsBase._0024wHd();
	}

	public void _0024kYe(int p1)
	{
		m_dsBase.m_diceInfo.FreeCount = p1;
		m_dsBase._0024wHd();
	}

	public int _0024KYe()
	{
		return m_dsBase.m_diceInfo.DailyRollCount;
	}

	public void _0024lYe(int p1)
	{
		m_dsBase.m_diceInfo.DailyRollCount = p1;
		m_dsBase._0024wHd();
	}

	public virtual bool _0024LYe(int p1, out int p2)
	{
		if (m_dsBase.m_diceInfo.DiceRound < p1)
		{
			p2 = 9301;
			return false;
		}
		if (m_dsBase.m_diceInfo.ClaimedRoundList.IndexOf(p1) >= 0)
		{
			p2 = 9303;
			return false;
		}
		if (ConfigDataDiceInfoHelper.GetAroundRewardInfo(m_dsBase.m_diceInfo.ActivityId, p1) == null)
		{
			p2 = 9302;
			return false;
		}
		p2 = 0;
		return true;
	}

	public void _0024mYe(int p1)
	{
		if (m_dsBase.m_diceInfo.ClaimedRoundList.IndexOf(p1) < 0)
		{
			m_dsBase.m_diceInfo.ClaimedRoundList.Add(p1);
			m_dsBase._0024wHd();
		}
	}

	public List<int> _0024MYe()
	{
		return m_dsBase.m_diceInfo.ClaimedRoundList;
	}

	public void _0024nYe(List<BagItem> p1, long p2, int p3)
	{
		foreach (BagItem item2 in p1)
		{
			DiceHistoryInfo item = new DiceHistoryInfo
			{
				RewardId = item2.m_itemId,
				RewardCount = item2.m_count,
				RewardTime = p2
			};
			m_dsBase.m_diceInfo.DiceHistoryList.Add(item);
		}
		int count = m_dsBase.m_diceInfo.DiceHistoryList.Count;
		if (count > p3)
		{
			int count2 = count - p3;
			m_dsBase.m_diceInfo.DiceHistoryList.RemoveRange(0, count2);
		}
		m_dsBase._0024wHd();
	}

	public List<DiceHistoryInfo> _0024NYe()
	{
		return m_dsBase.m_diceInfo.DiceHistoryList;
	}

	public int _0024oYe()
	{
		return m_dsBase.m_diceInfo.ActivityId;
	}

	public void _0024OYe(int p1)
	{
		m_dsBase.m_diceInfo._0024AHb(p1);
		m_dsBase._0024wHd();
	}
}
