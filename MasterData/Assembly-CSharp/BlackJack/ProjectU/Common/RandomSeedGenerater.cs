using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public static class RandomSeedGenerater
{
	private static ThreadSaftyRandom _0024Yx = new ThreadSaftyRandom();

	public static int _0024Sdb()
	{
		return _0024Yx.Next();
	}
}
