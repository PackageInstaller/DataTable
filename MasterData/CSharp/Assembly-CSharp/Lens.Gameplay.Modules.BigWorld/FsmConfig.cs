using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class FsmConfig : ScriptableObject
{
	public EFsmStateType deaultState;

	public List<FsmStateData2> allFsmStates;

	public List<GlobalParameter2> globalParameters;

	public FsmStateData2 anyState = new FsmStateData2
	{
		position = Vector2.zero,
		stateType = EFsmStateType.Any,
		transitionsConfig = new List<FsmTransitionConfig2>()
	};
}
