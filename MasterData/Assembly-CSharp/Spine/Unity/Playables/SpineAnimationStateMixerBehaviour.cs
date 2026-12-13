using UnityEngine;
using UnityEngine.Playables;

namespace Spine.Unity.Playables;

public class SpineAnimationStateMixerBehaviour : PlayableBehaviour
{
	private float[] lastInputWeights;

	public int trackIndex;

	private AnimationState dummyAnimationState;

	public override void ProcessFrame(Playable _1, FrameData _1, object _1)
	{
		SkeletonAnimation skeletonAnimation = _1 as SkeletonAnimation;
		SkeletonGraphic skeletonGraphic = _1 as SkeletonGraphic;
		IAnimationStateComponent animationStateComponent = _1 as IAnimationStateComponent;
		ISkeletonComponent skeletonComponent = _1 as ISkeletonComponent;
		if (animationStateComponent == null || skeletonComponent == null)
		{
			return;
		}
		_ = skeletonComponent.Skeleton;
		AnimationState animationState = animationStateComponent.AnimationState;
		if (!Application.isPlaying)
		{
			PreviewEditModePose(_1, skeletonComponent, animationStateComponent, skeletonAnimation, skeletonGraphic);
			return;
		}
		int inputCount = _1.GetInputCount();
		if (lastInputWeights == null || lastInputWeights.Length < inputCount)
		{
			lastInputWeights = new float[inputCount];
			for (int i = 0; i < inputCount; i++)
			{
				lastInputWeights[i] = 0f;
			}
		}
		float[] array = lastInputWeights;
		for (int j = 0; j < inputCount; j++)
		{
			float num = array[j];
			float inputWeight = _1.GetInputWeight(j);
			bool num2 = num == 0f && inputWeight > 0f;
			array[j] = inputWeight;
			if (!num2)
			{
				continue;
			}
			ScriptPlayable<SpineAnimationStateBehaviour> playable = (ScriptPlayable<SpineAnimationStateBehaviour>)_1.GetInput(j);
			SpineAnimationStateBehaviour behaviour = playable.GetBehaviour();
			if (behaviour.animationReference == null)
			{
				float mixDuration = (behaviour.customDuration ? behaviour.mixDuration : animationState.Data.DefaultMix);
				animationState.SetEmptyAnimation(trackIndex, mixDuration);
			}
			else if (behaviour.animationReference.Animation != null)
			{
				TrackEntry trackEntry = animationState.SetAnimation(trackIndex, behaviour.animationReference.Animation, behaviour.loop);
				trackEntry.EventThreshold = behaviour.eventThreshold;
				trackEntry.DrawOrderThreshold = behaviour.drawOrderThreshold;
				trackEntry.TrackTime = (float)playable.GetTime() * (float)playable.GetSpeed();
				trackEntry.TimeScale = (float)playable.GetSpeed();
				trackEntry.AttachmentThreshold = behaviour.attachmentThreshold;
				trackEntry.HoldPrevious = behaviour.holdPrevious;
				if (behaviour.customDuration)
				{
					trackEntry.MixDuration = behaviour.mixDuration;
				}
			}
			if ((bool)skeletonAnimation)
			{
				skeletonAnimation.Update(0f);
				skeletonAnimation.LateUpdate();
			}
			else if ((bool)skeletonGraphic)
			{
				skeletonGraphic.Update(0f);
				skeletonGraphic.LateUpdate();
			}
		}
	}

	public void PreviewEditModePose(Playable _1, ISkeletonComponent _1, IAnimationStateComponent _1, SkeletonAnimation _1, SkeletonGraphic _1)
	{
		if (Application.isPlaying || _1 == null || _1 == null)
		{
			return;
		}
		int inputCount = _1.GetInputCount();
		int num = -1;
		for (int i = 0; i < inputCount; i++)
		{
			if (_1.GetInputWeight(i) > 0f)
			{
				num = i;
			}
		}
		if (num == -1)
		{
			return;
		}
		ScriptPlayable<SpineAnimationStateBehaviour> playable = (ScriptPlayable<SpineAnimationStateBehaviour>)_1.GetInput(num);
		SpineAnimationStateBehaviour behaviour = playable.GetBehaviour();
		Skeleton skeleton = _1.Skeleton;
		if (behaviour.animationReference != null && (bool)behaviour.animationReference.SkeletonDataAsset && _1.SkeletonDataAsset.GetSkeletonData(quiet: true) != behaviour.animationReference.SkeletonDataAsset.GetSkeletonData(quiet: true))
		{
			Debug.LogWarningFormat("SpineAnimationStateMixerBehaviour tried to apply an animation for the wrong skeleton. Expected {0}. Was {1}", _1.SkeletonDataAsset, behaviour.animationReference.SkeletonDataAsset);
		}
		Animation animation = null;
		float trackTime = 0f;
		bool loop = false;
		if (num != 0 && inputCount > 1)
		{
			ScriptPlayable<SpineAnimationStateBehaviour> playable2 = (ScriptPlayable<SpineAnimationStateBehaviour>)_1.GetInput(num - 1);
			SpineAnimationStateBehaviour behaviour2 = playable2.GetBehaviour();
			animation = ((behaviour2.animationReference != null) ? behaviour2.animationReference.Animation : null);
			trackTime = (float)playable2.GetTime() * (float)playable2.GetSpeed();
			loop = behaviour2.loop;
		}
		Animation animation2 = ((behaviour.animationReference != null) ? behaviour.animationReference.Animation : null);
		float num2 = (float)playable.GetTime() * (float)playable.GetSpeed();
		float num3 = behaviour.mixDuration;
		if (!behaviour.customDuration && animation != null && animation2 != null)
		{
			num3 = _1.AnimationState.Data.GetMix(animation, animation2);
		}
		if (trackIndex == 0)
		{
			skeleton.SetToSetupPose();
		}
		if (animation != null && num3 > 0f && num2 < num3)
		{
			dummyAnimationState = dummyAnimationState ?? new AnimationState(_1.SkeletonDataAsset.GetAnimationStateData());
			TrackEntry trackEntry = dummyAnimationState.GetCurrent(0);
			TrackEntry trackEntry2 = trackEntry?.MixingFrom;
			if (trackEntry == null || trackEntry.Animation != animation2 || trackEntry2 == null || trackEntry2.Animation != animation)
			{
				dummyAnimationState.ClearTracks();
				trackEntry2 = dummyAnimationState.SetAnimation(0, animation, loop);
				trackEntry2.AllowImmediateQueue();
				if (animation2 != null)
				{
					trackEntry = dummyAnimationState.SetAnimation(0, animation2, behaviour.loop);
					trackEntry.HoldPrevious = behaviour.holdPrevious;
				}
			}
			trackEntry2.TrackTime = trackTime;
			if (trackEntry != null)
			{
				trackEntry.TrackTime = num2;
				trackEntry.MixTime = num2;
			}
			dummyAnimationState.Update(0f);
			dummyAnimationState.Apply(skeleton);
		}
		else
		{
			animation2?.Apply(skeleton, 0f, num2, behaviour.loop, null, 1f, MixBlend.Setup, MixDirection.In);
		}
		skeleton.UpdateWorldTransform();
		if ((bool)_1)
		{
			_1.LateUpdate();
		}
		else if ((bool)_1)
		{
			_1.LateUpdate();
		}
	}
}
