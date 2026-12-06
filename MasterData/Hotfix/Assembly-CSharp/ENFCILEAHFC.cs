using System.Runtime.CompilerServices;
using CommonFrameWork;

public class ENFCILEAHFC : global::KMOMHLFNBFB<uint, ulong>
{
	private readonly uint AOKAECFAJOG;

	public ulong FMGBEOFMIDM;

	[CompilerGenerated]
	private int MDDGLBLMPKP__BackingField;

	public uint OMPKIALFHKL
	{
		get
		{
			if (AOKAECFAJOG != 0)
			{
				return Singleton<JPNCPBHPNLA>.Instance.PLKPHEPIFHK(AOKAECFAJOG);
			}
			return 0u;
		}
	}

	public int IILPPJKCLIO
	{
		[CompilerGenerated]
		get
		{
			return MDDGLBLMPKP__BackingField;
		}
		[CompilerGenerated]
		set
		{
			MDDGLBLMPKP__BackingField = value;
		}
	}

	public uint BJHIGAPDGBP => AOKAECFAJOG;

	public ulong ADFLCMPNINC => FMGBEOFMIDM;

	public override string ToString()
	{
		return $"<GunId:[{AOKAECFAJOG}], Point:[{FMGBEOFMIDM}]>";
	}

	public ENFCILEAHFC(uint GLMHFKJLMDP, ulong PLBJLNMMDCI, uint LLHOLOLDGHL)
	{
		AOKAECFAJOG = GLMHFKJLMDP;
		FMGBEOFMIDM = PLBJLNMMDCI;
		IILPPJKCLIO = (int)LLHOLOLDGHL;
	}
}
