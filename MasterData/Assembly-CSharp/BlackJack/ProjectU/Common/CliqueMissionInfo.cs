using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class CliqueMissionInfo
{
	[CompilerGenerated]
	private int _0024rDA;

	[CompilerGenerated]
	private CliqueMissionState _0024RDA;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024rDA;
		}
		[CompilerGenerated]
		set
		{
			_0024rDA = value;
		}
	}

	public CliqueMissionState State
	{
		[CompilerGenerated]
		get
		{
			return _0024RDA;
		}
		[CompilerGenerated]
		set
		{
			_0024RDA = value;
		}
	}

	public CliqueMissionInfo(int _1, CliqueMissionState _1)
	{
		Id = _1;
		State = _1;
	}
}
