using System.Collections.Generic;
using System.Runtime.CompilerServices;
using GF2.Battle.Meta;

[IEODEIBLCDF(CEHLJPFLKEE.AbilityUseBefore)]
internal class LAEOHIIMFFM : ENBCHGELAGL, PNCLCHPNGBI, GPPKLHMHCNF, GBJHBJKJCKL, MHENBDMLMAE
{
	public ulong AIEENGEABHG;

	public int DKHBOGAMFFE;

	public int HCJPPENCLFB;

	public uint CCDLOMCKLHG;

	public uint LEBCLKJKBEE;

	[CompilerGenerated]
	private List<AKMOPIFGKBB> ILOBKJJBDAE__BackingField;

	[CompilerGenerated]
	private uint? DEOMCOMJCJP__BackingField;

	[CompilerGenerated]
	private int HIJLDIHPFFF__BackingField;

	public List<AKMOPIFGKBB> CPKAEMIMMKK
	{
		[CompilerGenerated]
		get
		{
			return ILOBKJJBDAE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ILOBKJJBDAE__BackingField = value;
		}
	}

	public uint? ELOGBCMJDKJ
	{
		[CompilerGenerated]
		get
		{
			return DEOMCOMJCJP__BackingField;
		}
		[CompilerGenerated]
		set
		{
			DEOMCOMJCJP__BackingField = value;
		}
	}

	public int PNJBKICKDLH
	{
		[CompilerGenerated]
		get
		{
			return HIJLDIHPFFF__BackingField;
		}
		[CompilerGenerated]
		set
		{
			HIJLDIHPFFF__BackingField = value;
		}
	}

	public override FIEGMODNALK HEHPKOOKAIL => FIEGMODNALK.AbilityUseBefore;

	public override void Clear()
	{
		base.Clear();
		AIEENGEABHG = 0uL;
		DKHBOGAMFFE = 0;
		HCJPPENCLFB = 0;
		CCDLOMCKLHG = 0u;
		LEBCLKJKBEE = 0u;
		global::CBJBMMNFNCJ<List<AKMOPIFGKBB>>.ReleaseGlobal(CPKAEMIMMKK);
		CPKAEMIMMKK = null;
		ELOGBCMJDKJ = null;
		PNJBKICKDLH = 0;
	}

	public void PKBKGFGNFBL(Unique KLEKEKBHFIK, ulong ECHDFDEMOHA, int CPGODOAFLFF, List<AKMOPIFGKBB> FCCLKAPJDNH, int FGBALLEPPIP, uint PLNDADKAJAD, uint IHMDKEIMIJD)
	{
		PGLIFEADPLM = KLEKEKBHFIK;
		CJFMKBOELMI = KLEKEKBHFIK;
		AIEENGEABHG = ECHDFDEMOHA;
		DKHBOGAMFFE = CPGODOAFLFF;
		HCJPPENCLFB = FGBALLEPPIP;
		CPKAEMIMMKK = global::CBJBMMNFNCJ<List<AKMOPIFGKBB>>.BPNNBLKPKGL();
		CPKAEMIMMKK.AddRange(FCCLKAPJDNH);
		CCDLOMCKLHG = PLNDADKAJAD;
		LEBCLKJKBEE = IHMDKEIMIJD;
	}
}
