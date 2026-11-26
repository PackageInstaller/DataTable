using System;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Story;

[Serializable]
public class StoryCharacterEyeLookAtAsset : PlayableBehaviour
{
	public bool IsEnableEyeLookAt;

	[Range(-1f, 1f)]
	public float XMove;

	[Range(-1f, 1f)]
	public float YMove;

	public bool IsEnablePupilSway;

	[Range(0.01f, 2f)]
	public float SwayFrequency = 0.16f;

	[Range(-180f, 180f)]
	public float SwayAmplitudeMin;

	[Range(-180f, 180f)]
	public float SwayAmplitudeMax = 6f;

	public bool IsEnableEyeBoneScale;

	public Vector3 LeftEyeBoneScale = Vector3.one;

	public Vector3 RightEyeBoneScale = Vector3.one;
}
