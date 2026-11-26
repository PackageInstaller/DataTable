using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

[Serializable]
public class OverrideClipMotion
{
	public int overrideTypeId;

	[SerializeReference]
	public ClipMotion clipMotion;

	public OverrideClipMotion DeepCopy()
	{
		return new OverrideClipMotion
		{
			overrideTypeId = overrideTypeId,
			clipMotion = (clipMotion.DeepCopy() as ClipMotion)
		};
	}
}
