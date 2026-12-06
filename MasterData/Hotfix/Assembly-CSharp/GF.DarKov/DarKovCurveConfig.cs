using System;
using UnityEngine;

namespace GF.DarKov;

[Serializable]
[CreateAssetMenu(fileName = "DarKovCurveConfig", menuName = "ScriptableObject/DarKov曲线配置")]
public class DarKovCurveConfig : ScriptableObject
{
	[SerializeField]
	public AnimationCurve AimFadeCurve = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 1f));

	[SerializeField]
	public AnimationCurve ShakeCurve = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 1f));

	[SerializeField]
	public AnimationCurve HitAlphaFadeCurve = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 0f));

	[SerializeField]
	public AnimationCurve HitRadiusFadeCurve = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 1f));

	[SerializeField]
	public AnimationCurve HitRotationFadeCurve = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.5f, 1f), new Keyframe(1f, 0f));

	[SerializeField]
	public AnimationCurve HitMagazineShakeCurve = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.5f, 1f), new Keyframe(1f, 0f));

	[SerializeField]
	public AnimationCurve HpTextAlphaFadeCurve = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 0f));

	[SerializeField]
	public AnimationCurve HpTextXFadeCurve = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 1f));

	[SerializeField]
	public AnimationCurve HpTextYFadeCurve = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 1f));
}
