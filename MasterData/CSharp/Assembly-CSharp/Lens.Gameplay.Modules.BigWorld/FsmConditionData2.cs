using System;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class FsmConditionData2
{
	public AnimConditionMode2 mode;

	public string name;

	public float threshold;

	public string customValue;

	public FsmConditionData2 Copy()
	{
		return new FsmConditionData2
		{
			mode = mode,
			name = name,
			threshold = threshold,
			customValue = customValue
		};
	}
}
