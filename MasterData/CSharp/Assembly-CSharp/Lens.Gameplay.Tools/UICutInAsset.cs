using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.UI;

namespace Lens.Gameplay.Tools;

[Serializable]
public class UICutInAsset : PlayableBehaviour
{
	public float startAlpha;

	public float finishAlpha = 1f;

	public AnimationCurve curve;

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		Graphic component = (playerData as GameObject).GetComponent<Graphic>();
		float time = (float)(playable.GetTime() / playable.GetDuration());
		Color color = component.color;
		color.a = Mathf.Lerp(startAlpha, finishAlpha, curve.Evaluate(time));
		component.color = color;
	}
}
