using System;
using Lens.Gameplay.Modules.Common.Tools;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class TKnockBack
{
	[Label("描述")]
	public string desc;

	public float duration;

	[Label("受击类型")]
	public EKnockBackType knockBackType = EKnockBackType.HeavyHit;

	[Label("高度曲线")]
	public AnimationCurve heightCurve = new AnimationCurve();

	[Label("距离曲线")]
	public AnimationCurve distanceCurve = new AnimationCurve();

	[Label("是否限制击飞高度")]
	public bool isLimitHeight;

	[Label("击飞高度限制值")]
	public float limitHeight = 1.22f;

	[Label("高度限制时的下落速度")]
	public float limitFallSpeed = 0.1f;
}
