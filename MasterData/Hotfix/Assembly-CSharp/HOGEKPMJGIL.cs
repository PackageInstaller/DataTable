using System;

public class HOGEKPMJGIL
{
	public static int JPDLFBJPCOJ = 0;

	public static bool IKLIJPHIEPC = false;

	public static bool NMPDCMNCMIL = false;

	public static float MKLPOPNAMJF = 600f;

	public static float IEJFMKKACPF = 0f;

	public static long PIEJPJLFJPH = 0L;

	public static void PEFPIKNIMCM()
	{
		JPDLFBJPCOJ = 0;
		MKLPOPNAMJF = 600f;
		IEJFMKKACPF = 0f;
	}

	public HOGEKPMJGIL()
	{
		NMPDCMNCMIL = true;
		IKLIJPHIEPC = true;
		PIEJPJLFJPH = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
	}

	~HOGEKPMJGIL()
	{
		NMPDCMNCMIL = false;
		if (IKLIJPHIEPC)
		{
			long num = DateTimeOffset.UtcNow.ToUnixTimeSeconds() - PIEJPJLFJPH;
			if ((float)num > IEJFMKKACPF)
			{
				IEJFMKKACPF = num;
			}
			if ((float)num < MKLPOPNAMJF)
			{
				MKLPOPNAMJF = num;
			}
			new HOGEKPMJGIL();
			JPDLFBJPCOJ++;
		}
	}
}
