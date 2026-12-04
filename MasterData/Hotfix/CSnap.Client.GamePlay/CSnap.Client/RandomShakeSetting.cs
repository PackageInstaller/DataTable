using System;
using UnityEngine;

namespace CSnap.Client;

[Serializable]
public class RandomShakeSetting
{
	public AnimationCurve randomShakeScale = AnimationCurve.Constant(0f, 1f, 1f);

	public float shakeForwardMin = -1f;

	public float shakeForwardMax = 1f;

	public float shakeRightMin;

	public float shakeRightMax;

	public float shakeUpMin;

	public float shakeUpMax;
}
