using System;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Tools;

[Serializable]
public class CharacterLookAtPlayable : PlayableBehaviour
{
	[Header("Weight")]
	[Tooltip("The body weight.")]
	[Range(0f, 1f)]
	public float bodyWeight = 0.2f;

	public AnimationCurve spineWeightCurve = new AnimationCurve(new Keyframe(0f, 0.3f), new Keyframe(1f, 1f));

	[Space(10f)]
	[Tooltip("The head weight.")]
	[Range(0f, 1f)]
	public float headWeight = 1f;

	[Space(10f)]
	[Tooltip("The eyes weight.")]
	[Range(0f, 1f)]
	public float eyesWeight;

	[Tooltip("Left eye sub weight.")]
	[Range(0f, 1f)]
	public float lEyeSubWeight = 1f;

	[Tooltip("Right eye sub weight.")]
	[Range(0f, 1f)]
	public float rEyeSubWeight = 1f;
}
