using System.Threading;

namespace CSnap.Client;

public static class IdFactory
{
	private static long _gameUniqueId;

	public static long GetId()
	{
		return Interlocked.Increment(ref _gameUniqueId);
	}

	public static void Reset()
	{
		Interlocked.Exchange(ref _gameUniqueId, 0L);
	}
}
