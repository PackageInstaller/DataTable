using System.Runtime.CompilerServices;

public struct FAFMKMPOGEA
{
	[CompilerGenerated]
	private readonly JCEGIGHMHKL BPIDOPKGMCK__BackingField;

	[CompilerGenerated]
	private readonly int NEEBBMGPBFL__BackingField;

	public JCEGIGHMHKL BFPDEPBEOAK
	{
		[CompilerGenerated]
		get
		{
			return BPIDOPKGMCK__BackingField;
		}
	}

	public int DNKINNAGKKE
	{
		[CompilerGenerated]
		get
		{
			return NEEBBMGPBFL__BackingField;
		}
	}

	public static FAFMKMPOGEA LIHJJMOOKNP => new FAFMKMPOGEA(JCEGIGHMHKL.All);

	public static FAFMKMPOGEA LPFMOGILJIM => new FAFMKMPOGEA(JCEGIGHMHKL.Half);

	public static FAFMKMPOGEA ADECPKMIBFI(int IMBDBDFDNLH)
	{
		return new FAFMKMPOGEA(JCEGIGHMHKL.Exact, IMBDBDFDNLH);
	}

	public FAFMKMPOGEA(JCEGIGHMHKL GDOKHMHOCKH, int IMBDBDFDNLH = 0)
	{
		BPIDOPKGMCK__BackingField = GDOKHMHOCKH;
		NEEBBMGPBFL__BackingField = IMBDBDFDNLH;
	}
}
