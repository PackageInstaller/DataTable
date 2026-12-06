using System.Runtime.CompilerServices;
using GF2.Data;

public class PLMPNNKLCAJ : HCJBDCOCNMO
{
	[CompilerGenerated]
	private HIGPAJFOCOB IIONIPNCIKA__BackingField;

	[CompilerGenerated]
	private uint JKANGALAAJC__BackingField;

	[CompilerGenerated]
	private DevelopProperty IGHFKNDLNBJ__BackingField;

	[CompilerGenerated]
	private PFOKKIECJCM JGIDIKDMNDF__BackingField;

	[CompilerGenerated]
	private string KKPGLBEPPLN__BackingField;

	[CompilerGenerated]
	private bool CNCOANFAMIH__BackingField;

	[CompilerGenerated]
	private int OKLNJGAMJHJ__BackingField;

	[CompilerGenerated]
	private bool ONJACBKNDHL__BackingField;

	[CompilerGenerated]
	private PMFBKEHPHMK FOHMGPOGEGJ__BackingField;

	[CompilerGenerated]
	private PFFAKNLBFMI PDIKNGEFFFG__BackingField;

	public HIGPAJFOCOB ABJMHMEFHOE
	{
		[CompilerGenerated]
		get
		{
			return IIONIPNCIKA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IIONIPNCIKA__BackingField = value;
		}
	}

	public HIGPAJFOCOB EKDKGMNOCFN => ABJMHMEFHOE;

	public DevelopProperty JEMCKGLOMED => ENIOJGPMPCA;

	public PFOKKIECJCM GFDOANFMECB => DAJIGCLKJPJ;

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

	public DevelopProperty ENIOJGPMPCA
	{
		[CompilerGenerated]
		get
		{
			return IGHFKNDLNBJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IGHFKNDLNBJ__BackingField = value;
		}
	}

	public PFOKKIECJCM DAJIGCLKJPJ
	{
		[CompilerGenerated]
		get
		{
			return JGIDIKDMNDF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JGIDIKDMNDF__BackingField = value;
		}
	}

	public string HKOPHGBLDMN
	{
		[CompilerGenerated]
		get
		{
			return KKPGLBEPPLN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KKPGLBEPPLN__BackingField = value;
		}
	}

	public bool EJHLNHAIHPA
	{
		[CompilerGenerated]
		get
		{
			return CNCOANFAMIH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CNCOANFAMIH__BackingField = value;
		}
	}

	public int JOMMFDDNGFN
	{
		[CompilerGenerated]
		get
		{
			return OKLNJGAMJHJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OKLNJGAMJHJ__BackingField = value;
		}
	}

	public bool JBDPIOAFGEI
	{
		[CompilerGenerated]
		get
		{
			return ONJACBKNDHL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ONJACBKNDHL__BackingField = value;
		}
	}

	public PMFBKEHPHMK JEOOIECEMAO
	{
		[CompilerGenerated]
		get
		{
			return FOHMGPOGEGJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FOHMGPOGEGJ__BackingField = value;
		}
	}

	public PFFAKNLBFMI FCFLADPDHHF
	{
		[CompilerGenerated]
		get
		{
			return PDIKNGEFFFG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PDIKNGEFFFG__BackingField = value;
		}
	}

	public PLMPNNKLCAJ()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	public override void MHNDHHHNDFB(string[] AGPGLEMOGIM, int BELBFACBIAH)
	{
		base.MHNDHHHNDFB(AGPGLEMOGIM, BELBFACBIAH);
		if (AGPGLEMOGIM[1].DMILCPDEDKK("*"))
		{
			ABJMHMEFHOE = HIGPAJFOCOB.God;
			EOAHDBNEGHC = uint.Parse(AGPGLEMOGIM[1].TrimStart('*'));
		}
		else
		{
			ABJMHMEFHOE = AGPGLEMOGIM[1].CDDOOMEOCPC<HIGPAJFOCOB>();
		}
		if (AGPGLEMOGIM[2].DMILCPDEDKK("#"))
		{
			EJHLNHAIHPA = true;
			string s = AGPGLEMOGIM[2].Substring(1, AGPGLEMOGIM[2].Length - 1);
			JOMMFDDNGFN = int.Parse(s);
		}
		else if (AGPGLEMOGIM[2].Contains("Dynamic"))
		{
			EJHLNHAIHPA = false;
			FCFLADPDHHF = AGPGLEMOGIM[2].CDDOOMEOCPC<PFFAKNLBFMI>();
			ENIOJGPMPCA = DevelopProperty.None;
		}
		else
		{
			EJHLNHAIHPA = false;
			ENIOJGPMPCA = AGPGLEMOGIM[2].FGGNFGFHFCG();
			FCFLADPDHHF = PFFAKNLBFMI.Dynamic_None;
		}
		DAJIGCLKJPJ = new PFOKKIECJCM(AGPGLEMOGIM[3]);
		if (AGPGLEMOGIM[3].DMILCPDEDKK("sk"))
		{
			HKOPHGBLDMN = AGPGLEMOGIM[3];
		}
		JBDPIOAFGEI = OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(AGPGLEMOGIM[4].BBIDCLOJABF());
		JEOOIECEMAO = new PMFBKEHPHMK
		{
			ABJMHMEFHOE = AGPGLEMOGIM[5].CDDOOMEOCPC<HIGPAJFOCOB>(),
			AFDMCJCDHNH = AGPGLEMOGIM[6].FGGNFGFHFCG(),
			AKGLHEIBKNI = OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(AGPGLEMOGIM[7].BBIDCLOJABF())
		};
	}
}
