using System;
using DG.Tweening;
using UnityEngine;

namespace Barrack.TimelineTool.TimelineBase;

[Serializable]
public class BarrackFrameMessageTimelineCameraEvent
{
	public bool UseEase;

	public bool Reverse;

	public bool UseCurve;

	public Ease Ease = Ease.Linear;

	public AnimationCurve AnimationCurve;

	public float Duration = 0.3f;

	public Vector3 Offset = Vector3.zero;
}
