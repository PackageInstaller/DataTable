using CommonFrameWork;

public abstract class HAJGEHLNKAL : ALGKEBNCLDD
{
	private KOOODOBOGBA CCFFKDBHDBJ;

	private bool ILKBJOILFNA;

	private bool FEKGKFDGHOF;

	private static bool DBEGGCJOPGO()
	{
		if (!ANONFFFAHIH.IJPHMELIOHJ)
		{
			return AJHJGMHOCLB();
		}
		return true;
	}

	protected HAJGEHLNKAL()
	{
		//IL_0007: Expected I4, but got I8
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		switch ((uint)checked((ulong)/*Error near IL_0003: Stack underflow*/))
		{
		default:
			/*Error: End of method reached without returning.*/;
		}
	}

	protected abstract void ODEJAAHFHKE();

	public sealed override void IFEOEGOLKAI()
	{
		if (ILKBJOILFNA && !LFCDCINBILJ)
		{
			ONGDECDBKFI();
		}
	}

	private void CAJFKAMDPCN()
	{
		CCFFKDBHDBJ?.LNOMMMCBCOC(this);
		CCFFKDBHDBJ = null;
	}

	protected sealed override bool JKOMDOGENKB()
	{
		if (!ILKBJOILFNA)
		{
			if (DBEGGCJOPGO())
			{
				return false;
			}
			CCFFKDBHDBJ = Singleton<KOOODOBOGBA>.Instance;
			if (CCFFKDBHDBJ == null || !CCFFKDBHDBJ.MKLGPNLMJHP(this))
			{
				return false;
			}
			ILKBJOILFNA = true;
			ODEJAAHFHKE();
			if (LFCDCINBILJ)
			{
				return false;
			}
		}
		ONGDECDBKFI();
		if (!LFCDCINBILJ)
		{
			return !FEKGKFDGHOF;
		}
		return false;
	}

	protected virtual void MPGFDBCMBLJ()
	{
	}

	private static bool AJHJGMHOCLB()
	{
		KOOODOBOGBA kOOODOBOGBA = Singleton<KOOODOBOGBA>.Instance;
		if (kOOODOBOGBA != null && !kOOODOBOGBA.NKLIIDBBFEL(KOOODOBOGBA.OFPKOLFGBEM.Default).IDLOKGAFPPL && !kOOODOBOGBA.NKLIIDBBFEL(KOOODOBOGBA.OFPKOLFGBEM.BattleUI).IDLOKGAFPPL && kOOODOBOGBA.AHNACJKKOOC<BAJELJENAFD>(LODPNJFOIBN.UIESSettingPanel) == null)
		{
			return kOOODOBOGBA.AHNACJKKOOC<JDOEBBAABDG>(LODPNJFOIBN.UIESPlayerDetailsPanel) != null;
		}
		return true;
	}

	protected sealed override void GMCLLBHDDGA()
	{
		CAJFKAMDPCN();
	}

	private void ONGDECDBKFI()
	{
		if (CCFFKDBHDBJ == null || !CCFFKDBHDBJ.LDJCJHEACEO(this))
		{
			CMDIPCEEPHO();
			return;
		}
		bool flag = AJHJGMHOCLB();
		bool flag2 = ANONFFFAHIH.IJPHMELIOHJ | flag;
		CCFFKDBHDBJ.BOOABMPEHEN(this, flag2, flag);
		if (FEKGKFDGHOF != flag2)
		{
			FEKGKFDGHOF = flag2;
			LAOGMPLPLEC(flag2);
		}
	}

	protected sealed override void PGOBNPCMNHA()
	{
		try
		{
			DFPGILOPPML();
		}
		finally
		{
			CAJFKAMDPCN();
		}
	}

	protected virtual void DFPGILOPPML()
	{
	}

	protected sealed override void KKBFJJFBNAC()
	{
		try
		{
			MPGFDBCMBLJ();
		}
		finally
		{
			CAJFKAMDPCN();
		}
	}

	protected void HPKDOJHDLHP(float MKLGCENPBKL)
	{
		CCFFKDBHDBJ?.FEICKKOMCGA(this, KBDCMMNGLFB: false, MKLGCENPBKL);
	}

	protected void FBGJNCPPHDF(float MKLGCENPBKL)
	{
		CCFFKDBHDBJ?.FEICKKOMCGA(this, KBDCMMNGLFB: true, MKLGCENPBKL);
	}

	protected virtual void LAOGMPLPLEC(bool LFPOKKAEMHH)
	{
	}
}
