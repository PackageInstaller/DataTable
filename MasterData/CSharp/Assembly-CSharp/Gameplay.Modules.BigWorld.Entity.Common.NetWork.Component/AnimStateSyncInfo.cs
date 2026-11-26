using UnityEngine;

namespace Gameplay.Modules.BigWorld.Entity.Common.NetWork.Component;

public class AnimStateSyncInfo
{
	public bool dirty;

	public int layerIndex;

	public int stateHash;

	public float normalizedTime;

	public void PopulateParam(AnimatorStateInfo state, Animator animator)
	{
		if (state.fullPathHash != stateHash || state.normalizedTime < normalizedTime)
		{
			dirty = true;
		}
		stateHash = state.fullPathHash;
		normalizedTime = state.normalizedTime;
	}
}
