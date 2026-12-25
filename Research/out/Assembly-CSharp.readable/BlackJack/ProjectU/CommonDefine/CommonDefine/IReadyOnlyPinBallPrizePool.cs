using System.Collections.Generic;

namespace BlackJack.ProjectU.CommonDefine.CommonDefine;

public interface IReadyOnlyPinBallPrizePool
{
	int GetId();

	int GetStartTimeOffset();

	IEnumerable<int> GetLeftNormalPrizeIds();

	IEnumerable<int> GetLeftGrandPrizeIds();

	IEnumerable<int> GetAllLeftPrizeIds();

	bool CanUnlockNextPrizePool();

	IDictionary<int, int> GetAlreadyGetPrizeIdAndCountByPrizeType(PinBallMachinePrizeType p1);

	IEnumerable<PrizeRecord> GetPrizeRecords();
}
