using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;

namespace ProjectU.LogicComp.DC.Base;

public class SelectCardDataContainerBase : ISelectCardDataContainerBase
{
	protected SelectCardDataSectionBase m_dsBase;

	public void Init(SelectCardDataSectionBase _1)
	{
		m_dsBase = _1;
	}

	public void GMReset(int _1)
	{
		if (m_dsBase.m_cardPoolInfos.ContainsKey(_1))
		{
			m_dsBase.m_cardPoolInfos.set_Item(_1, (CardPoolInfo)null);
		}
		else
		{
			m_dsBase.m_cardPoolInfos.Clear();
		}
		m_dsBase.m_dailySelectedPoolIds.Clear();
		m_dsBase.m_continuousSelectTimesWithoutRare = 0;
		m_dsBase.m_m_continuousSelectTimesWithoutRareOfGroup.Clear();
		m_dsBase.m_guaranteeId2Times.Clear();
		m_dsBase._0024scd();
	}

	public void SetCustomCardIds(int _1, IEnumerable<int> _1)
	{
		CardPoolInfo cardPoolInfo = GetCardPoolInfo(_1);
		if (cardPoolInfo != null)
		{
			cardPoolInfo._0024OKb(_1);
			m_dsBase._0024scd();
		}
	}

	public void CustomReset(int _1)
	{
		CardPoolInfo cardPoolInfo = GetCardPoolInfo(_1);
		if (cardPoolInfo != null)
		{
			cardPoolInfo._0024pKb();
			m_dsBase._0024scd();
		}
	}

	public void IncreaseCardPoolSelectedTimes(int _1, bool _1)
	{
		if (!m_dsBase.m_cardPoolInfos.ContainsKey(_1))
		{
			m_dsBase.m_cardPoolInfos.set_Item(_1, new CardPoolInfo(_1));
		}
		if (_1)
		{
			m_dsBase.m_cardPoolInfos.get_Item(_1).SingleSelectedTimes++;
			m_dsBase.m_cardPoolInfos.get_Item(_1).NoExchangeSelectTimesInCurOpen++;
		}
		else
		{
			m_dsBase.m_cardPoolInfos.get_Item(_1).TenSelectedTimes++;
			m_dsBase.m_cardPoolInfos.get_Item(_1).NoExchangeSelectTimesInCurOpen += 10;
		}
		m_dsBase._0024scd();
	}

	public bool IsFirstSelect(int _1, bool _1)
	{
		if (m_dsBase.m_cardPoolInfos.ContainsKey(_1))
		{
			CardPoolInfo cardPoolInfo = m_dsBase.m_cardPoolInfos.get_Item(_1);
			if (!_1)
			{
				return cardPoolInfo.TenSelectedTimes <= 0;
			}
			return cardPoolInfo.SingleSelectedTimes <= 0;
		}
		return true;
	}

	public void SetSummonRareCharacter(int _1)
	{
		if (!m_dsBase.m_cardPoolInfos.ContainsKey(_1) || !m_dsBase.m_cardPoolInfos.get_Item(_1).IsSummonRareCharacter)
		{
			if (!m_dsBase.m_cardPoolInfos.ContainsKey(_1))
			{
				m_dsBase.m_cardPoolInfos.set_Item(_1, new CardPoolInfo(_1));
			}
			m_dsBase.m_cardPoolInfos.get_Item(_1).IsSummonRareCharacter = true;
			m_dsBase._0024scd();
		}
	}

	public int GetSelectedTimes(int _1, bool _1)
	{
		if (m_dsBase.m_cardPoolInfos.ContainsKey(_1))
		{
			CardPoolInfo cardPoolInfo = m_dsBase.m_cardPoolInfos.get_Item(_1);
			if (!_1)
			{
				return cardPoolInfo.TenSelectedTimes;
			}
			return cardPoolInfo.SingleSelectedTimes;
		}
		return 0;
	}

	public Dictionary<int, CardPoolInfo> GetCardPools()
	{
		return m_dsBase.m_cardPoolInfos;
	}

	public CardPoolInfo GetCardPoolInfo(int _1)
	{
		if (m_dsBase.m_cardPoolInfos.ContainsKey(_1))
		{
			return m_dsBase.m_cardPoolInfos.get_Item(_1);
		}
		return null;
	}

	public void AddCardPoolInfo(CardPoolInfo _1)
	{
		if (_1 != null)
		{
			m_dsBase.m_cardPoolInfos.set_Item(_1.Id, _1);
			m_dsBase._0024scd();
		}
	}

	public int GetContinuousSelectTimesWithoutRare(int _1)
	{
		if (_1 == 0)
		{
			return m_dsBase.m_continuousSelectTimesWithoutRare;
		}
		int value = 0;
		if (!m_dsBase.m_m_continuousSelectTimesWithoutRareOfGroup.TryGetValue(_1, out value))
		{
			return 0;
		}
		return value;
	}

	public void SetContinuousSelectTimesWithoutRare(int _1, int _1)
	{
		if (_1 == 0)
		{
			m_dsBase.m_continuousSelectTimesWithoutRare = _1;
		}
		else
		{
			m_dsBase.m_m_continuousSelectTimesWithoutRareOfGroup.set_Item(_1, _1);
		}
		m_dsBase._0024scd();
	}

	public CardGuaranteeTimesInfo GetCardGuaranteeTimesInfo(int _1)
	{
		if (!m_dsBase.m_guaranteeId2Times.ContainsKey(_1))
		{
			return null;
		}
		return m_dsBase.m_guaranteeId2Times.get_Item(_1);
	}

	public void SetGuaranteeTimesInfo(CardGuaranteeTimesInfo _1)
	{
		m_dsBase.m_guaranteeId2Times.set_Item(_1.GuaranteedId, _1);
		m_dsBase._0024scd();
	}

	public void SetGuaranteeCurTimes(int _1, int _1)
	{
		if (m_dsBase.m_guaranteeId2Times.ContainsKey(_1))
		{
			m_dsBase.m_guaranteeId2Times.get_Item(_1).CurSelectedTimes = _1;
			m_dsBase._0024scd();
		}
		else
		{
			DebugUtility._0024Pdb("dont contain guarantee info id：" + _1);
		}
	}

	public void SetGuaranteeLoopTimes(int _1, int _1)
	{
		if (m_dsBase.m_guaranteeId2Times.ContainsKey(_1))
		{
			m_dsBase.m_guaranteeId2Times.get_Item(_1).LoopTimes = _1;
			m_dsBase._0024scd();
		}
		else
		{
			DebugUtility._0024Pdb("dont contain guarantee info id：" + _1);
		}
	}

	public void SetGuaranteeTimes(int _1, int _1)
	{
		if (m_dsBase.m_guaranteeId2Times.ContainsKey(_1))
		{
			m_dsBase.m_guaranteeId2Times.get_Item(_1).GuaranteedTimes = _1;
			m_dsBase._0024scd();
		}
		else
		{
			DebugUtility._0024Pdb("dont contain guarantee info id：" + _1);
		}
	}

	public HashSet<int> GetDailySelectedPoolIds()
	{
		return m_dsBase.m_dailySelectedPoolIds;
	}

	public void AddDailySelectedPoolId(int _1)
	{
		m_dsBase.m_dailySelectedPoolIds.Add(_1);
		m_dsBase._0024scd();
	}

	public void ClearDailySelectedPoolIds()
	{
		m_dsBase.m_dailySelectedPoolIds.Clear();
		m_dsBase._0024scd();
	}

	public void SetNoExchangeSelectTimesInCurOpen(int _1, int _1)
	{
		if (m_dsBase.m_cardPoolInfos.ContainsKey(_1))
		{
			if (m_dsBase.m_cardPoolInfos.get_Item(_1).NoExchangeSelectTimesInCurOpen != _1)
			{
				m_dsBase.m_cardPoolInfos.get_Item(_1).NoExchangeSelectTimesInCurOpen = _1;
				m_dsBase._0024scd();
			}
		}
		else
		{
			m_dsBase.m_cardPoolInfos.set_Item(_1, new CardPoolInfo(_1));
			m_dsBase.m_cardPoolInfos.get_Item(_1).NoExchangeSelectTimesInCurOpen = _1;
			m_dsBase._0024scd();
		}
	}

	public void SetExchangeRewardTimes(int _1, int _1)
	{
		if (m_dsBase.m_exchangeTimes.ContainsKey(_1))
		{
			if (m_dsBase.m_exchangeTimes.get_Item(_1) != _1)
			{
				m_dsBase.m_exchangeTimes.set_Item(_1, _1);
				m_dsBase._0024scd();
			}
		}
		else
		{
			m_dsBase.m_exchangeTimes.set_Item(_1, _1);
			m_dsBase._0024scd();
		}
	}

	public int GetExchangeRewardTimes(int _1)
	{
		if (m_dsBase.m_exchangeTimes.ContainsKey(_1))
		{
			return m_dsBase.m_exchangeTimes.get_Item(_1);
		}
		return 0;
	}

	public void SetExchangeItemTimes(int _1, int _1)
	{
		ConfigDataCardPoolExchangeInfo configDataCardPoolExchangeInfo = ConfigDataLoader.Instance.GetConfigDataCardPoolExchangeInfo(_1);
		if (configDataCardPoolExchangeInfo == null)
		{
			DebugUtility._0024Pdb("SetExchangeItemTimes exchangeId:{0} failed, times:{1}", _1, _1);
			return;
		}
		int cardPoolId = configDataCardPoolExchangeInfo.CardPoolId;
		if (!m_dsBase.m_cardPoolInfos.ContainsKey(cardPoolId))
		{
			m_dsBase.m_cardPoolInfos.set_Item(cardPoolId, new CardPoolInfo(cardPoolId));
		}
		m_dsBase.m_cardPoolInfos.get_Item(cardPoolId).ExchangeId2Times.set_Item(_1, _1);
		m_dsBase._0024scd();
	}

	public void SetNewExchangeItemTimes(int _1, int _1, int _1, int _1)
	{
		ConfigDataCardPoolExchangeNewInfo configDataCardPoolExchangeNewInfo = ConfigDataLoader.Instance.GetConfigDataCardPoolExchangeNewInfo(_1);
		if (configDataCardPoolExchangeNewInfo != null)
		{
			if (!m_dsBase.m_cardPoolInfos.TryGetValue(configDataCardPoolExchangeNewInfo.CardPoolId, out var value))
			{
				value = new CardPoolInfo(configDataCardPoolExchangeNewInfo.CardPoolId);
				m_dsBase.m_cardPoolInfos.set_Item(configDataCardPoolExchangeNewInfo.CardPoolId, value);
			}
			SelectCardExchangeInfo selectCardExchangeInfo = value.NewExchangeTimes.Find((SelectCardExchangeInfo selectCardExchangeInfo2) => selectCardExchangeInfo2.ExchangeId == _1 && selectCardExchangeInfo2.FromId == _1 && selectCardExchangeInfo2.ToId == _1);
			if (selectCardExchangeInfo == null)
			{
				selectCardExchangeInfo = new SelectCardExchangeInfo
				{
					ExchangeId = _1,
					FromId = _1,
					ToId = _1
				};
				value.NewExchangeTimes.Add(selectCardExchangeInfo);
			}
			selectCardExchangeInfo.Times = _1;
			m_dsBase._0024scd();
		}
	}

	public int GetExchangeItemTimes(int _1)
	{
		ConfigDataCardPoolExchangeInfo configDataCardPoolExchangeInfo = ConfigDataLoader.Instance.GetConfigDataCardPoolExchangeInfo(_1);
		if (configDataCardPoolExchangeInfo == null)
		{
			DebugUtility._0024Pdb("GetExchangeItemTimes exchangeId:{0} failed", _1);
			return 0;
		}
		int cardPoolId = configDataCardPoolExchangeInfo.CardPoolId;
		if (!m_dsBase.m_cardPoolInfos.ContainsKey(cardPoolId))
		{
			return 0;
		}
		if (!m_dsBase.m_cardPoolInfos.get_Item(cardPoolId).ExchangeId2Times.ContainsKey(_1))
		{
			return 0;
		}
		return m_dsBase.m_cardPoolInfos.get_Item(cardPoolId).ExchangeId2Times.get_Item(_1);
	}

	public int GetNewExchangeItemTimes(int _1, int _1, int _1)
	{
		ConfigDataCardPoolExchangeNewInfo configDataCardPoolExchangeNewInfo = ConfigDataLoader.Instance.GetConfigDataCardPoolExchangeNewInfo(_1);
		if (configDataCardPoolExchangeNewInfo == null)
		{
			return 0;
		}
		if (!m_dsBase.m_cardPoolInfos.TryGetValue(configDataCardPoolExchangeNewInfo.CardPoolId, out var value))
		{
			return 0;
		}
		return value.NewExchangeTimes.Find((SelectCardExchangeInfo selectCardExchangeInfo) => selectCardExchangeInfo.ExchangeId == _1 && selectCardExchangeInfo.FromId == _1 && selectCardExchangeInfo.ToId == _1)?.Times ?? 0;
	}

	public void SetLastSelectTime(int _1, DateTime _1)
	{
		if (m_dsBase.m_cardPoolInfos.ContainsKey(_1))
		{
			if (m_dsBase.m_cardPoolInfos.get_Item(_1).LastSelectTime != _1)
			{
				m_dsBase.m_cardPoolInfos.get_Item(_1).LastSelectTime = _1;
				m_dsBase._0024scd();
			}
		}
		else
		{
			m_dsBase.m_cardPoolInfos.set_Item(_1, new CardPoolInfo(_1));
			m_dsBase.m_cardPoolInfos.get_Item(_1).LastSelectTime = _1;
			m_dsBase._0024scd();
		}
	}

	public CondCardPoolUnlockInfo GetCondCardPoolUnlockInfo(int _1)
	{
		CondCardPoolUnlockInfo value = null;
		if (!m_dsBase.m_poolId2CondCardPoolUnlockInfo.TryGetValue(_1, out value))
		{
			return null;
		}
		return value;
	}

	public void SetCondCardPoolUnlockInfo(int _1, CondCardPoolUnlockInfo _1)
	{
		m_dsBase.m_poolId2CondCardPoolUnlockInfo.set_Item(_1, _1);
		m_dsBase._0024scd();
	}

	public Dictionary<int, int> GetBackFlowGiftId2UsedFreeTimes()
	{
		return m_dsBase.m_backFlowGiftId2UsedFreeTimes;
	}

	public void AddBackFlowGiftUsedFreeTimes(int _1)
	{
		if (m_dsBase.m_backFlowGiftId2UsedFreeTimes.ContainsKey(_1))
		{
			m_dsBase.m_backFlowGiftId2UsedFreeTimes.get_Item(_1)++;
		}
		else
		{
			m_dsBase.m_backFlowGiftId2UsedFreeTimes.Add(_1, 1);
		}
		m_dsBase._0024scd();
	}

	public void ResetBackFlowGiftUsedFreeTimes()
	{
		m_dsBase.m_backFlowGiftId2UsedFreeTimes.Clear();
		m_dsBase._0024scd();
	}

	public void ResetBackFlowCardPool(int _1)
	{
		CardPoolInfo cardPoolInfo = GetCardPoolInfo(_1);
		if (cardPoolInfo != null)
		{
			cardPoolInfo.NewExchangeTimes.Clear();
			cardPoolInfo.ExchangeId2Times.Clear();
			cardPoolInfo.CustomCardIds.Clear();
			cardPoolInfo.CustomResetTimes = 0;
			cardPoolInfo.LastSelectRareCardItemsInfoId = 0;
			m_dsBase._0024scd();
		}
	}

	public int GetSelectTimesByMonthCardDailyFree()
	{
		return m_dsBase.m_selectTimesByMonthCardDailyFree;
	}

	public void SetSelectTimesByMonthCardDailyFree(int _1)
	{
		m_dsBase.m_selectTimesByMonthCardDailyFree = _1;
		m_dsBase._0024scd();
	}
}
