using System;
using System.Collections.Generic;
using UnityEngine;

namespace Azur.Gameplay.World.VATAnimator;

[Serializable]
public class VATAnimatorTransitionConfig
{
	public string fromStateName = "AnyState";

	public string toStateName;

	public bool hasExitTime;

	[Range(0f, 1f)]
	public float exitNormalizedTime = 1f;

	public float duration = 0.1f;

	public int priority;

	public List<VATAnimatorConditionConfig> conditions = new List<VATAnimatorConditionConfig>();
}
