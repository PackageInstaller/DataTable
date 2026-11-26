using System;

namespace Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

[Serializable]
public class IntParameter : BaseParameter
{
	public int value;

	public override BaseParameter DeepCopy()
	{
		return new IntParameter
		{
			parameterName = parameterName,
			type = type,
			value = value
		};
	}
}
