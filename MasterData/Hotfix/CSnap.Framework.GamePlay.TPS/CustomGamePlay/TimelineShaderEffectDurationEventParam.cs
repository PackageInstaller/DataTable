using System;
using FluxEnum;
using UnityEngine;

namespace CustomGamePlay;

[Serializable]
public struct TimelineShaderEffectDurationEventParam
{
	public FluxShaderEffectType EffectType;

	public float Delay;

	public float Duration;

	public bool ReleaseWhenEventEnd;

	public bool AutoRelease;

	public bool CreateImmediately;

	public AnimationCurve AnimationCurve { get; set; }
}
