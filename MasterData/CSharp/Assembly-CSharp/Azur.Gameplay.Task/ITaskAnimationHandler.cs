using System.Collections.Generic;
using UnityEngine;

namespace Azur.Gameplay.Task;

public interface ITaskAnimationHandler
{
	List<Animation> GetOldAnimations(Dictionary<int, TaskTargetChangeType> index2TaskDetailState, TaskAnimType type);

	(List<Animation>, int refreshNodeId) GetNewAnimations(int taskId, int nodeId, TaskAnimType type, TaskAnimState state, TaskChangeStateType changeState);

	void RegisterAnimEvent();

	void UnregisterAnimEvent();

	void OnAnimationEnd(int taskId, int nodeId, int taskTraceChangeType, TaskChangeStateType taskChangeReason);
}
