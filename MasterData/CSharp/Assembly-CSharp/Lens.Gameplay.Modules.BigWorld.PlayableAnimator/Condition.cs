using System;

namespace Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

[Serializable]
public class Condition
{
	public ConditionType mode = ConditionType.If;

	public string parameterName = "";

	public float threshold;

	public void CopyTo(Condition condition)
	{
		mode = condition.mode;
		parameterName = condition.parameterName;
		threshold = condition.threshold;
	}

	public Condition DeepCopy()
	{
		return new Condition
		{
			mode = mode,
			parameterName = parameterName,
			threshold = threshold
		};
	}
}
