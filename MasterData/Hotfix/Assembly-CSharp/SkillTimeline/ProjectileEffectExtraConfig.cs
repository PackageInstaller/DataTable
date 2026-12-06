using System;
using UnityEngine;

namespace SkillTimeline;

[Serializable]
public class ProjectileEffectExtraConfig
{
	public DDCPHGEJJEK PathMode;

	public string EffectPath;

	public string[] RandomEffectPaths;

	public AnimationCurve Curve;

	public bool PlayOnSurface;

	public float Velocity;

	public int EndDelay;

	public JECEHEFJDCF BirthTiming;

	public int RandomBirthTimeCount;

	public int FixBirthTimeCount;

	public EffectOffset Offset;

	public ScaleConfig ScaleConfig;

	public bool IsDamageDivide;

	public bool IsDamageTextScale;

	public float DamageTextScale;

	public bool IsUseTransformPosition;

	[NonSerialized]
	public bool ShowCurve = true;

	private bool IsRandomPath => PathMode == DDCPHGEJJEK.Random;

	private bool IsSinglePath => PathMode == DDCPHGEJJEK.Single;

	private bool _RandomBirthTiming => BirthTiming == JECEHEFJDCF.RandomTime;

	private bool _FixBirthTiming => BirthTiming == JECEHEFJDCF.FixTime;
}
