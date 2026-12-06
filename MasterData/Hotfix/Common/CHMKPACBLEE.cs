using System.Runtime.CompilerServices;
using GF2.Battle.Meta;

[IEODEIBLCDF(CEHLJPFLKEE.OnDodgeHurt)]
internal class CHMKPACBLEE : ENBCHGELAGL
{
	[CompilerGenerated]
	private bool HNEDLLHHBJM__BackingField;

	public bool OLCGOKFCFAA
	{
		[CompilerGenerated]
		get
		{
			return HNEDLLHHBJM__BackingField;
		}
		[CompilerGenerated]
		set
		{
			HNEDLLHHBJM__BackingField = value;
		}
	}

	public override FIEGMODNALK HEHPKOOKAIL => FIEGMODNALK.OnDodgeHurt;

	public void PKBKGFGNFBL(Unique KLEKEKBHFIK, Unique GEEIOAEFEIG, bool PHFBFFCDNJF)
	{
		PGLIFEADPLM = KLEKEKBHFIK;
		CJFMKBOELMI = GEEIOAEFEIG;
		OLCGOKFCFAA = PHFBFFCDNJF;
	}

	public override void Clear()
	{
		base.Clear();
		OLCGOKFCFAA = false;
	}
}
