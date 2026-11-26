using System;

namespace Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

[Serializable]
public class StringParameter : BaseParameter
{
	public string value;

	public override BaseParameter DeepCopy()
	{
		return new StringParameter
		{
			parameterName = parameterName,
			type = type,
			value = value
		};
	}
}
