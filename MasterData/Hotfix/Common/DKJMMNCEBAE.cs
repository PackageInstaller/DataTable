using System.Runtime.CompilerServices;
using GF2.Battle.Meta;

[IEODEIBLCDF(CEHLJPFLKEE.OnEnterBattleState)]
internal class DKJMMNCEBAE : ENBCHGELAGL
{
	[CompilerGenerated]
	private bool OAGCOBKEOAL__BackingField;

	public bool AJBJPODIJMM
	{
		[CompilerGenerated]
		get
		{
			return OAGCOBKEOAL__BackingField;
		}
		[CompilerGenerated]
		set
		{
			OAGCOBKEOAL__BackingField = value;
		}
	}

	public override FIEGMODNALK HEHPKOOKAIL => FIEGMODNALK.OnEnterBattleState;

	public override void Clear()
	{
		base.Clear();
		AJBJPODIJMM = false;
	}

	public void PKBKGFGNFBL(Unique KLEKEKBHFIK, bool PLGJHNBNIBC)
	{
		PGLIFEADPLM = KLEKEKBHFIK;
		CJFMKBOELMI = KLEKEKBHFIK;
		AJBJPODIJMM = PLGJHNBNIBC;
	}
}
