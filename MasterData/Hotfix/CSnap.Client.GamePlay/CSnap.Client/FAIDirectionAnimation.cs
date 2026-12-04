using System;
using UnityEngine;

namespace CSnap.Client;

[Serializable]
public struct FAIDirectionAnimation
{
	public EHitDirection Direction;

	public AnimationClip Clip;
}
