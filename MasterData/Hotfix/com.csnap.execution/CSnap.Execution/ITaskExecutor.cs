namespace CSnap.Execution;

public interface ITaskExecutor
{
	void Release(TaskOperationHandle handle);

	void RegisterForDeferredCallback(ITaskOperation task, bool incrementReferenceCount = true);

	TaskOperationHandle<TObject> StartOperation<TObject>(TaskOperationBase<TObject> operation);

	TaskOperationHandle<uint> StartSpawnTaskOperation(int priority);

	TaskOperationHandle<uint> StartNextFrameSpawnTaskOperation(int priority);

	void ReleaseSpawnTaskOperation(TaskOperationHandle handle);

	TaskOperationHandle StartOperation(ITaskOperation operation);
}
