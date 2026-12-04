using System.Collections;

namespace CSnap.Execution;

public class CoroutineExecutor : AbstractExecutor, ICoroutineExecutor
{
	public virtual void RunOnCoroutineNoReturn(IEnumerator routine)
	{
		Executors.RunOnCoroutineNoReturn(routine);
	}
}
