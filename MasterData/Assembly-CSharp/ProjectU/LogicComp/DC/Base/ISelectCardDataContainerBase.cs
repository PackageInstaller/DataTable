using System;
using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace ProjectU.LogicComp.DC.Base;

public interface ISelectCardDataContainerBase
{
	bool IsFirstSelect(int _1, bool _1);

	void IncreaseCardPoolSelectedTimes(int _1, bool _1);

	void SetSummonRareCharacter(int _1);

	int GetSelectedTimes(int _1, bool _1);

	Dictionary<int, CardPoolInfo> GetCardPools();

	CardPoolInfo GetCardPoolInfo(int _1);

	void AddCardPoolInfo(CardPoolInfo _1);

	int GetContinuousSelectTimesWithoutRare(int _1);

	void SetContinuousSelectTimesWithoutRare(int _1, int _1);

	CardGuaranteeTimesInfo GetCardGuaranteeTimesInfo(int _1);

	void SetGuaranteeTimesInfo(CardGuaranteeTimesInfo _1);

	void SetGuaranteeCurTimes(int _1, int _1);

	void SetGuaranteeLoopTimes(int _1, int _1);

	void SetGuaranteeTimes(int _1, int _1);

	HashSet<int> GetDailySelectedPoolIds();

	void AddDailySelectedPoolId(int _1);

	void ClearDailySelectedPoolIds();

	void SetNoExchangeSelectTimesInCurOpen(int _1, int _1);

	void SetLastSelectTime(int _1, DateTime _1);

	void SetExchangeRewardTimes(int _1, int _1);

	int GetExchangeRewardTimes(int _1);

	void SetExchangeItemTimes(int _1, int _1);

	void SetNewExchangeItemTimes(int _1, int _1, int _1, int _1);

	int GetExchangeItemTimes(int _1);

	int GetNewExchangeItemTimes(int _1, int _1, int _1);

	void GMReset(int _1);

	void SetCustomCardIds(int _1, IEnumerable<int> _1);

	void CustomReset(int _1);

	CondCardPoolUnlockInfo GetCondCardPoolUnlockInfo(int _1);

	void SetCondCardPoolUnlockInfo(int _1, CondCardPoolUnlockInfo _1);

	Dictionary<int, int> GetBackFlowGiftId2UsedFreeTimes();

	void AddBackFlowGiftUsedFreeTimes(int _1);

	void ResetBackFlowGiftUsedFreeTimes();

	void ResetBackFlowCardPool(int _1);

	int GetSelectTimesByMonthCardDailyFree();

	void SetSelectTimesByMonthCardDailyFree(int _1);
}
