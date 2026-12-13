using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class CliqueMissionInfo
{
	[CompilerGenerated]
	private int _0024uDA;

	[CompilerGenerated]
	private CliqueMissionState _0024UDA;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024uDA;
		}
		[CompilerGenerated]
		set
		{
			_0024uDA = value;
		}
	}

	public CliqueMissionState State
	{
		[CompilerGenerated]
		get
		{
			return _0024UDA;
		}
		[CompilerGenerated]
		set
		{
			_0024UDA = value;
		}
	}

	public CliqueMissionInfo(int _1, CliqueMissionState _1)
	{
		Id = _1;
		State = _1;
	}
}
