using System.Collections;

namespace CSnap.Client;

internal class CoTimerData : ITimerData
{
	public IEnumerator routine;

	public CoTimerData()
	{
		type = ETimerType.Coroutine;
	}
}
