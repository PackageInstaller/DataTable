using System.Collections.Generic;
using System.Runtime.CompilerServices;
using GF2.Battle.Meta;

[IEODEIBLCDF(CEHLJPFLKEE.AbilityUseAfter)]
internal class IHJBHHPPMIK : ENBCHGELAGL, EGHKDLJGMMB, GBJHBJKJCKL, MHENBDMLMAE, PNCLCHPNGBI, GPPKLHMHCNF
{
	public ulong AIEENGEABHG;

	[CompilerGenerated]
	private int AHHIEMOOCNE__BackingField;

	[CompilerGenerated]
	private uint HAPCAHIPACM__BackingField;

	public uint LEBCLKJKBEE;

	[CompilerGenerated]
	private List<AKMOPIFGKBB> ILOBKJJBDAE__BackingField;

	[CompilerGenerated]
	private int MKCNBGIKMCA__BackingField;

	[CompilerGenerated]
	private readonly List<uint> COILBMFNLGP__BackingField = new List<uint>();

	[CompilerGenerated]
	private AKMOPIFGKBB GDPKPDCODIG__BackingField;

	[CompilerGenerated]
	private uint? DEOMCOMJCJP__BackingField;

	[CompilerGenerated]
	private int HIJLDIHPFFF__BackingField;

	[CompilerGenerated]
	private AGPDMHOLDNP.HLDNBFHBJKL NLBLBMBLJMP__BackingField;

	public int DKHBOGAMFFE
	{
		[CompilerGenerated]
		get
		{
			return AHHIEMOOCNE__BackingField;
		}
		[CompilerGenerated]
		set
		{
			AHHIEMOOCNE__BackingField = value;
		}
	}

	public uint CCDLOMCKLHG
	{
		[CompilerGenerated]
		get
		{
			return HAPCAHIPACM__BackingField;
		}
		[CompilerGenerated]
		set
		{
			HAPCAHIPACM__BackingField = value;
		}
	}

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

	public int HCJPPENCLFB
	{
		[CompilerGenerated]
		get
		{
			return MKCNBGIKMCA__BackingField;
		}
		[CompilerGenerated]
		set
		{
			MKCNBGIKMCA__BackingField = value;
		}
	}

	public List<uint> NHFJOKFFGFF
	{
		[CompilerGenerated]
		get
		{
			return COILBMFNLGP__BackingField;
		}
	}

	public AKMOPIFGKBB AAFPNEKDCIL
	{
		[CompilerGenerated]
		get
		{
			return GDPKPDCODIG__BackingField;
		}
		[CompilerGenerated]
		set
		{
			GDPKPDCODIG__BackingField = value;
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

	public override FIEGMODNALK HEHPKOOKAIL
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public AGPDMHOLDNP.HLDNBFHBJKL KBOALEOOGOD
	{
		[CompilerGenerated]
		get
		{
			return NLBLBMBLJMP__BackingField;
		}
		[CompilerGenerated]
		set
		{
			NLBLBMBLJMP__BackingField = value;
		}
	}

	public override void Clear()
	{
		base.Clear();
		AIEENGEABHG = 0uL;
		DKHBOGAMFFE = 0;
		CCDLOMCKLHG = 0u;
		LEBCLKJKBEE = 0u;
		HCJPPENCLFB = 0;
		global::CBJBMMNFNCJ<List<AKMOPIFGKBB>>.ReleaseGlobal(CPKAEMIMMKK);
		CPKAEMIMMKK = null;
		NHFJOKFFGFF.Clear();
		AAFPNEKDCIL = default;
		ELOGBCMJDKJ = null;
		KBOALEOOGOD = AGPDMHOLDNP.HLDNBFHBJKL.None;
		PNJBKICKDLH = 0;
	}

	public override string NKJBPLGIDKM()
	{
		return $"[Sender:{PGLIFEADPLM.BitId}],[Receiver:{CJFMKBOELMI.BitId}],[AbilityTag:{AIEENGEABHG}]," + $"[AbilityId:{DKHBOGAMFFE}],[AttackGridID:{CCDLOMCKLHG}],[ChooseGridID:{LEBCLKJKBEE}]," + $"[UniqueId:{HCJPPENCLFB}],[SelectTarget:{AAFPNEKDCIL}],[ReplaceSubAbilityId:{ELOGBCMJDKJ}]," + "[ValidSubSkills:" + string.Join(",", NHFJOKFFGFF) + "],[Targets:" + string.Join(",", CPKAEMIMMKK) + "]";
	}

	public void PKBKGFGNFBL(Unique KLEKEKBHFIK, ulong ECHDFDEMOHA, uint CPGODOAFLFF, List<AKMOPIFGKBB> FCCLKAPJDNH, int FGBALLEPPIP, uint PLNDADKAJAD, uint IHMDKEIMIJD)
	{
		PGLIFEADPLM = KLEKEKBHFIK;
		CJFMKBOELMI = KLEKEKBHFIK;
		AIEENGEABHG = ECHDFDEMOHA;
		DKHBOGAMFFE = (int)CPGODOAFLFF;
		HCJPPENCLFB = FGBALLEPPIP;
		CPKAEMIMMKK = global::CBJBMMNFNCJ<List<AKMOPIFGKBB>>.BPNNBLKPKGL();
		CPKAEMIMMKK.AddRange(FCCLKAPJDNH);
		CCDLOMCKLHG = PLNDADKAJAD;
		LEBCLKJKBEE = IHMDKEIMIJD;
	}
}
