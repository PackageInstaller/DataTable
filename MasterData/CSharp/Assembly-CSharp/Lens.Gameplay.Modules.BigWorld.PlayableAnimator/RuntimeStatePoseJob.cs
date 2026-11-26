using Unity.Collections;
using UnityEngine.Animations;

namespace Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

public struct RuntimeStatePoseJob : IAnimationJob
{
	public NativeArray<TransformStreamHandle> transformHandles;

	internal NativeArray<PoseData> poseDatas;

	public void ProcessAnimation(AnimationStream stream)
	{
		int length = transformHandles.Length;
		for (int i = 0; i < length; i++)
		{
			transformHandles.get_Item(i).SetLocalTRS(stream, poseDatas.get_Item(i).position, poseDatas.get_Item(i).rotation, poseDatas.get_Item(i).scale, useMask: false);
		}
	}

	public void ProcessRootMotion(AnimationStream stream)
	{
	}
}
