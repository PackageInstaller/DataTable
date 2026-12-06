using System;

public abstract class ACBPBAFIGED : NLNMAPFGILF
{
	private event Action GNFMKFCMCBM;

	protected ACBPBAFIGED()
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

	public void IKPFCPJJHAA(Action OOEGKENPNCE)
	{
		GNFMKFCMCBM += OOEGKENPNCE;
	}

	public abstract void CMCICNKIAHA();

	public void GCOIBHGFMOC()
	{
		GNFMKFCMCBM = null;
		CMCICNKIAHA();
	}

	protected void PCLKPBIJAPE()
	{
		GNFMKFCMCBM?.Invoke();
	}

	public abstract void AOHFNECFOOE();

	public abstract bool NDPNBENBNIG();

	public void DAOGJCLONCI(Action OOEGKENPNCE)
	{
		GNFMKFCMCBM -= OOEGKENPNCE;
	}
}
