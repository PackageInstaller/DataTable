using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public static class RandomSeedGenerater
{
	private static ThreadSaftyRandom _0024sX = new ThreadSaftyRandom();

	public static int _0024ZDb()
	{
		return _0024sX.Next();
	}
}
