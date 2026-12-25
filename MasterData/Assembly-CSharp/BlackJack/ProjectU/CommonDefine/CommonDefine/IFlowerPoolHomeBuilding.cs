using System;
using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.CommonDefine.CommonDefine;

public interface IFlowerPoolHomeBuilding : IHomeBuilding, IRectificationFuncParamProvider
{
	bool IsInProcessingNodeUnlock();

	bool IsNodeUnlocked(int p1);

	int GetProcessingUnlockNode();

	DateTime GetProcessingUnlockNodeEndTime();

	IEnumerable<int> GetAllUnlockedNodeIds();

	IList<int> GetUnlockedPlantSeedIds();
}
