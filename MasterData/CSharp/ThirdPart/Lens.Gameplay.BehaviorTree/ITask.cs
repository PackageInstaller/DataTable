using System.Collections.Generic;

namespace Lens.Gameplay.BehaviorTree;

public interface ITask
{
	int id { get; set; }

	int parentIndex { get; set; }

	int childIndex { get; set; }

	List<ITask> children { get; set; }

	ETaskType taskType { get; set; }

	ETaskResult lastResult { get; set; }

	float lastExecuteTime { get; set; }

	bool isReevaluating { get; set; }

	bool isDisabled { get; set; }

	bool lastReevaluateResult { get; set; }

	float lastReevaluateTime { get; set; }

	int[] abortableSiblings { get; set; }

	string lastExecuteReason { get; set; }

	ETaskResult Execute(ETaskResult childResult);

	void OnEnter();

	void OnFinish();
}
