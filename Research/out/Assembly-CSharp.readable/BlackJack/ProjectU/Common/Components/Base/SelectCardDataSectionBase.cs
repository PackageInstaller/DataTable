using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class SelectCardDataSectionBase : DataSection
{
	public Dictionary<int, CardPoolInfo> m_cardPoolInfos = new Dictionary<int, CardPoolInfo>();

	public Dictionary<int, CardGuaranteeTimesInfo> m_guaranteeId2Times = new Dictionary<int, CardGuaranteeTimesInfo>();

	public int m_continuousSelectTimesWithoutRare;

	public Dictionary<int, int> m_m_continuousSelectTimesWithoutRareOfGroup = new Dictionary<int, int>();

	public HashSet<int> m_dailySelectedPoolIds = new HashSet<int>();

	public Dictionary<int, int> m_exchangeTimes = new Dictionary<int, int>();

	public Dictionary<int, CondCardPoolUnlockInfo> m_poolId2CondCardPoolUnlockInfo = new Dictionary<int, CondCardPoolUnlockInfo>();

	public Dictionary<int, int> m_backFlowGiftId2UsedFreeTimes = new Dictionary<int, int>();

	public int m_selectTimesByMonthCardDailyFree;

	public override DataSectionId _0024YqD()
	{
		return DataSectionId.DataSectionId_SelectCard;
	}
}
