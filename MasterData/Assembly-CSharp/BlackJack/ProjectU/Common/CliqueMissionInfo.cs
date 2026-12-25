using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class CliqueMissionInfo
{
	[CompilerGenerated]
	private int _0024meA;

	[CompilerGenerated]
	private CliqueMissionState _0024MeA;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024meA;
		}
		[CompilerGenerated]
		set
		{
			_0024meA = value;
		}
	}

	public CliqueMissionState State
	{
		[CompilerGenerated]
		get
		{
			return _0024MeA;
		}
		[CompilerGenerated]
		set
		{
			_0024MeA = value;
		}
	}

	public CliqueMissionInfo(int p1, CliqueMissionState p2)
	{
		Id = p1;
		State = p2;
	}
}
