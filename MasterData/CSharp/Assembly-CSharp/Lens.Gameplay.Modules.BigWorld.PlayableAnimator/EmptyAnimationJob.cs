using System.Runtime.InteropServices;
using UnityEngine.Animations;

namespace Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

[StructLayout(LayoutKind.Sequential, Size = 1)]
public struct EmptyAnimationJob : IAnimationJob
{
	public void ProcessAnimation(AnimationStream stream)
	{
	}

	public void ProcessRootMotion(AnimationStream stream)
	{
	}
}
