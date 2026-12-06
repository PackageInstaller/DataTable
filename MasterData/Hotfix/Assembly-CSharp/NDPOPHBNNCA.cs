using System;

public sealed class NDPOPHBNNCA : OGCPIJPJHII
{
	private EDDBFAJMELK AGJGCDIDOIH;

	public bool FECCJGGOLLC
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public bool PLBOBPNMIIK
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public EDDBFAJMELK BFNMHCFDELN => AGJGCDIDOIH;

	public void BNMIMODLHDJ()
	{
		AGJGCDIDOIH = EDDBFAJMELK.Idle;
	}

	public void OKLKJLAPMGP(float MDIJHOFAPFM)
	{
	}

	public NDPOPHBNNCA()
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

	public bool FJCKNDEFDKB(PMIHJNFOGCN LBAGFFMFJLC, CNDEPAJMCDE FJOHFBDLKDH)
	{
		if (!(FJOHFBDLKDH is HHBGEIENECM { KGFHPBMADND: not 0u } hHBGEIENECM))
		{
			AGJGCDIDOIH = EDDBFAJMELK.Failed;
			return false;
		}
		try
		{
			CGBMGEDJEOK.GIHGGCIHBLK((int)hHBGEIENECM.KGFHPBMADND);
		}
		catch (Exception arg)
		{
			ICGIBJMKKJL.HCACLDKOOCC(string.Format("{0} audio play failed id={1} err={2}", "[DarKovGuide]", hHBGEIENECM.KGFHPBMADND, arg));
		}
		AGJGCDIDOIH = EDDBFAJMELK.Finished;
		return true;
	}
}
