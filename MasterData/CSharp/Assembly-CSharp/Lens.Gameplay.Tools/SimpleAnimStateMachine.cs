using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Tools;

public class SimpleAnimStateMachine : ScriptableObject
{
	public List<SimpleAnimState> stateTransitions = new List<SimpleAnimState>();

	public int defaultAnimIndex;
}
