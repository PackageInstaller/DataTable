using System;
using System.Collections;

namespace CSnap.Execution;

public interface ITaskOperation
{
	Type ResultType { get; }

	int Version { get; }

	int ReferenceCount { get; }

	int Priority { get; set; }

	TaskOperationStatus Status { get; }

	bool IsDone { get; }

	bool IsRunning { get; }

	long StartTime { get; }

	Action<ITaskOperation> OnDestroy { set; }

	TaskOperationHandle Handle { get; }

	event Action<TaskOperationHandle> CompletedTypeless;

	event Action<TaskOperationHandle> Destroyed;

	object GetResultAsObject();

	void DecrementReferenceCount();

	void IncrementReferenceCount();

	void InvokeCompletionEvent();

	IEnumerator Start(ITaskExecutor taskExecutor);
}
