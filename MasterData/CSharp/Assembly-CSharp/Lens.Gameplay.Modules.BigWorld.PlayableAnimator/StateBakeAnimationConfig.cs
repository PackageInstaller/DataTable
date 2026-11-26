using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

[Serializable]
public class StateBakeAnimationConfig : ScriptableObject
{
	public List<StateBakeAnimationInfo> StateBakeAnimationInfos = new List<StateBakeAnimationInfo>();

	public List<BakeAnimCurve> BakeAnimCurves = new List<BakeAnimCurve>();

	public List<HomePetSkillInfo> HomePetSkillInfos = new List<HomePetSkillInfo>();

	public float liftStartBindDistance;

	public float liftStartUpBindDistance;

	public float liftStartDownBindDistance;

	public float headHeight;

	[Tooltip("待机眨眼曲线。空则走线性 blendshape。")]
	public BlinkEyeClipData blinkEyeClip;

	public StateBakeAnimationInfo GetStateBakeAnimationInfo(EFsmStateType fsmStateType)
	{
		foreach (StateBakeAnimationInfo stateBakeAnimationInfo in StateBakeAnimationInfos)
		{
			if (stateBakeAnimationInfo.fsmStateType == fsmStateType)
			{
				return stateBakeAnimationInfo;
			}
		}
		return null;
	}

	public BakeAnimCurve GetBakeAnimCurve(EAnimState stateName, EBoneName boneName)
	{
		foreach (BakeAnimCurve bakeAnimCurf in BakeAnimCurves)
		{
			if (bakeAnimCurf.stateName == stateName && bakeAnimCurf.boneName == boneName)
			{
				return bakeAnimCurf;
			}
		}
		return null;
	}

	public void GetHomePetSKillInfo(List<string> animName, out Vector3 offset, out float rotY)
	{
		offset = Vector3.zero;
		rotY = 0f;
		foreach (HomePetSkillInfo homePetSkillInfo in HomePetSkillInfos)
		{
			if (animName.Contains(homePetSkillInfo.animName))
			{
				offset = homePetSkillInfo.offset;
				rotY = homePetSkillInfo.rotY;
				break;
			}
		}
	}

	public float GetLiftStartBindDistance(float angle)
	{
		if (angle > 0f)
		{
			return Mathf.Lerp(liftStartBindDistance, liftStartUpBindDistance, Mathf.Clamp01(angle / 30f));
		}
		if (angle < 0f)
		{
			return Mathf.Lerp(liftStartBindDistance, liftStartDownBindDistance, Mathf.Clamp01((0f - angle) / 30f));
		}
		return liftStartBindDistance;
	}
}
