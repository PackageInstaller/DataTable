using System.Collections.Generic;

public class MFPNKIHBEEE : PJCELPHPCIL
{
	private Dictionary<int, MAPILMLBDNF> DAKDEALOBLF = new Dictionary<int, MAPILMLBDNF>();

	public uint PNHBIHBBOFF = 31u;

	public override bool CCMOBHOJGFE
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public void HCNACLAIJAB()
	{
		PHBBKEDBAFO();
	}

	public MAPILMLBDNF FJGBNKKPMGN(int IBPBMADODLN)
	{
		if (!DAKDEALOBLF.TryGetValue(IBPBMADODLN, out var value))
		{
			switch ((PCLMLELAFNA)IBPBMADODLN)
			{
			case PCLMLELAFNA.Player:
				value = new MAPILMLBDNF
				{
					GNCJPLCOPGJ = 90023u,
					ODDBPCKNFPI = 90022u,
					NJOBKEFJLEP = DMAIBPDOCDD.JABHGLLEGHF.MKJLCIPJOJB.AJGKJHGOHDH()
				};
				break;
			case PCLMLELAFNA.Car:
				value = new MAPILMLBDNF
				{
					GNCJPLCOPGJ = 90025u,
					ODDBPCKNFPI = 90024u,
					NJOBKEFJLEP = DMAIBPDOCDD.JABHGLLEGHF.MKJLCIPJOJB.BOFAPEEPLHD()
				};
				break;
			}
			DAKDEALOBLF.Add(IBPBMADODLN, value);
		}
		return value;
	}

	public override void LPGHBBNLIFA()
	{
	}

	public override void NIJCKENBIHJ()
	{
	}

	public void PHBBKEDBAFO()
	{
		DAKDEALOBLF = new Dictionary<int, MAPILMLBDNF>();
	}
}
