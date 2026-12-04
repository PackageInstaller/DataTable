using System;
using Animancer;
using UnityEngine;

namespace CSnap.Client;

[Serializable]
public struct MontageAnim
{
	[HideInInspector]
	public float Speed;

	public ERoleAnimLayer TargetLayer;

	public MotionTransition AbilityAnimClip;

	[HideInInspector]
	public string MontageName;
}
