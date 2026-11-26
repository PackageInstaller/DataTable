using System;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Tools;

[Serializable]
public class EffectPlayable : PlayableBehaviour
{
	[Range(0f, 10f)]
	public float speed = 1f;
}
