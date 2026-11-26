using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public abstract class FsmBaseStateData : FsmBaseData
{
	public Vector2 position;

	public List<long> transitionIds;

	public abstract string stateName { get; }

	public bool MatchState(long id)
	{
		return base.id == id;
	}

	public void DeleteTransitions(NewFsmConfig fsmConfig)
	{
		for (int num = fsmConfig.transitions.Count - 1; num >= 0; num--)
		{
			FsmTransitionData fsmTransitionData = fsmConfig.transitions.get_Item(num);
			if (fsmTransitionData.fromStateId == id || fsmTransitionData.toStateId == id)
			{
				fsmTransitionData.Delete(fsmConfig);
			}
		}
	}
}
