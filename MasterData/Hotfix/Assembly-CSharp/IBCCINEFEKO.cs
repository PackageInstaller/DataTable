using CommonFrameWork;

public class IBCCINEFEKO : BGFFHGHANBG
{
	public LGKMAACCKOO LDDHHGFEBBI
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public void BKDPAKFIPOM()
	{
		LJNMMFJDPKA dataById = LKPKEOCIFAI.HDHCCMHHHHB.GetDataById(0L, ignoreEmpty: true);
		if (dataById != null)
		{
			for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
			{
				uint bDGGAGDOJOP = dataById.BJHIGAPDGBP[i];
				Singleton<NHMFHBPOCJF>.Instance.BKDPAKFIPOM((uint)LDDHHGFEBBI, bDGGAGDOJOP);
			}
		}
	}

	public IBCCINEFEKO()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public bool AMHBNNOJAAP(uint BCIMOPDJDME)
	{
		LJNMMFJDPKA dataById = LKPKEOCIFAI.HDHCCMHHHHB.GetDataById(0L, ignoreEmpty: true);
		if (dataById == null)
		{
			return false;
		}
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			uint num = dataById.BJHIGAPDGBP[i];
			if (LKPKEOCIFAI.CENANFMKJCH.GetDataById(num).PIBBACCGMAL == BCIMOPDJDME && Singleton<NHMFHBPOCJF>.Instance.KKPMDNNJIFE((uint)LDDHHGFEBBI, num))
			{
				return true;
			}
		}
		return false;
	}

	public bool AMHBNNOJAAP()
	{
		LJNMMFJDPKA dataById = LKPKEOCIFAI.HDHCCMHHHHB.GetDataById(0L, ignoreEmpty: true);
		if (dataById == null)
		{
			return false;
		}
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			uint iHCHOJFOAAJ = dataById.BJHIGAPDGBP[i];
			if (HOMJKCMHFCE.LCKCNCHCODK(iHCHOJFOAAJ, HOMJKCMHFCE.AMIMOHLAOML.PlayerTheme) && Singleton<NHMFHBPOCJF>.Instance.KKPMDNNJIFE((uint)LDDHHGFEBBI, iHCHOJFOAAJ))
			{
				return true;
			}
		}
		return false;
	}

	public void BKDPAKFIPOM(uint BCIMOPDJDME)
	{
		LJNMMFJDPKA dataById = LKPKEOCIFAI.HDHCCMHHHHB.GetDataById(0L, ignoreEmpty: true);
		if (dataById == null)
		{
			return;
		}
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			uint num = dataById.BJHIGAPDGBP[i];
			if (LKPKEOCIFAI.CENANFMKJCH.GetDataById(num).PIBBACCGMAL == BCIMOPDJDME)
			{
				Singleton<NHMFHBPOCJF>.Instance.BKDPAKFIPOM((uint)LDDHHGFEBBI, num);
			}
		}
	}

	public int CJNNEMJJOFE()
	{
		int num = 0;
		LJNMMFJDPKA dataById = LKPKEOCIFAI.HDHCCMHHHHB.GetDataById(0L, ignoreEmpty: true);
		if (dataById == null)
		{
			return 0;
		}
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			uint iHCHOJFOAAJ = dataById.BJHIGAPDGBP[i];
			if (Singleton<NHMFHBPOCJF>.Instance.IEMBEHPHOOG((uint)LDDHHGFEBBI, iHCHOJFOAAJ))
			{
				num++;
			}
		}
		return num;
	}
}
