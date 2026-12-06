using System.Runtime.CompilerServices;
using GF2.Data;

public class MLBAFMGFKOP : HCJBDCOCNMO
{
	[CompilerGenerated]
	private DevelopProperty GBBIJKEPGGD__BackingField;

	[CompilerGenerated]
	private HIGPAJFOCOB GNPBIKOJFBK__BackingField;

	[CompilerGenerated]
	private uint JKANGALAAJC__BackingField;

	[CompilerGenerated]
	private DevelopProperty HIMEBJGIMBN__BackingField;

	[CompilerGenerated]
	private FAEBFBCGDOC MOIBDAEPHBE__BackingField;

	[CompilerGenerated]
	private PFOKKIECJCM HEIFKFCPHLM__BackingField;

	public DevelopProperty OFOABCCJEMI
	{
		[CompilerGenerated]
		get
		{
			return GBBIJKEPGGD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GBBIJKEPGGD__BackingField = value;
		}
	}

	public HIGPAJFOCOB EKDKGMNOCFN
	{
		[CompilerGenerated]
		get
		{
			return GNPBIKOJFBK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GNPBIKOJFBK__BackingField = value;
		}
	}

	public uint EOAHDBNEGHC
	{
		[CompilerGenerated]
		get
		{
			return JKANGALAAJC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JKANGALAAJC__BackingField = value;
		}
	}

	public DevelopProperty EJGHJBBBJOK
	{
		[CompilerGenerated]
		get
		{
			return HIMEBJGIMBN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HIMEBJGIMBN__BackingField = value;
		}
	}

	public FAEBFBCGDOC FAEBFBCGDOC
	{
		[CompilerGenerated]
		get
		{
			return MOIBDAEPHBE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MOIBDAEPHBE__BackingField = value;
		}
	}

	public PFOKKIECJCM GFDOANFMECB
	{
		[CompilerGenerated]
		get
		{
			return HEIFKFCPHLM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HEIFKFCPHLM__BackingField = value;
		}
	}

	public override void MHNDHHHNDFB(string[] AGPGLEMOGIM, int BELBFACBIAH)
	{
		base.MHNDHHHNDFB(AGPGLEMOGIM, BELBFACBIAH);
		OFOABCCJEMI = AGPGLEMOGIM.HEJGPLMDMNJ(1).FGGNFGFHFCG();
		if (AGPGLEMOGIM[2].DMILCPDEDKK("*"))
		{
			EKDKGMNOCFN = HIGPAJFOCOB.God;
			EOAHDBNEGHC = uint.Parse(AGPGLEMOGIM[2].TrimStart('*'));
		}
		else
		{
			EKDKGMNOCFN = AGPGLEMOGIM[2].CDDOOMEOCPC<HIGPAJFOCOB>();
		}
		EJGHJBBBJOK = AGPGLEMOGIM.HEJGPLMDMNJ(3).FGGNFGFHFCG();
		FAEBFBCGDOC = AGPGLEMOGIM[4].CDDOOMEOCPC<FAEBFBCGDOC>();
		GFDOANFMECB = new PFOKKIECJCM(AGPGLEMOGIM[5]);
	}

	public MLBAFMGFKOP()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
	}
}
