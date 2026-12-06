using System.Runtime.CompilerServices;
using GF2.Battle.Meta;

[IEODEIBLCDF(CEHLJPFLKEE.AbilityUseBeforeOnce)]
internal class BEMKIHOEFLB : ENBCHGELAGL, PNCLCHPNGBI, HHDOMPHJFKI, GBJHBJKJCKL, MHENBDMLMAE
{
	public ulong AIEENGEABHG;

	public int DKHBOGAMFFE;

	public int HCJPPENCLFB;

	public uint LEBCLKJKBEE;

	[CompilerGenerated]
	private uint? DEOMCOMJCJP__BackingField;

	[CompilerGenerated]
	private int HIJLDIHPFFF__BackingField;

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

	public override FIEGMODNALK HEHPKOOKAIL => FIEGMODNALK.AbilityUseBeforeOnce;

	public void PKBKGFGNFBL(Unique KLEKEKBHFIK, ulong ECHDFDEMOHA, int CPGODOAFLFF, int FGBALLEPPIP, uint IHMDKEIMIJD)
	{
		PGLIFEADPLM = KLEKEKBHFIK;
		AIEENGEABHG = ECHDFDEMOHA;
		DKHBOGAMFFE = CPGODOAFLFF;
		CJFMKBOELMI = default;
		HCJPPENCLFB = FGBALLEPPIP;
		LEBCLKJKBEE = IHMDKEIMIJD;
	}

	public override void Clear()
	{
		base.Clear();
		AIEENGEABHG = 0uL;
		DKHBOGAMFFE = 0;
		HCJPPENCLFB = 0;
		LEBCLKJKBEE = 0u;
		ELOGBCMJDKJ = null;
		PNJBKICKDLH = 0;
	}
}
