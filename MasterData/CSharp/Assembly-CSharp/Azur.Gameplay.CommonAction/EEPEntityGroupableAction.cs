using System.Collections.Generic;

namespace Azur.Gameplay.CommonAction;

public abstract class EEPEntityGroupableAction : EEPCommonActionBase, IEEPCommonActionEntityGroupable, IEEPCommonActionSubGroupable
{
	public int entityGroupIndex { get; set; } = -1;

	public List<int> limitedIndicesInGroup { get; set; }

	public int wholeGroupSize { get; set; } = -1;

	public int wholeGroupRandomSeed { get; set; } = -1;
}
