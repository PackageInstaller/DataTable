using System.Collections.Generic;
using System.Runtime.CompilerServices;

[PPFKAAGNHLF(FMBDMBGACFC.Attribute)]
public abstract class BPPBJOEIOEG : DODCCLPOMJO
{
	[CompilerGenerated]
	private long IMGDBPFDCLO__BackingField;

	[CompilerGenerated]
	private Dictionary<uint, int> PJLCDCBMEPM__BackingField;

	[CompilerGenerated]
	private PBJEEHCPPDJ INGIJGMDJJI__BackingField;

	[CompilerGenerated]
	private AFPCDFBNIMF KNNELPPLJPB__BackingField;

	[CompilerGenerated]
	private ILMNBOKEIIO KMNFGHLOBDN__BackingField;

	[CompilerGenerated]
	private uint IHNFAONCPDF__BackingField;

	protected PJMCJFAEDFP NFONACBDMKK;

	[PPFKAAGNHLF(FMBDMBGACFC.Attribute)]
	public long GPNEDNDNELJ
	{
		[CompilerGenerated]
		get
		{
			return IMGDBPFDCLO__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			IMGDBPFDCLO__BackingField = value;
		}
	}

	[PPFKAAGNHLF(FMBDMBGACFC.Attribute)]
	public Dictionary<uint, int> EBDKAGFKOIL
	{
		[CompilerGenerated]
		get
		{
			return PJLCDCBMEPM__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			PJLCDCBMEPM__BackingField = value;
		}
	}

	[PPFKAAGNHLF(FMBDMBGACFC.Attribute)]
	public PBJEEHCPPDJ PBJEEHCPPDJ
	{
		[CompilerGenerated]
		get
		{
			return INGIJGMDJJI__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			INGIJGMDJJI__BackingField = value;
		}
	}

	[PPFKAAGNHLF(FMBDMBGACFC.Attribute)]
	public AFPCDFBNIMF AFPCDFBNIMF
	{
		[CompilerGenerated]
		get
		{
			return KNNELPPLJPB__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			KNNELPPLJPB__BackingField = value;
		}
	}

	[PPFKAAGNHLF(FMBDMBGACFC.Attribute)]
	public ILMNBOKEIIO ILMNBOKEIIO
	{
		[CompilerGenerated]
		get
		{
			return KMNFGHLOBDN__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			KMNFGHLOBDN__BackingField = value;
		}
	}

	[PPFKAAGNHLF(FMBDMBGACFC.Attribute)]
	public uint CBECDDGNJBP
	{
		[CompilerGenerated]
		get
		{
			return IHNFAONCPDF__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			IHNFAONCPDF__BackingField = value;
		}
	}

	public void BGEOHDGJPOC()
	{
		GCOIBHGFMOC();
	}

	public virtual void NPDMGKJOMDO()
	{
		foreach (KeyValuePair<uint, int> item in EBDKAGFKOIL)
		{
			NFONACBDMKK.EFNOKNLJFLE(item.Key).GHFCMMMFCEM(GPNEDNDNELJ, PBJEEHCPPDJ.Smoke, AFPCDFBNIMF.Vision);
		}
	}

	public void GCOIBHGFMOC()
	{
		foreach (KeyValuePair<uint, int> item in EBDKAGFKOIL)
		{
			NFONACBDMKK.EFNOKNLJFLE(item.Key).IJNENNLLBIC(GPNEDNDNELJ, PBJEEHCPPDJ.Smoke, AFPCDFBNIMF.Vision);
		}
	}

	public bool OHILHEBKFLI(uint EBIKBKEKOHI)
	{
		if (ILMNBOKEIIO == ILMNBOKEIIO.Event)
		{
			return CBECDDGNJBP == EBIKBKEKOHI;
		}
		return false;
	}

	public BPPBJOEIOEG(INNEPKDCCGK LBAGFFMFJLC, long IHCHOJFOAAJ, LCDFLEBFHPP GGMAPBHLPHK)
	{
		GPNEDNDNELJ = IHCHOJFOAAJ;
		PBJEEHCPPDJ = GGMAPBHLPHK.PBJEEHCPPDJ;
		AFPCDFBNIMF = GGMAPBHLPHK.AFPCDFBNIMF;
		ILMNBOKEIIO = GGMAPBHLPHK.ILMNBOKEIIO;
		CBECDDGNJBP = GGMAPBHLPHK.CBECDDGNJBP;
		EBDKAGFKOIL = new Dictionary<uint, int>();
		foreach (uint item in GGMAPBHLPHK.PPGIAPCPFCP)
		{
			if (NFONACBDMKK == null)
			{
				NFONACBDMKK = LBAGFFMFJLC.NKGFNBPBCGI<MHGNBDFBDCB>().ICELANLPIMM(item);
			}
			EBDKAGFKOIL.Add(item, (int)PBJEEHCPPDJ);
		}
		NPDMGKJOMDO();
	}
}
