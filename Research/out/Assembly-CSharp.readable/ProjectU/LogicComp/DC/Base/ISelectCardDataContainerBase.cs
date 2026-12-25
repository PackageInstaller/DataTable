using System;
using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace ProjectU.LogicComp.DC.Base;

public interface ISelectCardDataContainerBase
{
	bool IsFirstSelect(int p1, bool p2);

	void IncreaseCardPoolSelectedTimes(int p1, bool p2);

	void SetSummonRareCharacter(int p1);

	int GetSelectedTimes(int p1, bool p2);

	Dictionary<int, CardPoolInfo> GetCardPools();

	CardPoolInfo GetCardPoolInfo(int p1);

	void AddCardPoolInfo(CardPoolInfo p1);

	int GetContinuousSelectTimesWithoutRare(int p1);

	void SetContinuousSelectTimesWithoutRare(int p1, int p2);

	CardGuaranteeTimesInfo GetCardGuaranteeTimesInfo(int p1);

	void SetGuaranteeTimesInfo(CardGuaranteeTimesInfo p1);

	void SetGuaranteeCurTimes(int p1, int p2);

	void SetGuaranteeLoopTimes(int p1, int p2);

	void SetGuaranteeTimes(int p1, int p2);

	HashSet<int> GetDailySelectedPoolIds();

	void AddDailySelectedPoolId(int p1);

	void ClearDailySelectedPoolIds();

	void SetNoExchangeSelectTimesInCurOpen(int p1, int p2);

	void SetLastSelectTime(int p1, DateTime p2);

	void SetExchangeRewardTimes(int p1, int p2);

	int GetExchangeRewardTimes(int p1);

	void SetExchangeItemTimes(int p1, int p2);

	void SetNewExchangeItemTimes(int p1, int p2, int p3, int p4);

	int GetExchangeItemTimes(int p1);

	int GetNewExchangeItemTimes(int p1, int p2, int p3);

	void GMReset(int p1);

	void SetCustomCardIds(int p1, IEnumerable<int> p2);

	void CustomReset(int p1);

	CondCardPoolUnlockInfo GetCondCardPoolUnlockInfo(int p1);

	void SetCondCardPoolUnlockInfo(int p1, CondCardPoolUnlockInfo p2);

	Dictionary<int, int> GetBackFlowGiftId2UsedFreeTimes();

	void AddBackFlowGiftUsedFreeTimes(int p1);

	void ResetBackFlowGiftUsedFreeTimes();

	void ResetBackFlowCardPool(int p1);

	int GetSelectTimesByMonthCardDailyFree();

	void SetSelectTimesByMonthCardDailyFree(int p1);
}
