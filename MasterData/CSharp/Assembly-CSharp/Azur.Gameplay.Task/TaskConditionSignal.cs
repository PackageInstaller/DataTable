using UnityEngine;

namespace Azur.Gameplay.Task;

public enum TaskConditionSignal
{
	[InspectorName("行为树通用信号")]
	CommonBehaviourTree,
	[InspectorName("行为树通用信号(失败)")]
	CommonBehaviourTreeFailure
}
