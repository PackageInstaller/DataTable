using System;

namespace Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

[Serializable]
public class FloatParameter : BaseParameter
{
	public float value;

	public override BaseParameter DeepCopy()
	{
		return new FloatParameter
		{
			parameterName = parameterName,
			type = type,
			value = value
		};
	}
}
