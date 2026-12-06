using CommonFrameWork;

public class CIPMGGDPDJC : BGFFHGHANBG
{
	public LGKMAACCKOO LDDHHGFEBBI => LGKMAACCKOO.WeaponModSkin;

	public void BKDPAKFIPOM()
	{
		OFEDHHJOAPA dataById = LKPKEOCIFAI.EOMILOJNPLK.GetDataById(0L, ignoreEmpty: true);
		if (dataById != null)
		{
			for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
			{
				uint bDGGAGDOJOP = dataById.BJHIGAPDGBP[i];
				Singleton<NHMFHBPOCJF>.Instance.BKDPAKFIPOM((uint)LDDHHGFEBBI, bDGGAGDOJOP);
			}
		}
	}

	public bool AMHBNNOJAAP()
	{
		OFEDHHJOAPA dataById = LKPKEOCIFAI.EOMILOJNPLK.GetDataById(0L, ignoreEmpty: true);
		if (dataById == null)
		{
			return false;
		}
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			uint iHCHOJFOAAJ = dataById.BJHIGAPDGBP[i];
			if (HOMJKCMHFCE.LCKCNCHCODK(iHCHOJFOAAJ, HOMJKCMHFCE.AMIMOHLAOML.WeaponModSkin) && Singleton<NHMFHBPOCJF>.Instance.KKPMDNNJIFE((uint)LDDHHGFEBBI, iHCHOJFOAAJ))
			{
				return true;
			}
		}
		return false;
	}

	public CIPMGGDPDJC()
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
		OFEDHHJOAPA dataById = LKPKEOCIFAI.EOMILOJNPLK.GetDataById(0L, ignoreEmpty: true);
		if (dataById == null)
		{
			return 0;
		}
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			uint iHCHOJFOAAJ = dataById.BJHIGAPDGBP[i];
			if (HOMJKCMHFCE.LCKCNCHCODK(iHCHOJFOAAJ, HOMJKCMHFCE.AMIMOHLAOML.WeaponModSkin) && Singleton<NHMFHBPOCJF>.Instance.IEMBEHPHOOG((uint)LDDHHGFEBBI, iHCHOJFOAAJ))
			{
				num++;
			}
		}
		return num;
	}

	public bool AMHBNNOJAAP(uint BCIMOPDJDME)
	{
		OFEDHHJOAPA dataById = LKPKEOCIFAI.EOMILOJNPLK.GetDataById(0L, ignoreEmpty: true);
		if (dataById == null)
		{
			return false;
		}
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			uint num = dataById.BJHIGAPDGBP[i];
			if (HOMJKCMHFCE.LCKCNCHCODK(num, HOMJKCMHFCE.AMIMOHLAOML.WeaponModSkin) && LKPKEOCIFAI.CIIMGBJJPDD.GetDataById(num).PIBBACCGMAL == BCIMOPDJDME && Singleton<NHMFHBPOCJF>.Instance.KKPMDNNJIFE((uint)LDDHHGFEBBI, num))
			{
				return true;
			}
		}
		return false;
	}

	public void BKDPAKFIPOM(uint BCIMOPDJDME)
	{
		OFEDHHJOAPA dataById = LKPKEOCIFAI.EOMILOJNPLK.GetDataById(0L, ignoreEmpty: true);
		if (dataById == null)
		{
			return;
		}
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			uint num = dataById.BJHIGAPDGBP[i];
			if (LKPKEOCIFAI.CIIMGBJJPDD.GetDataById(num).PIBBACCGMAL == BCIMOPDJDME)
			{
				Singleton<NHMFHBPOCJF>.Instance.BKDPAKFIPOM((uint)LDDHHGFEBBI, num);
			}
		}
	}
}
