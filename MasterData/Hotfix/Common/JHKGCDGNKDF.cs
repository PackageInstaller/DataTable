using System.Collections.Generic;
using System.Runtime.CompilerServices;
using GF2.Battle.Meta;

[IEODEIBLCDF(CEHLJPFLKEE.AbilityUseAfterOnce)]
internal class JHKGCDGNKDF : ENBCHGELAGL, EGHKDLJGMMB, GBJHBJKJCKL, MHENBDMLMAE, PNCLCHPNGBI, HHDOMPHJFKI
{
	public ulong AIEENGEABHG;

	[CompilerGenerated]
	private int AHHIEMOOCNE__BackingField;

	[CompilerGenerated]
	private uint HAPCAHIPACM__BackingField;

	[CompilerGenerated]
	private int MKCNBGIKMCA__BackingField;

	public uint LEBCLKJKBEE;

	public uint? ELOGBCMJDKJ;

	[CompilerGenerated]
	private readonly List<uint> COILBMFNLGP__BackingField = new List<uint>();

	[CompilerGenerated]
	private AKMOPIFGKBB GDPKPDCODIG__BackingField;

	[CompilerGenerated]
	private bool AFOPNCPMJJI__BackingField;

	public AGPDMHOLDNP.HLDNBFHBJKL KBOALEOOGOD;

	[CompilerGenerated]
	private int HIJLDIHPFFF__BackingField;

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

	public bool ELOKOAMHLOP
	{
		[CompilerGenerated]
		get
		{
			return AFOPNCPMJJI__BackingField;
		}
		[CompilerGenerated]
		set
		{
			AFOPNCPMJJI__BackingField = value;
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

	public override FIEGMODNALK HEHPKOOKAIL => FIEGMODNALK.AbilityUseAfterOnce;

	public override void Clear()
	{
		base.Clear();
		AIEENGEABHG = 0uL;
		DKHBOGAMFFE = 0;
		HCJPPENCLFB = 0;
		LEBCLKJKBEE = 0u;
		NHFJOKFFGFF.Clear();
		AAFPNEKDCIL = default;
		ELOGBCMJDKJ = null;
		KBOALEOOGOD = AGPDMHOLDNP.HLDNBFHBJKL.None;
		CCDLOMCKLHG = 0u;
	}

	public void PKBKGFGNFBL(Unique KLEKEKBHFIK, ulong ECHDFDEMOHA, int CPGODOAFLFF, int FGBALLEPPIP, uint IHMDKEIMIJD, uint CPMCNMMLGNH)
	{
		PGLIFEADPLM = KLEKEKBHFIK;
		AIEENGEABHG = ECHDFDEMOHA;
		DKHBOGAMFFE = CPGODOAFLFF;
		CJFMKBOELMI = default;
		HCJPPENCLFB = FGBALLEPPIP;
		LEBCLKJKBEE = IHMDKEIMIJD;
		CCDLOMCKLHG = CPMCNMMLGNH;
	}

	public override string NKJBPLGIDKM()
	{
		return $"[Sender:{PGLIFEADPLM.BitId}],[Receiver:{CJFMKBOELMI.BitId}],[AbilityTag:{AIEENGEABHG}]," + $"[AbilityId:{DKHBOGAMFFE}],[UniqueId:{HCJPPENCLFB}],[ChooseGridID:{LEBCLKJKBEE}]," + string.Format("[ReplaceSubAbilityId:{0}],[ValidSubSkills:{1}],", ELOGBCMJDKJ, string.Join(",", NHFJOKFFGFF)) + $"[SelectTarget:{AAFPNEKDCIL}],[IsEfficient:{ELOKOAMHLOP}]";
	}
}
