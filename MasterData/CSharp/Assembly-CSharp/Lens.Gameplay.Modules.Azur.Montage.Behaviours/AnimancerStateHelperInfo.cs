using System;
using Lens.Framework;
using Lens.Framework.Animancer;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur.Montage.Behaviours;

[Serializable]
public class AnimancerStateHelperInfo : IClass
{
	public int layerIndex = -1;

	public float weight;

	public float speed;

	public bool isLooping;

	public float time;

	public AnimationClip animationClip;

	public AnimancerState state;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public virtual void OnReset()
	{
		state = null;
		animationClip = null;
		layerIndex = -1;
		weight = 1f;
		speed = 1f;
		time = 0f;
		isLooping = false;
	}
}
