using System.Collections.Generic;

namespace Azur.Gameplay.CommonAction;

public interface IEEPCommonActionSubGroupable
{
	List<int> limitedIndicesInGroup { get; set; }

	int wholeGroupSize { get; set; }

	int wholeGroupRandomSeed { get; set; }
}
