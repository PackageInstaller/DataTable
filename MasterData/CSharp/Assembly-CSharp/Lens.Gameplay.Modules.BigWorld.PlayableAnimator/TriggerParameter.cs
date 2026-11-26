using System;

namespace Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

[Serializable]
public class TriggerParameter : BaseParameter
{
	public bool value;

	public override BaseParameter DeepCopy()
	{
		return new TriggerParameter
		{
			parameterName = parameterName,
			type = type,
			value = value
		};
	}
}
