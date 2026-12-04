using System.Collections;

namespace CSnap.Execution;

public interface ICoroutineExecutor
{
	void RunOnCoroutineNoReturn(IEnumerator routine);
}
