using System;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Tools;

[Serializable]
public class BloomBehaviourV2 : PlayableBehaviour
{
	public float intensity;

	[Range(0f, 1f)]
	public float threshold;

	[Range(0f, 1f)]
	public float scatter;

	public float clamp;

	public Color tint;
}
