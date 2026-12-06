using System;
using System.Collections.Generic;
using UnityEngine;

namespace DarkSpace;

[Serializable]
public class BulletConfig
{
	public string BulletPath;

	public HDGFIKLJCIO BulletRouteType;

	public PIMILFHPNJI StartLogicPoint = PIMILFHPNJI.RightHandNode;

	public PIMILFHPNJI EndLogicPoint = PIMILFHPNJI.ChestNode;

	public AnimationCurve Curve;

	public bool PlayOnSurface;

	public float Velocity;

	public float DamagePercent;

	public List<DzEffectConfig> FireEffectList;

	public List<DzEffectConfig> HitEffectList;

	private bool ShowCurve => BulletRouteType == HDGFIKLJCIO.Curve;
}
