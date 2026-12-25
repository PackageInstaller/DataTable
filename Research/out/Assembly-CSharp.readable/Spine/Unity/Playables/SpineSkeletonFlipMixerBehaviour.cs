using UnityEngine;
using UnityEngine.Playables;

namespace Spine.Unity.Playables;

public class SpineSkeletonFlipMixerBehaviour : PlayableBehaviour
{
	private float originalScaleX;

	private float originalScaleY;

	private float baseScaleX;

	private float baseScaleY;

	private SpinePlayableHandleBase playableHandle;

	private bool m_FirstFrameHappened;

	public override void ProcessFrame(Playable p1, FrameData p2, object p3)
	{
		playableHandle = p3 as SpinePlayableHandleBase;
		if (playableHandle == null)
		{
			return;
		}
		Skeleton skeleton = playableHandle.Skeleton;
		if (!m_FirstFrameHappened)
		{
			originalScaleX = skeleton.ScaleX;
			originalScaleY = skeleton.ScaleY;
			baseScaleX = Mathf.Abs(originalScaleX);
			baseScaleY = Mathf.Abs(originalScaleY);
			m_FirstFrameHappened = true;
		}
		int inputCount = p1.GetInputCount();
		float num = 0f;
		float num2 = 0f;
		int num3 = 0;
		for (int i = 0; i < inputCount; i++)
		{
			float inputWeight = p1.GetInputWeight(i);
			SpineSkeletonFlipBehaviour behaviour = ((ScriptPlayable<SpineSkeletonFlipBehaviour>)p1.GetInput(i)).GetBehaviour();
			num += inputWeight;
			if (inputWeight > num2)
			{
				SetSkeletonScaleFromFlip(skeleton, behaviour.flipX, behaviour.flipY);
				num2 = inputWeight;
			}
			if (!Mathf.Approximately(inputWeight, 0f))
			{
				num3++;
			}
		}
		if (num3 != 1 && 1f - num > num2)
		{
			skeleton.ScaleX = originalScaleX;
			skeleton.ScaleY = originalScaleY;
		}
	}

	public void SetSkeletonScaleFromFlip(Skeleton p1, bool p2, bool p3)
	{
		p1.ScaleX = (p2 ? (0f - baseScaleX) : baseScaleX);
		p1.ScaleY = (p3 ? (0f - baseScaleY) : baseScaleY);
	}

	public override void OnGraphStop(Playable p1)
	{
		m_FirstFrameHappened = false;
		if (!(playableHandle == null))
		{
			Skeleton skeleton = playableHandle.Skeleton;
			skeleton.ScaleX = originalScaleX;
			skeleton.ScaleY = originalScaleY;
		}
	}
}
