using System;

namespace Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

[Serializable]
public class BoolParameter : BaseParameter
{
	public bool value;

	public override BaseParameter DeepCopy()
	{
		return new BoolParameter
		{
			parameterName = parameterName,
			type = type,
			value = value
		};
	}
}
