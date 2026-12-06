using System.Runtime.CompilerServices;

public class GCBNCPCJGMP : HCJBDCOCNMO
{
	public enum LODAEJPMPKL
	{
		IdDispel,
		TypeDispel
	}

	[CompilerGenerated]
	private LODAEJPMPKL CKBLGHLLACO__BackingField;

	[CompilerGenerated]
	private int PDPMDLFAKGG__BackingField;

	[CompilerGenerated]
	private ulong ACDFGINKENL__BackingField;

	[CompilerGenerated]
	private PFOKKIECJCM EPDIEMEGMAI__BackingField;

	[CompilerGenerated]
	private int ICMAPEIHCGD__BackingField;

	[CompilerGenerated]
	private PFOKKIECJCM PBOHLIAKOCF__BackingField;

	[CompilerGenerated]
	private int IIONIPNCIKA__BackingField;

	[CompilerGenerated]
	private int IFFOJBELGJO__BackingField;

	public LODAEJPMPKL PICJJNDIPCL
	{
		[CompilerGenerated]
		get
		{
			return CKBLGHLLACO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CKBLGHLLACO__BackingField = value;
		}
	}

	public int MCECGOJNAPA
	{
		[CompilerGenerated]
		get
		{
			return PDPMDLFAKGG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PDPMDLFAKGG__BackingField = value;
		}
	}

	public ulong NFFKJPBFJEF
	{
		[CompilerGenerated]
		get
		{
			return ACDFGINKENL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ACDFGINKENL__BackingField = value;
		}
	}

	public PFOKKIECJCM KLIAPIGAIHH
	{
		[CompilerGenerated]
		get
		{
			return EPDIEMEGMAI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EPDIEMEGMAI__BackingField = value;
		}
	}

	public int FFNJMKFJJNK
	{
		[CompilerGenerated]
		get
		{
			return ICMAPEIHCGD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ICMAPEIHCGD__BackingField = value;
		}
	}

	public PFOKKIECJCM EPAGPMGCIMF
	{
		[CompilerGenerated]
		get
		{
			return PBOHLIAKOCF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PBOHLIAKOCF__BackingField = value;
		}
	}

	public int ABJMHMEFHOE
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

	public int IPOCEHEEKOG
	{
		[CompilerGenerated]
		get
		{
			return IFFOJBELGJO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IFFOJBELGJO__BackingField = value;
		}
	}

	public override void MHNDHHHNDFB(string[] AGPGLEMOGIM, int BELBFACBIAH)
	{
		base.MHNDHHHNDFB(AGPGLEMOGIM, BELBFACBIAH);
		ABJMHMEFHOE = OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(AGPGLEMOGIM[1].BBIDCLOJABF());
		MCECGOJNAPA = OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(AGPGLEMOGIM[2].BBIDCLOJABF());
		KLIAPIGAIHH = new PFOKKIECJCM(AGPGLEMOGIM[3]);
		FFNJMKFJJNK = OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(AGPGLEMOGIM[4].BBIDCLOJABF());
		NFFKJPBFJEF = OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(AGPGLEMOGIM[5].BBIDCLOJABF());
		if (MCECGOJNAPA != 0 && NFFKJPBFJEF == 0L)
		{
			PICJJNDIPCL = LODAEJPMPKL.IdDispel;
		}
		else if (MCECGOJNAPA == 0 && NFFKJPBFJEF != 0L)
		{
			PICJJNDIPCL = LODAEJPMPKL.TypeDispel;
		}
		else
		{
			PICJJNDIPCL = LODAEJPMPKL.IdDispel;
		}
		EPAGPMGCIMF = new PFOKKIECJCM(AGPGLEMOGIM[6]);
		IPOCEHEEKOG = ((AGPGLEMOGIM.Length > 7) ? OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(AGPGLEMOGIM[7].BBIDCLOJABF()) : 0);
	}

	public GCBNCPCJGMP()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
	}
}
