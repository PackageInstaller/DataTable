using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public class DiceDataSection : DiceDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object _1)
	{
		ClearInitedData();
		DiceDataSectionNtf diceDataSectionNtf = _1 as DiceDataSectionNtf;
		_0024Kcb((ushort)diceDataSectionNtf.Version, (ushort)diceDataSectionNtf.Version);
		m_diceInfo.ActivityId = diceDataSectionNtf.ActivityId;
		m_diceInfo.FreeCount = diceDataSectionNtf.FreeCount;
		m_diceInfo.CurrentSlot = diceDataSectionNtf.CurrentSlot;
		m_diceInfo.DiceRound = diceDataSectionNtf.DiceRound;
		m_diceInfo.LuckyValue = diceDataSectionNtf.LuckyValue;
		m_diceInfo.DailyRollCount = diceDataSectionNtf.DailyRollCount;
		m_diceInfo.ClaimedRoundList.AddRange(diceDataSectionNtf.ClaimedRoundList);
		foreach (ProDiceHistoryInfo diceHistory in diceDataSectionNtf.DiceHistoryList)
		{
			DiceHistoryInfo item = new DiceHistoryInfo
			{
				RewardId = diceHistory.RewardId,
				RewardCount = diceHistory.RewardCount,
				RewardTime = diceHistory.RewardTime
			};
			m_diceInfo.DiceHistoryList.Add(item);
		}
	}
}
