using System;
using UnityEngine;

namespace BlackJack.ProjectU.Scene;

[Serializable]
public class ActorMorphEyeInfo
{
	public float shakeRange = 0.1f;

	public float shakeInterval = 9f;

	public float shakeRandom = 1f;

	public float shakeShortInterval = 9f;

	public float shakeShortRandom = 1f;

	public int shakeShortCount = 3;

	public string clipName = string.Empty;

	public bool leftEyeNeedBlink = true;

	public string leftEyeBlendShapeName = string.Empty;

	[Range(0f, 1f)]
	public float leftEyeMax = 1f;

	public bool rightEyeNeedBlink = true;

	public string rightEyeBlendShapeName = string.Empty;

	[Range(0f, 1f)]
	public float rightEyeMax = 1f;
}
