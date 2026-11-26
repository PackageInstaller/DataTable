using System;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Serialization;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story;

[Serializable]
public class StoryCharacterLookAtAsset : PlayableBehaviour
{
	private enum LookAtAutoCloseEyeStatus
	{
		None,
		ForceOpenBlinkEye,
		StartLookAtEye
	}

	public const float LookAtDummyXOffset = 0.2f;

	public const float LookAtCloseEyeTime = 0.2f;

	[NonSerialized]
	public PlayableDirector director;

	[NonSerialized]
	public TimelineClip clip;

	[NonSerialized]
	public CharacterActor characterActor;

	[NonSerialized]
	private StoryActor lookAtActor;

	public bool isClearLookAt;

	public int lookAtId = -1;

	public bool openWeightAnimation;

	[FormerlySerializedAs("HeadWeight")]
	public float headWeight = 0.4f;

	public float bodyWeight;

	public bool useEyesIK;

	public float eyesWeight = 0.4f;

	[HideInInspector]
	public bool isDummy;

	[Header("是否跳过转头动画")]
	public bool isSkipAnimation;

	[Header("转头速度(数值越大越慢)")]
	public float lookAtChangeSpeed = 0.3f;

	public bool openLookAtCloseEye;

	public float lookAtCloseEyeStartTime = 0.2f;

	[SerializeField]
	private bool m_CanLookAtAutoCloseEye;

	[Header("手部约束")]
	public bool leftHandConstraint;

	[Range(0f, 1f)]
	public float leftHandWeight = 1f;

	public bool leftHandHead;

	public bool leftHandHip;

	public bool rightHandConstraint;

	[Range(0f, 1f)]
	public float rightHandWeight = 1f;

	public bool rightHandHead;

	public bool rightHandHip;

	private LookAtAutoCloseEyeStatus m_LookAtAutoCloseEyeStatus;

	private int m_TurnToTargetImmediatelyFrameCount;

	public void SetIK()
	{
		if (characterActor == null)
		{
			return;
		}
		if (lookAtId == -1 || isClearLookAt)
		{
			characterActor.NewSetLookAtTarget(null);
			ClearHandConstraintOnIKRestore();
			return;
		}
		if (isDummy)
		{
			lookAtActor = AzurWorld.StoryMgr.Section.layout.dummyActors.Find((DummyActor a) => a.id == lookAtId);
		}
		else
		{
			lookAtActor = AzurWorld.StoryMgr.Section.layout.characterActors.Find((CharacterActor a) => a.id == lookAtId);
		}
		characterActor.NewSetLookAtTarget(lookAtActor);
		characterActor.SetHeadWeight(headWeight);
		characterActor.SetLookAtSpeed(isSkipAnimation ? 0f : lookAtChangeSpeed);
		characterActor.SetBodyWeight(bodyWeight);
		characterActor.SetUseBodyWeight(bodyWeight != 0f);
		characterActor.SetUseEyesIK(useEyesIK);
		if (useEyesIK)
		{
			characterActor.SetOverrideEyesWeight(eyesWeight);
			if (headWeight == 0f)
			{
				characterActor.SetHeadWeight(0.001f);
			}
		}
		SetHandConstraintToIKRestore();
		m_TurnToTargetImmediatelyFrameCount = 0;
	}

	private void SetHandConstraintToIKRestore()
	{
		if (characterActor == null)
		{
			return;
		}
		LookAtIKRestore component = characterActor.GetComponent<LookAtIKRestore>();
		if (component != null)
		{
			if (leftHandConstraint || rightHandConstraint)
			{
				component.SetHandConstraintConfig(this);
			}
			else
			{
				component.ClearHandConstraint();
			}
		}
	}

	private void ClearHandConstraintOnIKRestore()
	{
		if (!(characterActor == null))
		{
			LookAtIKRestore component = characterActor.GetComponent<LookAtIKRestore>();
			if (component != null)
			{
				component.ClearHandConstraint();
			}
		}
	}

	public void SetLookAtTurnToTargetImmediately()
	{
		m_TurnToTargetImmediatelyFrameCount++;
		if (m_TurnToTargetImmediatelyFrameCount <= 2 && characterActor != null && isSkipAnimation)
		{
			characterActor.LookAtTurnToTargetImmediately();
		}
	}

	public void UpdateAnimationWeights()
	{
		if (!(characterActor == null) && !isClearLookAt && lookAtId != -1 && openWeightAnimation)
		{
			characterActor.SetHeadWeight(headWeight);
			characterActor.SetBodyWeight(bodyWeight);
			characterActor.SetUseBodyWeight(bodyWeight != 0f);
		}
	}

	public void CheckLookAtAutoCloseEye()
	{
		if (clip == null || characterActor == null || characterActor.control == null || !openLookAtCloseEye || !m_CanLookAtAutoCloseEye || clip.duration < (double)(lookAtCloseEyeStartTime + 0.4f))
		{
			return;
		}
		if (m_LookAtAutoCloseEyeStatus == LookAtAutoCloseEyeStatus.None)
		{
			m_LookAtAutoCloseEyeStatus = LookAtAutoCloseEyeStatus.ForceOpenBlinkEye;
			characterActor.ResetToOpenStatus();
		}
		else if (m_LookAtAutoCloseEyeStatus == LookAtAutoCloseEyeStatus.ForceOpenBlinkEye)
		{
			if (director.time > clip.start + (double)lookAtCloseEyeStartTime)
			{
				m_LookAtAutoCloseEyeStatus = LookAtAutoCloseEyeStatus.StartLookAtEye;
				characterActor.CloseBlinkEye(CharacterActor.EBlinkEyeCloseMask.LookAt);
			}
		}
		else if (m_LookAtAutoCloseEyeStatus == LookAtAutoCloseEyeStatus.StartLookAtEye)
		{
			float num = 100f;
			float num2 = (float)director.time - (float)clip.start - lookAtCloseEyeStartTime;
			if (num2 <= 0.2f)
			{
				num = Mathf.Lerp(0f, 100f, num2 / 0.2f);
			}
			else
			{
				num = ((!(num2 <= 0.4f)) ? 0f : Mathf.Lerp(100f, 0f, (num2 - 0.2f) / 0.2f));
			}
			characterActor.control.SetBlendShapeValueWithSource("eyelash_close_l", num, StoryCharacterAnimationControl.BlendShapeSource.LookAt);
			characterActor.control.SetBlendShapeValueWithSource("eyelash_close_r", num, StoryCharacterAnimationControl.BlendShapeSource.LookAt);
		}
	}

	public void ClearLookAtAutoCloseEye()
	{
		if (m_LookAtAutoCloseEyeStatus != LookAtAutoCloseEyeStatus.None)
		{
			m_LookAtAutoCloseEyeStatus = LookAtAutoCloseEyeStatus.None;
			characterActor.OpenBlinkEye(CharacterActor.EBlinkEyeCloseMask.LookAt);
			characterActor.control.ReleaseAllBlendShapeBySource(StoryCharacterAnimationControl.BlendShapeSource.LookAt);
		}
	}
}
