using UnityEngine;

public class HEPGNBJCPGC
{
	private uint FFEKBIMOLKK;

	private int NAIOFBIHNHJ;

	public uint BJHIGAPDGBP => FFEKBIMOLKK;

	public HEPGNBJCPGC(uint IHCHOJFOAAJ = 0u)
	{
		FFEKBIMOLKK = IHCHOJFOAAJ;
	}

	public string NFOHNMBCPAM()
	{
		AEGAPKJHEHC dataById = LKPKEOCIFAI.JNFGLGOINLH.GetDataById(FFEKBIMOLKK);
		if (dataById == null)
		{
			return "-";
		}
		return dataById.LOFOELMBDBM.EFBNCCHMFCE;
	}

	public void OFLOFCKFJDM(ALDBIFAFCBA GLJCEGGBFHC)
	{
		if (GLJCEGGBFHC != null)
		{
			FFEKBIMOLKK = GLJCEGGBFHC.BJHIGAPDGBP;
			NAIOFBIHNHJ = (int)GLJCEGGBFHC.DNKINNAGKKE;
		}
	}

	public Sprite HAFOHHCEFDG()
	{
		AEGAPKJHEHC dataById = LKPKEOCIFAI.JNFGLGOINLH.GetDataById(FFEKBIMOLKK);
		if (dataById == null)
		{
			return null;
		}
		return KFFABGLBALF.KCFNBLCBGAG(dataById.CPOBCKGEGEK, NAIOFBIHNHJ);
	}

	public void HEFNMPNECFI(int IMBDBDFDNLH)
	{
		NAIOFBIHNHJ = IMBDBDFDNLH;
	}
}
