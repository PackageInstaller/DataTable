using CommonFrameWork;

public class KKPPHIHDPIK : BGFFHGHANBG
{
	public LGKMAACCKOO LDDHHGFEBBI => LGKMAACCKOO.PlayerAvatar;

	public bool AMHBNNOJAAP()
	{
		OEANNKAKMHO dataById = LKPKEOCIFAI.OIOJOOKKKLF.GetDataById(0L, ignoreEmpty: true);
		if (dataById == null)
		{
			return false;
		}
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			uint iHCHOJFOAAJ = dataById.BJHIGAPDGBP[i];
			if (HOMJKCMHFCE.LCKCNCHCODK(iHCHOJFOAAJ, HOMJKCMHFCE.AMIMOHLAOML.PlayerAvatarHead) && Singleton<NHMFHBPOCJF>.Instance.KKPMDNNJIFE((uint)LDDHHGFEBBI, iHCHOJFOAAJ))
			{
				return true;
			}
		}
		return false;
	}

	public void BKDPAKFIPOM(uint BCIMOPDJDME)
	{
		OEANNKAKMHO dataById = LKPKEOCIFAI.OIOJOOKKKLF.GetDataById(0L, ignoreEmpty: true);
		if (dataById == null)
		{
			return;
		}
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			uint num = dataById.BJHIGAPDGBP[i];
			if (LKPKEOCIFAI.DEHLHNGNLDD.GetDataById(num).PIBBACCGMAL == BCIMOPDJDME)
			{
				Singleton<NHMFHBPOCJF>.Instance.BKDPAKFIPOM((uint)LDDHHGFEBBI, num);
			}
		}
	}

	public bool AMHBNNOJAAP(uint BCIMOPDJDME)
	{
		OEANNKAKMHO dataById = LKPKEOCIFAI.OIOJOOKKKLF.GetDataById(0L, ignoreEmpty: true);
		if (dataById == null)
		{
			return false;
		}
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			uint num = dataById.BJHIGAPDGBP[i];
			if (HOMJKCMHFCE.LCKCNCHCODK(num, HOMJKCMHFCE.AMIMOHLAOML.PlayerAvatarHead) && LKPKEOCIFAI.DEHLHNGNLDD.GetDataById(num).PIBBACCGMAL == BCIMOPDJDME && Singleton<NHMFHBPOCJF>.Instance.KKPMDNNJIFE((uint)LDDHHGFEBBI, num))
			{
				return true;
			}
		}
		return false;
	}

	public KKPPHIHDPIK()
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

	public int CJNNEMJJOFE()
	{
		int num = 0;
		OEANNKAKMHO dataById = LKPKEOCIFAI.OIOJOOKKKLF.GetDataById(0L, ignoreEmpty: true);
		if (dataById == null)
		{
			return 0;
		}
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			uint iHCHOJFOAAJ = dataById.BJHIGAPDGBP[i];
			if (HOMJKCMHFCE.LCKCNCHCODK(iHCHOJFOAAJ, HOMJKCMHFCE.AMIMOHLAOML.PlayerAvatarHead) && Singleton<NHMFHBPOCJF>.Instance.IEMBEHPHOOG((uint)LDDHHGFEBBI, iHCHOJFOAAJ))
			{
				num++;
			}
		}
		return num;
	}

	public void BKDPAKFIPOM()
	{
		OEANNKAKMHO dataById = LKPKEOCIFAI.OIOJOOKKKLF.GetDataById(0L, ignoreEmpty: true);
		if (dataById != null)
		{
			for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
			{
				uint bDGGAGDOJOP = dataById.BJHIGAPDGBP[i];
				Singleton<NHMFHBPOCJF>.Instance.BKDPAKFIPOM((uint)LDDHHGFEBBI, bDGGAGDOJOP);
			}
		}
	}
}
