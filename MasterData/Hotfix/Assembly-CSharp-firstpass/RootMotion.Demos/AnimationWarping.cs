using System;
using RootMotion.FinalIK;
using UnityEngine;

namespace RootMotion.Demos;

public class AnimationWarping : OffsetModifier
{
	[Serializable]
	public struct Warp
	{
		[Tooltip("Layer of the 'Animation State' in the Animator.")]
		public int animationLayer;

		[Tooltip("Name of the state in the Animator to warp.")]
		public string animationState;

		[Tooltip("Warping weight by normalized time of the animation state.")]
		public AnimationCurve weightCurve;

		[Tooltip("Animated point to warp from. This should be in character space so keep this Transform parented to the root of the character.")]
		public Transform warpFrom;

		[Tooltip("World space point to warp to.")]
		public Transform warpTo;

		[Tooltip("Which FBBIK effector to use?")]
		public FullBodyBipedEffector effector;
	}

	[Serializable]
	public enum EffectorMode
	{
		PositionOffset,
		Position
	}

	[Tooltip("Reference to the Animator component to use")]
	public Animator animator;

	[Tooltip("Using effector.positionOffset or effector.position with effector.positionWeight? The former will enable you to use effector.position for other things, the latter will weigh in the effectors, hence using Reach and Pull in the process.")]
	public EffectorMode effectorMode;

	[Space(10f)]
	[Tooltip("The array of warps, can have multiple simultaneous warps.")]
	public Warp[] warps;

	private EffectorMode GLABHADDDGJ;

	private void OnDisable()
	{
		if (effectorMode == EffectorMode.Position)
		{
			Warp[] array = warps;
			for (int i = 0; i < array.Length; i++)
			{
				Warp warp = array[i];
				ik.solver.MFLOGMKLINF(warp.effector).positionWeight = 0f;
			}
		}
	}

	protected override void Start()
	{
		base.Start();
		GLABHADDDGJ = effectorMode;
	}

	protected override void KHGICOIJGPG()
	{
		for (int i = 0; i < warps.Length; i++)
		{
			float num = DOLHIGLBDON(i);
			Vector3 vector = warps[i].warpTo.position - warps[i].warpFrom.position;
			switch (effectorMode)
			{
			case EffectorMode.PositionOffset:
				ik.solver.MFLOGMKLINF(warps[i].effector).positionOffset += vector * num * weight;
				break;
			case EffectorMode.Position:
				ik.solver.MFLOGMKLINF(warps[i].effector).position = ik.solver.MFLOGMKLINF(warps[i].effector).bone.position + vector;
				ik.solver.MFLOGMKLINF(warps[i].effector).positionWeight = weight * num;
				break;
			}
		}
		if (GLABHADDDGJ == EffectorMode.Position && effectorMode == EffectorMode.PositionOffset)
		{
			Warp[] array = warps;
			for (int j = 0; j < array.Length; j++)
			{
				Warp warp = array[j];
				ik.solver.MFLOGMKLINF(warp.effector).positionWeight = 0f;
			}
		}
		GLABHADDDGJ = effectorMode;
	}

	public float DOLHIGLBDON(int HFKDLHLKIFI)
	{
		if (HFKDLHLKIFI < 0)
		{
			Debug.LogError("Warp index out of range.");
			return 0f;
		}
		if (HFKDLHLKIFI >= warps.Length)
		{
			Debug.LogError("Warp index out of range.");
			return 0f;
		}
		if (animator == null)
		{
			Debug.LogError("Animator unassigned in AnimationWarping");
			return 0f;
		}
		AnimatorStateInfo currentAnimatorStateInfo = animator.GetCurrentAnimatorStateInfo(warps[HFKDLHLKIFI].animationLayer);
		if (!currentAnimatorStateInfo.IsName(warps[HFKDLHLKIFI].animationState))
		{
			return 0f;
		}
		return warps[HFKDLHLKIFI].weightCurve.Evaluate(currentAnimatorStateInfo.normalizedTime - (float)(int)currentAnimatorStateInfo.normalizedTime);
	}
}
