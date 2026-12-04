using System;
using UnityEngine;

namespace CSnap.Client;

[Serializable]
public struct FOuterSetShaderEffectData
{
	public EffectType EffectType;

	public float Delay;

	public float Duration;

	public bool ReleaseWhenEventEnd;

	public bool AutoRelease;

	public bool CreateImmediately;

	public AnimationCurve AnimationCurve { get; set; }
}
