using System;
using Lens.Gameplay.Managers;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class AnimationClipData
{
	public string clipName;

	public EAnimationType type;

	public MyFloat time;

	public bool hasRootMotion;

	public bool isBlendTree;
}
