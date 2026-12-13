using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace ProjectU.LogicComp.DS.Client;

public class SelectCardDataSection : SelectCardDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object _1)
	{
		ClearInitedData();
		SelectCardDataSectionNtf selectCardDataSectionNtf = _1 as SelectCardDataSectionNtf;
		selectCardDataSectionNtf.DailySelectedPoolIds.ForEach((int item) =>
		{
			m_dailySelectedPoolIds.Add(item);
		});
		selectCardDataSectionNtf.CardPools.ForEach((ProCardPoolInfo proCardPoolInfo) =>
		{
			m_cardPoolInfos.set_Item(proCardPoolInfo.PoolId, PBTransformer._0024dDB(proCardPoolInfo));
		});
		selectCardDataSectionNtf.GuaranteedTimesInfo.ForEach((ProCardGuaranteeTimesInfo proCardGuaranteeTimesInfo) =>
		{
			m_guaranteeId2Times.set_Item(proCardGuaranteeTimesInfo.GuaranteeTimesId, PBTransformer._0024DDB(proCardGuaranteeTimesInfo));
		});
		selectCardDataSectionNtf.ExchangeTimes.ForEach((ProDictionary proDictionary) =>
		{
			m_exchangeTimes.Add(proDictionary.Key, proDictionary.Value);
		});
		foreach (KeyValuePair<int, ProCondCardPoolUnlockInfo> item in selectCardDataSectionNtf.PoolId2CondCardPoolUnlockInfo)
		{
			m_poolId2CondCardPoolUnlockInfo.Add(item.Key, PBTransformer._0024FDB(item.Value));
		}
		foreach (KeyValuePair<int, int> backFlowGiftId2UsedFreeTime in selectCardDataSectionNtf.BackFlowGiftId2UsedFreeTimes)
		{
			m_backFlowGiftId2UsedFreeTimes.Add(backFlowGiftId2UsedFreeTime.Key, backFlowGiftId2UsedFreeTime.Value);
		}
		m_selectTimesByMonthCardDailyFree = selectCardDataSectionNtf.SelectTimesByMonthCardDailyFree;
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		m_dailySelectedPoolIds.Clear();
		m_cardPoolInfos.Clear();
		m_guaranteeId2Times.Clear();
		m_exchangeTimes.Clear();
		m_poolId2CondCardPoolUnlockInfo.Clear();
		m_backFlowGiftId2UsedFreeTimes.Clear();
	}
}
