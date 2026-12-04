using System;
using Animancer;
using UnityEngine;

namespace CSnap.Client;

[Serializable]
public struct FChaAnim
{
	public MotionTransition Idle;

	public MotionTransition Resurrected;

	public MotionTransition ResurrectOthers;

	public MotionTransition Rotate_Idle_AC;

	public MotionTransition Rotate_Idle_C;

	public MotionTransition Repel;

	public AvatarMask UpperBodyMask;

	public AvatarMask CharacterSpecificMask;

	public MotionTransition CharacterSpecificAnim;
}
