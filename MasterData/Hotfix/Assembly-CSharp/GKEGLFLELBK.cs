using CommonFrameWork;
using UnityEngine;

public class GKEGLFLELBK
{
	private uint FFEKBIMOLKK;

	private uint NAIOFBIHNHJ;

	public uint BJHIGAPDGBP => FFEKBIMOLKK;

	public void OFLOFCKFJDM(ALDBIFAFCBA GLJCEGGBFHC)
	{
		if (GLJCEGGBFHC != null)
		{
			FFEKBIMOLKK = GLJCEGGBFHC.BJHIGAPDGBP;
			NAIOFBIHNHJ = GLJCEGGBFHC.DNKINNAGKKE;
		}
	}

	public bool AFFJPPPMDLD()
	{
		if (Singleton<MHJIIPMGNOD>.Instance.ACOMAGONNML == FFEKBIMOLKK)
		{
			return NAIOFBIHNHJ != 0;
		}
		return false;
	}

	public GKEGLFLELBK(uint IHCHOJFOAAJ = 0u)
	{
		FFEKBIMOLKK = IHCHOJFOAAJ;
	}

	public Sprite HAFOHHCEFDG()
	{
		ILFGMIDOFMI iLFGMIDOFMI = null;
		for (int i = 0; i < LKPKEOCIFAI.CLDMPGPPDGO.Count; i++)
		{
			ILFGMIDOFMI dataByIndex = LKPKEOCIFAI.CLDMPGPPDGO.GetDataByIndex(i);
			if (dataByIndex != null && NAIOFBIHNHJ >= dataByIndex.HBFIKJJPAHL && (iLFGMIDOFMI == null || iLFGMIDOFMI.HBFIKJJPAHL < dataByIndex.HBFIKJJPAHL))
			{
				iLFGMIDOFMI = dataByIndex;
			}
		}
		if (iLFGMIDOFMI == null)
		{
			return null;
		}
		return APCFNMEIDEM.OOIALDOLBOF(iLFGMIDOFMI.OHJFIOCNMOI);
	}

	public string NHCKKABBGNA()
	{
		return NAIOFBIHNHJ.ToString();
	}
}
