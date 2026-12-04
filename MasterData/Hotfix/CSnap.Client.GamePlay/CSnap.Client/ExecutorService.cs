using CSnap.Core;
using CSnap.Execution;

namespace CSnap.Client;

public class ExecutorService : IService
{
	private PriorityTaskExecutor executor;

	public EServiceType ServiceType => World.GetServiceType("ExecutorService");

	public void Initialize()
	{
		executor = new PriorityTaskExecutor(5);
	}

	public void PostInitialize()
	{
	}

	public void PreShutdown()
	{
	}

	public void Shutdown()
	{
		executor.Dispose();
		executor = null;
	}

	public void Reset()
	{
	}

	public ITaskExecutor GetExecutor()
	{
		return executor;
	}
}
