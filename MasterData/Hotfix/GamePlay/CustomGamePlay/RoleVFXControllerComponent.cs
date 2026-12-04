using System.Collections.Generic;
using CSnap.Core;
using UnityEngine;
using cfg;

namespace CustomGamePlay;

[Game]
[DontSerialize]
public class RoleVFXControllerComponent : BaseComponent
{
	public float CurrentRoleAlpha = 1f;

	public float TargetRoleAlpha = 1f;

	public float CurrentClothBrokenValue;

	public float TargetClothBrokenValue;

	public Dictionary<EAnimCurveType, VFXPlayAnimInfo> VFXPlayingAnimDict = new Dictionary<EAnimCurveType, VFXPlayAnimInfo>();

	public TrailingVFXState CurrentTrailingVFXState;

	public TrailingVFXState TargetTrailingVFXState;

	public float TrailingEffectAngleLimit = 135f;

	public Dictionary<EAnimCurveType, AnimationCurve> AnimationCurveMap = new Dictionary<EAnimCurveType, AnimationCurve>();

	public override void OnReset()
	{
		CurrentRoleAlpha = 1f;
		TargetRoleAlpha = 1f;
		CurrentClothBrokenValue = 0f;
		VFXPlayingAnimDict.Clear();
		TargetClothBrokenValue = 0f;
		CurrentTrailingVFXState = TrailingVFXState.Disable;
		TargetTrailingVFXState = TrailingVFXState.Disable;
		TrailingEffectAngleLimit = 135f;
		AnimationCurveMap.Clear();
	}
}
