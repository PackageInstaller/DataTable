using System.Runtime.CompilerServices;

public sealed class JCEEGBFFOHL
{
	[CompilerGenerated]
	private readonly uint MHMKNKEHHPN__BackingField;

	[CompilerGenerated]
	private int FNDDKMCFKFH__BackingField;

	public uint HFECNFHCGGM
	{
		[CompilerGenerated]
		get
		{
			return MHMKNKEHHPN__BackingField;
		}
	}

	public int PLOJGEPEHHL
	{
		[CompilerGenerated]
		get
		{
			return FNDDKMCFKFH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FNDDKMCFKFH__BackingField = value;
		}
	}

	public JCEEGBFFOHL(uint KOKKEMABOMA, int CCFNJIAIHMB)
	{
		MHMKNKEHHPN__BackingField = KOKKEMABOMA;
		PLOJGEPEHHL = CCFNJIAIHMB;
	}

	public void OOGLEBGMADC(int CCFNJIAIHMB)
	{
		long num = (long)PLOJGEPEHHL + (long)CCFNJIAIHMB;
		PLOJGEPEHHL = (int)((num > int.MaxValue) ? int.MaxValue : num);
	}
}
