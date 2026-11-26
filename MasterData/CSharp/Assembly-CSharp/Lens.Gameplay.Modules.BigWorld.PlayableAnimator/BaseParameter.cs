using System;

namespace Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

[Serializable]
public class BaseParameter
{
	public string parameterName;

	public EAnimatorControllerParameterType2 type;

	public virtual BaseParameter DeepCopy()
	{
		return null;
	}
}
