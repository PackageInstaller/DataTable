using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public static class RandomSeedGenerater
{
	private static ThreadSaftyRandom _0024BX = new ThreadSaftyRandom();

	public static int _0024udb()
	{
		return _0024BX.Next();
	}
}
