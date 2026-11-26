using System;

namespace Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

[Serializable]
public class Motion
{
	public string motionName;

	public OverrideClipMotion[] overrideClipMotions;

	public virtual Motion DeepCopy()
	{
		return null;
	}
}
