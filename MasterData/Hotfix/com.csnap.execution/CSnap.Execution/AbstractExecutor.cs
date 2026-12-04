namespace CSnap.Execution;

public abstract class AbstractExecutor
{
	static AbstractExecutor()
	{
		Executors.Create();
	}
}
