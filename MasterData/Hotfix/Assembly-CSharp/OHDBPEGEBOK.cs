using CommonFrameWork;

public class OHDBPEGEBOK : BGFFHGHANBG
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
		ABADDINIMPA dataById = LKPKEOCIFAI.GFKOKHPMMJK.GetDataById(0L, ignoreEmpty: true);
		if (dataById != null)
		{
			for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
			{
				uint jACONMNICNN = dataById.BJHIGAPDGBP[i];
				AEGAOABNFFK(jACONMNICNN);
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
			uint num2 = dataById.BJHIGAPDGBP[i];
			if (HOMJKCMHFCE.LCKCNCHCODK(num2, HOMJKCMHFCE.AMIMOHLAOML.Clothes))
			{
				OOEDOMCFFAM dataById2 = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(num2);
				if (Singleton<KDNAIFILDIH>.Instance.EOACMDIDFFB(dataById2))
				{
					num += KFFABGLBALF.HFBJBFKCFMM(num2);
				}
			}
		}
		return num;
	}

	public OHDBPEGEBOK()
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

	private bool LAIDNCMCMFJ(uint JACONMNICNN)
	{
		return KFFABGLBALF.LMIAFCKKOEA(JACONMNICNN);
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
			if (HOMJKCMHFCE.LCKCNCHCODK(num, HOMJKCMHFCE.AMIMOHLAOML.Clothes))
			{
				OOEDOMCFFAM dataById2 = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(num);
				if (dataById2.PIBBACCGMAL == BCIMOPDJDME && Singleton<KDNAIFILDIH>.Instance.EOACMDIDFFB(dataById2) && LAIDNCMCMFJ(num))
				{
					return true;
				}
			}
		}
		return false;
	}

	private void AEGAOABNFFK(uint JACONMNICNN)
	{
		KFFABGLBALF.DECLHNENBEP(JACONMNICNN);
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
				AEGAOABNFFK(num);
			}
		}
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
			uint num = dataById.BJHIGAPDGBP[i];
			if (HOMJKCMHFCE.LCKCNCHCODK(num, HOMJKCMHFCE.AMIMOHLAOML.Clothes))
			{
				OOEDOMCFFAM dataById2 = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(num);
				if (Singleton<KDNAIFILDIH>.Instance.EOACMDIDFFB(dataById2) && LAIDNCMCMFJ(num))
				{
					return true;
				}
			}
		}
		return false;
	}
}
