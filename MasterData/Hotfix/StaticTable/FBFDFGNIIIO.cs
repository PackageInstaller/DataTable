using System;
using System.Runtime.CompilerServices;

public class FBFDFGNIIIO : LBMGEGBDLAJ
{
	[CompilerGenerated]
	private uint NDEOKKPDBGC__BackingField;

	[CompilerGenerated]
	private uint MGCMCJBNIFC__BackingField;

	[CompilerGenerated]
	private uint HDJCGOIMEFH__BackingField;

	[CompilerGenerated]
	private uint FHCOHKOBOOO__BackingField;

	[CompilerGenerated]
	private uint PIIOKHBOJHF__BackingField;

	[CompilerGenerated]
	private uint GCBOGMNDACK__BackingField;

	[CompilerGenerated]
	private PFOKKIECJCM NEGFCCLOICA__BackingField;

	[CompilerGenerated]
	private int BNMJALHFFLD__BackingField;

	[CompilerGenerated]
	private int[] OGPMANNPJMA__BackingField;

	public uint MBEPNKBIGEC
	{
		[CompilerGenerated]
		get
		{
			return NDEOKKPDBGC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NDEOKKPDBGC__BackingField = value;
		}
	}

	public uint ANNHLPKLFDI
	{
		[CompilerGenerated]
		get
		{
			return MGCMCJBNIFC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MGCMCJBNIFC__BackingField = value;
		}
	}

	public uint PMAPHBNFPAI
	{
		[CompilerGenerated]
		get
		{
			return HDJCGOIMEFH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HDJCGOIMEFH__BackingField = value;
		}
	}

	public uint IPMPPHCOEOE
	{
		[CompilerGenerated]
		get
		{
			return FHCOHKOBOOO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FHCOHKOBOOO__BackingField = value;
		}
	}

	public uint IMJMFKJPMDP
	{
		[CompilerGenerated]
		get
		{
			return PIIOKHBOJHF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PIIOKHBOJHF__BackingField = value;
		}
	}

	public uint HIIDKAAJEED
	{
		[CompilerGenerated]
		get
		{
			return GCBOGMNDACK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GCBOGMNDACK__BackingField = value;
		}
	}

	public PFOKKIECJCM OFFDMLLKENG
	{
		[CompilerGenerated]
		get
		{
			return NEGFCCLOICA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NEGFCCLOICA__BackingField = value;
		}
	}

	public int OKENDDLOJAL
	{
		[CompilerGenerated]
		get
		{
			return BNMJALHFFLD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BNMJALHFFLD__BackingField = value;
		}
	}

	public int[] MAEPBLHIOAM
	{
		[CompilerGenerated]
		get
		{
			return OGPMANNPJMA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OGPMANNPJMA__BackingField = value;
		}
	}

	public void LPGHBBNLIFA(HOOKCBGHHLC LKALAAJENMF)
	{
		string[] array = LKALAAJENMF.FDCGGBBONOA.Split(',');
		if (array.Length < 9)
		{
			throw new Exception($"OTS14UltraAbilityPack Init Error: SpecilScript Length < 9, SkillID:{LKALAAJENMF.IHCHOJFOAAJ}");
		}
		MBEPNKBIGEC = OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(array[0].BBIDCLOJABF());
		ANNHLPKLFDI = OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(array[1].BBIDCLOJABF());
		PMAPHBNFPAI = OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(array[2].BBIDCLOJABF());
		IPMPPHCOEOE = OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(array[3].BBIDCLOJABF());
		IMJMFKJPMDP = OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(array[4].BBIDCLOJABF());
		HIIDKAAJEED = OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(array[5].BBIDCLOJABF());
		OFFDMLLKENG = new PFOKKIECJCM(array[6]);
		OKENDDLOJAL = OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(array[7].BBIDCLOJABF());
		MAEPBLHIOAM = array[8].MNPKAMFPDKC(FOLNGIKNDAM.BBGAPLBKDPF);
	}
}
