using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class DiceDataContainerBase : IDiceDataContainerBase
{
	protected DiceDataSectionBase m_dsBase;

	public void _0024rxe(DiceDataSectionBase _1)
	{
		m_dsBase = _1;
	}

	public int _0024Rxe()
	{
		return m_dsBase.m_diceInfo.FreeCount;
	}

	public int _0024sxe()
	{
		return m_dsBase.m_diceInfo.LuckyValue;
	}

	public void _0024Sxe(int _1)
	{
		m_dsBase.m_diceInfo.LuckyValue = _1;
		m_dsBase._0024uGd();
	}

	public int _0024txe()
	{
		return m_dsBase.m_diceInfo.CurrentSlot;
	}

	public void _0024Txe(int _1)
	{
		m_dsBase.m_diceInfo.CurrentSlot = _1;
		m_dsBase._0024uGd();
	}

	public int _0024uxe()
	{
		return m_dsBase.m_diceInfo.DiceRound;
	}

	public void _0024Uxe(int _1)
	{
		m_dsBase.m_diceInfo.DiceRound += _1;
		m_dsBase._0024uGd();
	}

	public void _0024vxe(int _1)
	{
		m_dsBase.m_diceInfo.FreeCount = _1;
		m_dsBase._0024uGd();
	}

	public int _0024Vxe()
	{
		return m_dsBase.m_diceInfo.DailyRollCount;
	}

	public void _0024wxe(int _1)
	{
		m_dsBase.m_diceInfo.DailyRollCount = _1;
		m_dsBase._0024uGd();
	}

	public virtual bool _0024Wxe(int _1, out int _1)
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

	public void _0024xxe(int _1)
	{
		if (m_dsBase.m_diceInfo.ClaimedRoundList.IndexOf(_1) < 0)
		{
			m_dsBase.m_diceInfo.ClaimedRoundList.Add(_1);
			m_dsBase._0024uGd();
		}
	}

	public List<int> _0024Xxe()
	{
		return m_dsBase.m_diceInfo.ClaimedRoundList;
	}

	public void _0024yxe(List<BagItem> _1, long _1, int _1)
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
		m_dsBase._0024uGd();
	}

	public List<DiceHistoryInfo> _0024Yxe()
	{
		return m_dsBase.m_diceInfo.DiceHistoryList;
	}

	public int _0024zxe()
	{
		return m_dsBase.m_diceInfo.ActivityId;
	}

	public void _0024Zxe(int _1)
	{
		m_dsBase.m_diceInfo._0024UGb(_1);
		m_dsBase._0024uGd();
	}
}
