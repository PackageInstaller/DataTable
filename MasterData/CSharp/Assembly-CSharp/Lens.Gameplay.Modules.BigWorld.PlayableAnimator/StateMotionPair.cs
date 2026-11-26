using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

[Serializable]
public struct StateMotionPair
{
	[SerializeReference]
	public State state;

	[SerializeReference]
	public Motion motion;
}
