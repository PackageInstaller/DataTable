using System.Runtime.CompilerServices;
using GF2.Data;

public class KKGBDLIDHNC : HCJBDCOCNMO
{
	[CompilerGenerated]
	private PFOKKIECJCM HDDPJGDNENA__BackingField;

	[CompilerGenerated]
	private int FBGPJDJNKIK__BackingField;

	[CompilerGenerated]
	private int DHIHBCHIMFK__BackingField;

	[CompilerGenerated]
	private HIGPAJFOCOB MOKLOCBEMMO__BackingField;

	[CompilerGenerated]
	private DevelopProperty NMFANFDMAAK__BackingField;

	[CompilerGenerated]
	private PFOKKIECJCM JBJPCBPJLAE__BackingField;

	[CompilerGenerated]
	private PFOKKIECJCM? AAAMLKOJMLD__BackingField;

	public PFOKKIECJCM MBAHJAMCONI
	{
		[CompilerGenerated]
		get
		{
			return HDDPJGDNENA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HDDPJGDNENA__BackingField = value;
		}
	}

	public int HDCPDDANHAC
	{
		[CompilerGenerated]
		get
		{
			return FBGPJDJNKIK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FBGPJDJNKIK__BackingField = value;
		}
	}

	public int BPGNOJGFDJN
	{
		[CompilerGenerated]
		get
		{
			return DHIHBCHIMFK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DHIHBCHIMFK__BackingField = value;
		}
	}

	public HIGPAJFOCOB FOPDNJJBKHF
	{
		[CompilerGenerated]
		get
		{
			return MOKLOCBEMMO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MOKLOCBEMMO__BackingField = value;
		}
	}

	public DevelopProperty EAAPPOJALMO
	{
		[CompilerGenerated]
		get
		{
			return NMFANFDMAAK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NMFANFDMAAK__BackingField = value;
		}
	}

	public PFOKKIECJCM FAJIJJGCDDH
	{
		[CompilerGenerated]
		get
		{
			return JBJPCBPJLAE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JBJPCBPJLAE__BackingField = value;
		}
	}

	public PFOKKIECJCM? FCEJOFIHPPE
	{
		[CompilerGenerated]
		get
		{
			return AAAMLKOJMLD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			AAAMLKOJMLD__BackingField = value;
		}
	}

	public override void MHNDHHHNDFB(string[] AGPGLEMOGIM, int BELBFACBIAH)
	{
		base.MHNDHHHNDFB(AGPGLEMOGIM, BELBFACBIAH);
		MBAHJAMCONI = new PFOKKIECJCM(AGPGLEMOGIM[1]);
		HDCPDDANHAC = OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(AGPGLEMOGIM[2].BBIDCLOJABF());
		BPGNOJGFDJN = OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(AGPGLEMOGIM[3].BBIDCLOJABF());
		FOPDNJJBKHF = ((AGPGLEMOGIM.Length > 4) ? AGPGLEMOGIM[4].CDDOOMEOCPC<HIGPAJFOCOB>() : HIGPAJFOCOB.None);
		EAAPPOJALMO = ((AGPGLEMOGIM.Length > 5) ? AGPGLEMOGIM[5].FGGNFGFHFCG() : DevelopProperty.None);
		FAJIJJGCDDH = ((AGPGLEMOGIM.Length > 6) ? new PFOKKIECJCM(AGPGLEMOGIM[6]) : default(PFOKKIECJCM));
		PFOKKIECJCM? iMBDBDFDNLH;
		if (AGPGLEMOGIM.Length <= 7)
		{
			iMBDBDFDNLH = null;
		}
		else
		{
			iMBDBDFDNLH = (string.IsNullOrEmpty(AGPGLEMOGIM[7]) ? ((PFOKKIECJCM?)null) : new PFOKKIECJCM?(new PFOKKIECJCM(AGPGLEMOGIM[7])));
		}
		FCEJOFIHPPE = iMBDBDFDNLH;
	}

	public KKGBDLIDHNC()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
	}
}
