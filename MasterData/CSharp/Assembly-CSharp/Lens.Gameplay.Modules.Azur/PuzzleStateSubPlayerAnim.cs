using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

[Serializable]
public class PuzzleStateSubPlayerAnim : PuzzleStateSubPlayerBase
{
	public Animator animator;

	public string animationName;

	public AnimationClip clip;

	public override void Start()
	{
		base.Start();
		animator.Play(animationName);
	}

	public override void Stop()
	{
		base.Stop();
	}
}
