using System;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class FsmConditionData : BaseConditionData
{
	public AnimConditionMode mode;

	public string name;

	public int nameHash;

	public int index;

	public float threshold;

	public string customValue;

	public FsmConditionData Copy()
	{
		return new FsmConditionData
		{
			listIndex = listIndex,
			mode = mode,
			name = name,
			nameHash = nameHash,
			index = index,
			threshold = threshold,
			customValue = customValue
		};
	}
}
