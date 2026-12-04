using System;
using CustomGamePlay;
using UnityEngine;

namespace CSnap.Client;

[Serializable]
public struct BodyPartHitAnim
{
	public EFireColliderHardness hardness;

	public AnimationClip Clip;

	public AvatarMask HitAvatarMask;
}
