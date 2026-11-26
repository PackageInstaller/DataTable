using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

[Serializable]
public class AnimatorControllerOverrideClip
{
	public int overrideAnimTypeId;

	public AnimationClip clip;

	public string clipName;
}
