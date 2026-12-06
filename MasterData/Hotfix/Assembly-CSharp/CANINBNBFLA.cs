using System;

internal sealed class CANINBNBFLA : OHMDKCICNIA
{
	private FPLOPKOCIAO HBHMCIHCKDE;

	public event Action<NOIBENINIII, bool, bool, bool> NOKNMGNJMMO;

	public event Action<NOIBENINIII, bool> GGLOJMNIBJJ;

	public CANINBNBFLA()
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

	public void FKBEHNIDJED()
	{
		if (HBHMCIHCKDE != null)
		{
			HBHMCIHCKDE.NLMEFONGDNL.MODICEEOPPK(OCNJHFNPKGA);
			HBHMCIHCKDE.EOAOPMLFHLD.MODICEEOPPK(EOAOPMLFHLD);
			HBHMCIHCKDE = null;
		}
	}

	public void OKLKJLAPMGP()
	{
		FPLOPKOCIAO fPLOPKOCIAO = DMAIBPDOCDD.NCNAIGCOEIB?.GFNAAIIAOCK?.AGKLHECLKBL?.ENGDCHEGLNE;
		if (HBHMCIHCKDE != fPLOPKOCIAO)
		{
			if (HBHMCIHCKDE != null)
			{
				HBHMCIHCKDE.NLMEFONGDNL.MODICEEOPPK(OCNJHFNPKGA);
				HBHMCIHCKDE.EOAOPMLFHLD.MODICEEOPPK(EOAOPMLFHLD);
			}
			HBHMCIHCKDE = fPLOPKOCIAO;
			HBHMCIHCKDE?.NLMEFONGDNL.BKLNOBHICGJ(OCNJHFNPKGA);
			HBHMCIHCKDE?.EOAOPMLFHLD.BKLNOBHICGJ(EOAOPMLFHLD);
		}
	}

	private void EOAOPMLFHLD(NOIBENINIII IEELGIJIDAL, bool JAEMMAMECAP)
	{
		if (IEELGIJIDAL != null)
		{
			GGLOJMNIBJJ?.Invoke(IEELGIJIDAL, JAEMMAMECAP);
		}
	}

	private void OCNJHFNPKGA(NOIBENINIII IEELGIJIDAL, bool DFOHHLDOJHC, bool JAEMMAMECAP, bool LHONLGLADFD)
	{
		if (IEELGIJIDAL != null)
		{
			NOKNMGNJMMO?.Invoke(IEELGIJIDAL, DFOHHLDOJHC, JAEMMAMECAP, LHONLGLADFD);
		}
	}
}
