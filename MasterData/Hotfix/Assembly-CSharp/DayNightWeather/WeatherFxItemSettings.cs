using System;
using UnityEngine;

namespace DayNightWeather;

[Serializable]
public class WeatherFxItemSettings
{
	public bool enabled = true;

	public string displayName = "新特效";

	public DNKEGLJECOH bindingType;

	public ODLALBFEFEO controlMode;

	public GameObject fxPrefab;

	public string sceneHierarchyPath;

	public Vector3 localPosition = Vector3.zero;

	public Vector3 localEulerAngles = Vector3.zero;

	public Vector3 localScale = Vector3.one;

	[Range(0f, 1f)]
	public float intensity = 1f;

	public AnimationCurve alphaCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	public int animatorLayer;

	public float animatorFadeDuration = 0.1f;

	public string animatorStartState = "start";

	public string animatorLoopState = "loop";

	public string animatorEndState = "end";
}
