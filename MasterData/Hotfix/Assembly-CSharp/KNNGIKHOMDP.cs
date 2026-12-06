using System.Diagnostics;

public readonly struct KNNGIKHOMDP(FEBAGDKOGAO FCDKIJEAMOF)
{
	private readonly FEBAGDKOGAO MJLBHOOMBGH = FCDKIJEAMOF;

	private readonly long PBHPJDHCBAE = ((FCDKIJEAMOF != null && FCDKIJEAMOF.JEKKLONAJKK) ? Stopwatch.GetTimestamp() : 0);

	public long IEPLCOCKION
	{
		get
		{
			if (PBHPJDHCBAE == 0L)
			{
				return 0L;
			}
			return Stopwatch.GetTimestamp() - PBHPJDHCBAE;
		}
	}

	public void OFCHJEBIIKP(OCCKGIHAAML PADGDNLDBBF)
	{
		if (PBHPJDHCBAE != 0L)
		{
			MJLBHOOMBGH.EPNLFHJKAGP(PADGDNLDBBF, IEPLCOCKION);
		}
	}

	public void FDHMAAJLGKP(int JFDBEBMJNEE, object HLIPHBIPNJE)
	{
		if (PBHPJDHCBAE != 0L)
		{
			MJLBHOOMBGH.HOJIKGOOADA(JFDBEBMJNEE, HLIPHBIPNJE, IEPLCOCKION);
		}
	}
}
