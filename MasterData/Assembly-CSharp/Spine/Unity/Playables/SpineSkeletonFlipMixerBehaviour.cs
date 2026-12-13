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

	public override void ProcessFrame(Playable _1, FrameData _1, object _1)
	{
		playableHandle = _1 as SpinePlayableHandleBase;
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
		int inputCount = _1.GetInputCount();
		float num = 0f;
		float num2 = 0f;
		int num3 = 0;
		for (int i = 0; i < inputCount; i++)
		{
			float inputWeight = _1.GetInputWeight(i);
			SpineSkeletonFlipBehaviour behaviour = ((ScriptPlayable<SpineSkeletonFlipBehaviour>)_1.GetInput(i)).GetBehaviour();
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

	public void SetSkeletonScaleFromFlip(Skeleton _1, bool _1, bool _1)
	{
		_1.ScaleX = (_1 ? (0f - baseScaleX) : baseScaleX);
		_1.ScaleY = (_1 ? (0f - baseScaleY) : baseScaleY);
	}

	public override void OnGraphStop(Playable _1)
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
