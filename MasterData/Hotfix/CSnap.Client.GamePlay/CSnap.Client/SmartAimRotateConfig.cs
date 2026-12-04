using System;
using UnityEngine;

namespace CSnap.Client;

[Serializable]
public class SmartAimRotateConfig
{
	public AnimationCurve FireRotateSlider = new AnimationCurve();

	public float FireRotateSliderSpeedMax = 1f;

	public float FireEscapeLimit = 10f;

	public float FireEscapeLimit_length = 10f;

	public SmartAimFireEscapeMode FireEscapeMode;

	public SmartAimFireEscapeCondition FireEscapeLimitMode = SmartAimFireEscapeCondition.Length;

	public float RotateDelay = 0.5f;

	public float RotatePauseOnHide = 1f;

	public float RotatePauseOn0p = 10f;
}
