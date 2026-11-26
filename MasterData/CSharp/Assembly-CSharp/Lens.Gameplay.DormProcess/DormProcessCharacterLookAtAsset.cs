using System;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Serialization;
using UnityEngine.Timeline;

namespace Lens.Gameplay.DormProcess;

[Serializable]
public class DormProcessCharacterLookAtAsset : PlayableBehaviour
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
	public DormProcessCharacterActor characterActor;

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

	[Header("默认主角")]
	public bool defaultPlayer;

	public bool openLookAtCloseEye;

	public float lookAtCloseEyeStartTime = 0.2f;

	[SerializeField]
	private bool m_CanLookAtAutoCloseEye;

	private LookAtAutoCloseEyeStatus m_LookAtAutoCloseEyeStatus;

	private bool m_LastIsEnableBlinkEye;

	private int m_TurnToTargetImmediatelyFrameCount;

	public void SetIK()
	{
		if (characterActor == null)
		{
			return;
		}
		if ((lookAtId == -1 && !defaultPlayer) || isClearLookAt)
		{
			characterActor.NewSetLookAtTarget((Transform)null, 0.3f);
			characterActor.SetClearLookAtLastTarget();
			return;
		}
		if (defaultPlayer)
		{
			RelativeTransform relativeTransform = EntityManager.ControllingEntity?.entity?.transform;
			if (relativeTransform != null)
			{
				characterActor.NewSetLookAtTarget(characterActor.GetHead(relativeTransform.gameObject.transform));
			}
		}
		else
		{
			DormProcessCharacterActor target = AzurWorld.DormProcessMgr.Section.layout.characterActors.Find((DormProcessCharacterActor a) => a.id == lookAtId);
			characterActor.NewSetLookAtTarget(target);
		}
		characterActor.SetHeadWeight(headWeight);
		characterActor.SetLookAtSpeed(lookAtChangeSpeed);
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
		m_TurnToTargetImmediatelyFrameCount = 0;
		SetLookAtTurnToTargetImmediately();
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
			m_LastIsEnableBlinkEye = characterActor.BlinkEye.isEyeBlinkEnabled;
			characterActor.ResetToOpenStatus();
		}
		else if (m_LookAtAutoCloseEyeStatus == LookAtAutoCloseEyeStatus.ForceOpenBlinkEye)
		{
			if (director.time > clip.start + (double)lookAtCloseEyeStartTime)
			{
				m_LookAtAutoCloseEyeStatus = LookAtAutoCloseEyeStatus.StartLookAtEye;
				characterActor.EnableBlinkEye(isEnable: false);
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
			characterActor.control.SetBlendShapeValueWithSource("eyelash_close_l", num, DormProcessCharacterAnimationControl.BlendShapeSource.LookAt);
			characterActor.control.SetBlendShapeValueWithSource("eyelash_close_r", num, DormProcessCharacterAnimationControl.BlendShapeSource.LookAt);
		}
	}

	public void ClearLookAtAutoCloseEye()
	{
		if (m_LookAtAutoCloseEyeStatus != LookAtAutoCloseEyeStatus.None)
		{
			m_LookAtAutoCloseEyeStatus = LookAtAutoCloseEyeStatus.None;
			characterActor.EnableBlinkEye(m_LastIsEnableBlinkEye);
			characterActor.control.ReleaseAllBlendShapeBySource(DormProcessCharacterAnimationControl.BlendShapeSource.LookAt);
		}
	}
}
