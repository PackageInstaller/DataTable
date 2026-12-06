using CommonFrameWork;

public class NJGGHLIGNGM : BGFFHGHANBG
{
	public LGKMAACCKOO LDDHHGFEBBI
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public bool AMHBNNOJAAP(uint BCIMOPDJDME)
	{
		ABADDINIMPA dataById = LKPKEOCIFAI.GFKOKHPMMJK.GetDataById(0L, ignoreEmpty: true);
		if (dataById == null)
		{
			return false;
		}
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			uint num = dataById.BJHIGAPDGBP[i];
			if (HOMJKCMHFCE.LCKCNCHCODK(num, HOMJKCMHFCE.AMIMOHLAOML.Clothes) && LKPKEOCIFAI.CJPJOENAHLN.GetDataById(num).PIBBACCGMAL == BCIMOPDJDME && Singleton<NHMFHBPOCJF>.Instance.KKPMDNNJIFE((uint)LDDHHGFEBBI, num))
			{
				return true;
			}
		}
		return false;
	}

	public void BKDPAKFIPOM(uint BCIMOPDJDME)
	{
		ABADDINIMPA dataById = LKPKEOCIFAI.GFKOKHPMMJK.GetDataById(0L, ignoreEmpty: true);
		if (dataById == null)
		{
			return;
		}
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			uint num = dataById.BJHIGAPDGBP[i];
			if (LKPKEOCIFAI.CJPJOENAHLN.GetDataById(num).PIBBACCGMAL == BCIMOPDJDME)
			{
				Singleton<NHMFHBPOCJF>.Instance.BKDPAKFIPOM((uint)LDDHHGFEBBI, num);
			}
		}
	}

	public NJGGHLIGNGM()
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

	public void BKDPAKFIPOM()
	{
		ABADDINIMPA dataById = LKPKEOCIFAI.GFKOKHPMMJK.GetDataById(0L, ignoreEmpty: true);
		if (dataById != null)
		{
			for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
			{
				uint bDGGAGDOJOP = dataById.BJHIGAPDGBP[i];
				Singleton<NHMFHBPOCJF>.Instance.BKDPAKFIPOM((uint)LDDHHGFEBBI, bDGGAGDOJOP);
			}
		}
	}

	public int CJNNEMJJOFE()
	{
		int num = 0;
		ABADDINIMPA dataById = LKPKEOCIFAI.GFKOKHPMMJK.GetDataById(0L, ignoreEmpty: true);
		if (dataById == null)
		{
			return 0;
		}
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			uint iHCHOJFOAAJ = dataById.BJHIGAPDGBP[i];
			if (HOMJKCMHFCE.LCKCNCHCODK(iHCHOJFOAAJ, HOMJKCMHFCE.AMIMOHLAOML.Clothes) && Singleton<NHMFHBPOCJF>.Instance.IEMBEHPHOOG(13u, iHCHOJFOAAJ))
			{
				num++;
			}
		}
		return num;
	}

	public bool AMHBNNOJAAP()
	{
		ABADDINIMPA dataById = LKPKEOCIFAI.GFKOKHPMMJK.GetDataById(0L, ignoreEmpty: true);
		if (dataById == null)
		{
			return false;
		}
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			uint iHCHOJFOAAJ = dataById.BJHIGAPDGBP[i];
			if (HOMJKCMHFCE.LCKCNCHCODK(iHCHOJFOAAJ, HOMJKCMHFCE.AMIMOHLAOML.Clothes) && Singleton<NHMFHBPOCJF>.Instance.KKPMDNNJIFE((uint)LDDHHGFEBBI, iHCHOJFOAAJ))
			{
				return true;
			}
		}
		return false;
	}
}
