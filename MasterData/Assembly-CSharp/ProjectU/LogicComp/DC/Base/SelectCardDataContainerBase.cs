using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;

namespace ProjectU.LogicComp.DC.Base;

public class SelectCardDataContainerBase : ISelectCardDataContainerBase
{
	protected SelectCardDataSectionBase m_dsBase;

	public void Init(SelectCardDataSectionBase p1)
	{
		m_dsBase = p1;
	}

	public void GMReset(int p1)
	{
		if (m_dsBase.m_cardPoolInfos.ContainsKey(p1))
		{
			m_dsBase.m_cardPoolInfos.set_Item(p1, (CardPoolInfo)null);
		}
		else
		{
			m_dsBase.m_cardPoolInfos.Clear();
		}
		m_dsBase.m_dailySelectedPoolIds.Clear();
		m_dsBase.m_continuousSelectTimesWithoutRare = 0;
		m_dsBase.m_m_continuousSelectTimesWithoutRareOfGroup.Clear();
		m_dsBase.m_guaranteeId2Times.Clear();
		m_dsBase._0024wHd();
	}

	public void SetCustomCardIds(int p1, IEnumerable<int> p2)
	{
		CardPoolInfo cardPoolInfo = GetCardPoolInfo(p1);
		if (cardPoolInfo != null)
		{
			cardPoolInfo._0024ylb(p2);
			m_dsBase._0024wHd();
		}
	}

	public void CustomReset(int p1)
	{
		CardPoolInfo cardPoolInfo = GetCardPoolInfo(p1);
		if (cardPoolInfo != null)
		{
			cardPoolInfo._0024Ylb();
			m_dsBase._0024wHd();
		}
	}

	public void IncreaseCardPoolSelectedTimes(int p1, bool p2)
	{
		if (!m_dsBase.m_cardPoolInfos.ContainsKey(p1))
		{
			m_dsBase.m_cardPoolInfos.set_Item(p1, new CardPoolInfo(p1));
		}
		if (p2)
		{
			m_dsBase.m_cardPoolInfos.get_Item(p1).SingleSelectedTimes++;
			m_dsBase.m_cardPoolInfos.get_Item(p1).NoExchangeSelectTimesInCurOpen++;
		}
		else
		{
			m_dsBase.m_cardPoolInfos.get_Item(p1).TenSelectedTimes++;
			m_dsBase.m_cardPoolInfos.get_Item(p1).NoExchangeSelectTimesInCurOpen += 10;
		}
		m_dsBase._0024wHd();
	}

	public bool IsFirstSelect(int p1, bool p2)
	{
		if (m_dsBase.m_cardPoolInfos.ContainsKey(p1))
		{
			CardPoolInfo cardPoolInfo = m_dsBase.m_cardPoolInfos.get_Item(p1);
			if (!p2)
			{
				return cardPoolInfo.TenSelectedTimes <= 0;
			}
			return cardPoolInfo.SingleSelectedTimes <= 0;
		}
		return true;
	}

	public void SetSummonRareCharacter(int p1)
	{
		if (!m_dsBase.m_cardPoolInfos.ContainsKey(p1) || !m_dsBase.m_cardPoolInfos.get_Item(p1).IsSummonRareCharacter)
		{
			if (!m_dsBase.m_cardPoolInfos.ContainsKey(p1))
			{
				m_dsBase.m_cardPoolInfos.set_Item(p1, new CardPoolInfo(p1));
			}
			m_dsBase.m_cardPoolInfos.get_Item(p1).IsSummonRareCharacter = true;
			m_dsBase._0024wHd();
		}
	}

	public int GetSelectedTimes(int p1, bool p2)
	{
		if (m_dsBase.m_cardPoolInfos.ContainsKey(p1))
		{
			CardPoolInfo cardPoolInfo = m_dsBase.m_cardPoolInfos.get_Item(p1);
			if (!p2)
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

	public CardPoolInfo GetCardPoolInfo(int p1)
	{
		if (m_dsBase.m_cardPoolInfos.ContainsKey(p1))
		{
			return m_dsBase.m_cardPoolInfos.get_Item(p1);
		}
		return null;
	}

	public void AddCardPoolInfo(CardPoolInfo p1)
	{
		if (p1 != null)
		{
			m_dsBase.m_cardPoolInfos.set_Item(p1.Id, p1);
			m_dsBase._0024wHd();
		}
	}

	public int GetContinuousSelectTimesWithoutRare(int p1)
	{
		if (p1 == 0)
		{
			return m_dsBase.m_continuousSelectTimesWithoutRare;
		}
		int value = 0;
		if (!m_dsBase.m_m_continuousSelectTimesWithoutRareOfGroup.TryGetValue(p1, out value))
		{
			return 0;
		}
		return value;
	}

	public void SetContinuousSelectTimesWithoutRare(int p1, int p2)
	{
		if (p1 == 0)
		{
			m_dsBase.m_continuousSelectTimesWithoutRare = p2;
		}
		else
		{
			m_dsBase.m_m_continuousSelectTimesWithoutRareOfGroup.set_Item(p1, p2);
		}
		m_dsBase._0024wHd();
	}

	public CardGuaranteeTimesInfo GetCardGuaranteeTimesInfo(int p1)
	{
		if (!m_dsBase.m_guaranteeId2Times.ContainsKey(p1))
		{
			return null;
		}
		return m_dsBase.m_guaranteeId2Times.get_Item(p1);
	}

	public void SetGuaranteeTimesInfo(CardGuaranteeTimesInfo p1)
	{
		m_dsBase.m_guaranteeId2Times.set_Item(p1.GuaranteedId, p1);
		m_dsBase._0024wHd();
	}

	public void SetGuaranteeCurTimes(int p1, int p2)
	{
		if (m_dsBase.m_guaranteeId2Times.ContainsKey(p1))
		{
			m_dsBase.m_guaranteeId2Times.get_Item(p1).CurSelectedTimes = p2;
			m_dsBase._0024wHd();
		}
		else
		{
			DebugUtility._0024WDb("dont contain guarantee info id：" + p1);
		}
	}

	public void SetGuaranteeLoopTimes(int p1, int p2)
	{
		if (m_dsBase.m_guaranteeId2Times.ContainsKey(p1))
		{
			m_dsBase.m_guaranteeId2Times.get_Item(p1).LoopTimes = p2;
			m_dsBase._0024wHd();
		}
		else
		{
			DebugUtility._0024WDb("dont contain guarantee info id：" + p1);
		}
	}

	public void SetGuaranteeTimes(int p1, int p2)
	{
		if (m_dsBase.m_guaranteeId2Times.ContainsKey(p1))
		{
			m_dsBase.m_guaranteeId2Times.get_Item(p1).GuaranteedTimes = p2;
			m_dsBase._0024wHd();
		}
		else
		{
			DebugUtility._0024WDb("dont contain guarantee info id：" + p1);
		}
	}

	public HashSet<int> GetDailySelectedPoolIds()
	{
		return m_dsBase.m_dailySelectedPoolIds;
	}

	public void AddDailySelectedPoolId(int p1)
	{
		m_dsBase.m_dailySelectedPoolIds.Add(p1);
		m_dsBase._0024wHd();
	}

	public void ClearDailySelectedPoolIds()
	{
		m_dsBase.m_dailySelectedPoolIds.Clear();
		m_dsBase._0024wHd();
	}

	public void SetNoExchangeSelectTimesInCurOpen(int p1, int p2)
	{
		if (m_dsBase.m_cardPoolInfos.ContainsKey(p1))
		{
			if (m_dsBase.m_cardPoolInfos.get_Item(p1).NoExchangeSelectTimesInCurOpen != p2)
			{
				m_dsBase.m_cardPoolInfos.get_Item(p1).NoExchangeSelectTimesInCurOpen = p2;
				m_dsBase._0024wHd();
			}
		}
		else
		{
			m_dsBase.m_cardPoolInfos.set_Item(p1, new CardPoolInfo(p1));
			m_dsBase.m_cardPoolInfos.get_Item(p1).NoExchangeSelectTimesInCurOpen = p2;
			m_dsBase._0024wHd();
		}
	}

	public void SetExchangeRewardTimes(int p1, int p2)
	{
		if (m_dsBase.m_exchangeTimes.ContainsKey(p1))
		{
			if (m_dsBase.m_exchangeTimes.get_Item(p1) != p2)
			{
				m_dsBase.m_exchangeTimes.set_Item(p1, p2);
				m_dsBase._0024wHd();
			}
		}
		else
		{
			m_dsBase.m_exchangeTimes.set_Item(p1, p2);
			m_dsBase._0024wHd();
		}
	}

	public int GetExchangeRewardTimes(int p1)
	{
		if (m_dsBase.m_exchangeTimes.ContainsKey(p1))
		{
			return m_dsBase.m_exchangeTimes.get_Item(p1);
		}
		return 0;
	}

	public void SetExchangeItemTimes(int p1, int p2)
	{
		ConfigDataCardPoolExchangeInfo configDataCardPoolExchangeInfo = ConfigDataLoader.Instance.GetConfigDataCardPoolExchangeInfo(p1);
		if (configDataCardPoolExchangeInfo == null)
		{
			DebugUtility._0024WDb("SetExchangeItemTimes exchangeId:{0} failed, times:{1}", p1, p2);
			return;
		}
		int cardPoolId = configDataCardPoolExchangeInfo.CardPoolId;
		if (!m_dsBase.m_cardPoolInfos.ContainsKey(cardPoolId))
		{
			m_dsBase.m_cardPoolInfos.set_Item(cardPoolId, new CardPoolInfo(cardPoolId));
		}
		m_dsBase.m_cardPoolInfos.get_Item(cardPoolId).ExchangeId2Times.set_Item(p1, p2);
		m_dsBase._0024wHd();
	}

	public void SetNewExchangeItemTimes(int p1, int p2, int p3, int p4)
	{
		ConfigDataCardPoolExchangeNewInfo configDataCardPoolExchangeNewInfo = ConfigDataLoader.Instance.GetConfigDataCardPoolExchangeNewInfo(p1);
		if (configDataCardPoolExchangeNewInfo != null)
		{
			if (!m_dsBase.m_cardPoolInfos.TryGetValue(configDataCardPoolExchangeNewInfo.CardPoolId, out var value))
			{
				value = new CardPoolInfo(configDataCardPoolExchangeNewInfo.CardPoolId);
				m_dsBase.m_cardPoolInfos.set_Item(configDataCardPoolExchangeNewInfo.CardPoolId, value);
			}
			SelectCardExchangeInfo selectCardExchangeInfo = value.NewExchangeTimes.Find((SelectCardExchangeInfo selectCardExchangeInfo2) => selectCardExchangeInfo2.ExchangeId == p1 && selectCardExchangeInfo2.FromId == p2 && selectCardExchangeInfo2.ToId == p3);
			if (selectCardExchangeInfo == null)
			{
				selectCardExchangeInfo = new SelectCardExchangeInfo
				{
					ExchangeId = p1,
					FromId = p2,
					ToId = p3
				};
				value.NewExchangeTimes.Add(selectCardExchangeInfo);
			}
			selectCardExchangeInfo.Times = p4;
			m_dsBase._0024wHd();
		}
	}

	public int GetExchangeItemTimes(int p1)
	{
		ConfigDataCardPoolExchangeInfo configDataCardPoolExchangeInfo = ConfigDataLoader.Instance.GetConfigDataCardPoolExchangeInfo(p1);
		if (configDataCardPoolExchangeInfo == null)
		{
			DebugUtility._0024WDb("GetExchangeItemTimes exchangeId:{0} failed", p1);
			return 0;
		}
		int cardPoolId = configDataCardPoolExchangeInfo.CardPoolId;
		if (!m_dsBase.m_cardPoolInfos.ContainsKey(cardPoolId))
		{
			return 0;
		}
		if (!m_dsBase.m_cardPoolInfos.get_Item(cardPoolId).ExchangeId2Times.ContainsKey(p1))
		{
			return 0;
		}
		return m_dsBase.m_cardPoolInfos.get_Item(cardPoolId).ExchangeId2Times.get_Item(p1);
	}

	public int GetNewExchangeItemTimes(int p1, int p2, int p3)
	{
		ConfigDataCardPoolExchangeNewInfo configDataCardPoolExchangeNewInfo = ConfigDataLoader.Instance.GetConfigDataCardPoolExchangeNewInfo(p1);
		if (configDataCardPoolExchangeNewInfo == null)
		{
			return 0;
		}
		if (!m_dsBase.m_cardPoolInfos.TryGetValue(configDataCardPoolExchangeNewInfo.CardPoolId, out var value))
		{
			return 0;
		}
		return value.NewExchangeTimes.Find((SelectCardExchangeInfo selectCardExchangeInfo) => selectCardExchangeInfo.ExchangeId == p1 && selectCardExchangeInfo.FromId == p2 && selectCardExchangeInfo.ToId == p3)?.Times ?? 0;
	}

	public void SetLastSelectTime(int p1, DateTime p2)
	{
		if (m_dsBase.m_cardPoolInfos.ContainsKey(p1))
		{
			if (m_dsBase.m_cardPoolInfos.get_Item(p1).LastSelectTime != p2)
			{
				m_dsBase.m_cardPoolInfos.get_Item(p1).LastSelectTime = p2;
				m_dsBase._0024wHd();
			}
		}
		else
		{
			m_dsBase.m_cardPoolInfos.set_Item(p1, new CardPoolInfo(p1));
			m_dsBase.m_cardPoolInfos.get_Item(p1).LastSelectTime = p2;
			m_dsBase._0024wHd();
		}
	}

	public CondCardPoolUnlockInfo GetCondCardPoolUnlockInfo(int p1)
	{
		CondCardPoolUnlockInfo value = null;
		if (!m_dsBase.m_poolId2CondCardPoolUnlockInfo.TryGetValue(p1, out value))
		{
			return null;
		}
		return value;
	}

	public void SetCondCardPoolUnlockInfo(int p1, CondCardPoolUnlockInfo p2)
	{
		m_dsBase.m_poolId2CondCardPoolUnlockInfo.set_Item(p1, p2);
		m_dsBase._0024wHd();
	}

	public Dictionary<int, int> GetBackFlowGiftId2UsedFreeTimes()
	{
		return m_dsBase.m_backFlowGiftId2UsedFreeTimes;
	}

	public void AddBackFlowGiftUsedFreeTimes(int p1)
	{
		if (m_dsBase.m_backFlowGiftId2UsedFreeTimes.ContainsKey(p1))
		{
			m_dsBase.m_backFlowGiftId2UsedFreeTimes.get_Item(p1)++;
		}
		else
		{
			m_dsBase.m_backFlowGiftId2UsedFreeTimes.Add(p1, 1);
		}
		m_dsBase._0024wHd();
	}

	public void ResetBackFlowGiftUsedFreeTimes()
	{
		m_dsBase.m_backFlowGiftId2UsedFreeTimes.Clear();
		m_dsBase._0024wHd();
	}

	public void ResetBackFlowCardPool(int p1)
	{
		CardPoolInfo cardPoolInfo = GetCardPoolInfo(p1);
		if (cardPoolInfo != null)
		{
			cardPoolInfo.NewExchangeTimes.Clear();
			cardPoolInfo.ExchangeId2Times.Clear();
			cardPoolInfo.CustomCardIds.Clear();
			cardPoolInfo.CustomResetTimes = 0;
			cardPoolInfo.LastSelectRareCardItemsInfoId = 0;
			m_dsBase._0024wHd();
		}
	}

	public int GetSelectTimesByMonthCardDailyFree()
	{
		return m_dsBase.m_selectTimesByMonthCardDailyFree;
	}

	public void SetSelectTimesByMonthCardDailyFree(int p1)
	{
		m_dsBase.m_selectTimesByMonthCardDailyFree = p1;
		m_dsBase._0024wHd();
	}
}
