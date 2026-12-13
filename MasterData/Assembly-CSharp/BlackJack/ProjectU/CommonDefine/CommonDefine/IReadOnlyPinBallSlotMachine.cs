using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.CommonDefine.CommonDefine;

public interface IReadOnlyPinBallSlotMachine : IRaffleCapabilities
{
	int GetMachineId();

	int GetAffiliatedActivityId();

	int GetPrizePoolLeftPrizeCount(int _1);

	IEnumerable<int> GetPrizePoolLeftPrizeIds(int _1);

	bool CanDrawPinBallWithCountInPrizePool(int _1, int _1);

	IReadyOnlyPinBallPrizePool GetReadyOnlyPinBallPrizePoolById(int _1);

	bool IsPrizePoolOpen(DateTime _1, DateTime _1, int _1);

	IEnumerable<ItemInfo> GetDrawWithCountNeedMaterials(int _1);

	bool IsPrizePoolUnlocked(int _1);

	IList<int> GetAllUnlockedPrizePoolIds();
}
