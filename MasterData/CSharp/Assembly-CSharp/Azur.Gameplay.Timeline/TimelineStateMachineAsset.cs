using System.Collections.Generic;
using UnityEngine;

namespace Azur.Gameplay.Timeline;

[CreateAssetMenu(fileName = "timeline_xxx_stateMachine", menuName = "ScriptableObjects/Timeline状态机")]
public class TimelineStateMachineAsset : ScriptableObject
{
	public List<StateNode> states = new List<StateNode>();

	public List<StateTransition> transitions = new List<StateTransition>();
}
