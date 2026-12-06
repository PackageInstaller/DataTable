public sealed class DCBOCLOCDBN : LFOEDDOIEMJ
{
	public override MLOPDAPGEGH HPJHGCMDJAB
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public override bool NCKFOIBOKLB()
	{
		if (BHHGAOODPKH is DFMMBGHJKFD { DEKFDKHELHK: not false } dFMMBGHJKFD)
		{
			return dFMMBGHJKFD.DCNKAJGLJLD == LONBJIKEBEF.Recovery;
		}
		return false;
	}

	public override bool LHKKAPHGOKF()
	{
		if (BHHGAOODPKH is DFMMBGHJKFD dFMMBGHJKFD)
		{
			return dFMMBGHJKFD.DCNKAJGLJLD == LONBJIKEBEF.Throwed;
		}
		return false;
	}

	public override bool DEOLKPJOOIJ()
	{
		bool result = EPDFEHMNOPF();
		EDNJHOJNBKL();
		ONJGFLAHJLG("DoThrow");
		return result;
	}

	public override bool JMPMDLNJKKJ()
	{
		return ACJPPFCEAOC();
	}

	public override bool FIBNHIMCNMD(MLOPDAPGEGH IDKBMJHFLLJ)
	{
		return IDKBMJHFLLJ == MLOPDAPGEGH.KnockBack;
	}

	public override bool DEOLKPJOOIJ(CINLKLCKIKM MOCNOCHBIGD)
	{
		DFMMBGHJKFD dFMMBGHJKFD = BHHGAOODPKH as DFMMBGHJKFD;
		if ((MOCNOCHBIGD == CINLKLCKIKM.CancelByX || MOCNOCHBIGD == CINLKLCKIKM.UiOverlay) && dFMMBGHJKFD != null && dFMMBGHJKFD.DEKFDKHELHK)
		{
			if (dFMMBGHJKFD.DCNKAJGLJLD == LONBJIKEBEF.Recovery)
			{
				return false;
			}
			if ((dFMMBGHJKFD.DCNKAJGLJLD == LONBJIKEBEF.Raise || dFMMBGHJKFD.DCNKAJGLJLD == LONBJIKEBEF.Loop) && !dFMMBGHJKFD.CIFAKKBINOA() && GIHKAGKCKEL.IANCPPGHFHE?.NFEMJMOJIEP is MCANLJOHDIM)
			{
				default(JFKKIDAJIKA).ANAKHIOHHFB(GIHKAGKCKEL);
				return true;
			}
		}
		return DEOLKPJOOIJ();
	}
}
