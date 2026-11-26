using System.Collections.Generic;

namespace Azur.Gameplay.CommonAction;

public interface ICommonActionFactory
{
	bool CreateAction(ICommonActionData data, out ICommonAction action, ICommonBlackBoard blackBoard, int entityGroupIndex = -1, List<int> inLimitedIndicesInGroup = null, int wholeGroupSize = -1, int wholeGroupRandomSeed = -1);

	void Free(ICommonAction action);
}
