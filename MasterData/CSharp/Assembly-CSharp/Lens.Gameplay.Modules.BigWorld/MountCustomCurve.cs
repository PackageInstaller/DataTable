using System;
using Lens.Gameplay.Modules.Common.Tools;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class MountCustomCurve
{
	[Label("描述")]
	public string desc;

	[Tooltip("是否使用曲线")]
	public bool useMountCustomCurve = true;

	[SerializeField]
	private float duration;

	[Label("用于哪种移动类型")]
	public ControlProperty.EMoveType moveType = ControlProperty.EMoveType.Ground;

	[Label("高度曲线")]
	public AnimationCurve highCurve = new AnimationCurve();

	[Label("距离曲线")]
	public AnimationCurve distanceCurve = new AnimationCurve();

	public void SetDuration(float d)
	{
		if (useMountCustomCurve)
		{
			duration = d;
		}
	}

	public float GetDuration()
	{
		return duration;
	}
}
