using System;

public static class GCBNKCKOCJG
{
	private static Random JBKOHIBGBDA = new Random();

	[ThreadStatic]
	private static Random JMKDLLIKGGE;

	public static int MCHDLFOLIFB(int AHODKMPDNEP, int HIDMHKCBMGC)
	{
		Random random = JMKDLLIKGGE;
		if (random == null)
		{
			int seed;
			lock (JBKOHIBGBDA)
			{
				seed = JBKOHIBGBDA.Next(AHODKMPDNEP, HIDMHKCBMGC);
			}
			random = (JMKDLLIKGGE = new Random(seed));
		}
		return random.Next(AHODKMPDNEP, HIDMHKCBMGC);
	}
}
