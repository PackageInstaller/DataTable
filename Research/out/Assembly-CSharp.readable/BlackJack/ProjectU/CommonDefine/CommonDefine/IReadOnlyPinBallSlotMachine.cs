using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.CommonDefine.CommonDefine;

public interface IReadOnlyPinBallSlotMachine : IRaffleCapabilities
{
	int GetMachineId();

	int GetAffiliatedActivityId();

	int GetPrizePoolLeftPrizeCount(int p1);

	IEnumerable<int> GetPrizePoolLeftPrizeIds(int p1);

	bool CanDrawPinBallWithCountInPrizePool(int p1, int p2);

	IReadyOnlyPinBallPrizePool GetReadyOnlyPinBallPrizePoolById(int p1);

	bool IsPrizePoolOpen(DateTime p1, DateTime p2, int p3);

	IEnumerable<ItemInfo> GetDrawWithCountNeedMaterials(int p1);

	bool IsPrizePoolUnlocked(int p1);

	IList<int> GetAllUnlockedPrizePoolIds();
}
