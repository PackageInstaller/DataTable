using System.Collections.Generic;
using System.Linq;

public static class ELIDDOHNLBO
{
	public static int HDKGEEBGIKJ(this CNDLNOCNNAM DMLAAAJAFLL, int JFDBEBMJNEE)
	{
		if (DMLAAAJAFLL == null)
		{
			return 0;
		}
		if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= DMLAAAJAFLL.AIBAJAILNNK.Count)
		{
			return 0;
		}
		return DMLAAAJAFLL.AIBAJAILNNK[JFDBEBMJNEE];
	}

	public static List<List<uint>> LMNFHLNBNOA(this CNDLNOCNNAM DMLAAAJAFLL)
	{
		return DMLAAAJAFLL?.MKJLELJJMIJ.Split(';').Select((string group) => group.Split(',').Select(uint.Parse).ToList()).ToList();
	}

	public static int JDOEPCMODIE(this CNDLNOCNNAM DMLAAAJAFLL)
	{
		return DMLAAAJAFLL?.AIBAJAILNNK.Count ?? 0;
	}
}
