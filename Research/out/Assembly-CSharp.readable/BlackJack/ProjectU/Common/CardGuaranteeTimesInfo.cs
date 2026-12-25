using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class CardGuaranteeTimesInfo
{
	[CompilerGenerated]
	private int _0024upA;

	[CompilerGenerated]
	private int _0024UpA;

	[CompilerGenerated]
	private int _0024vpA;

	[CompilerGenerated]
	private int _0024VpA;

	public int GuaranteedId
	{
		[CompilerGenerated]
		get
		{
			return _0024upA;
		}
		[CompilerGenerated]
		set
		{
			_0024upA = value;
		}
	}

	public int GuaranteedTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024UpA;
		}
		[CompilerGenerated]
		set
		{
			_0024UpA = value;
		}
	}

	public int CurSelectedTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024vpA;
		}
		[CompilerGenerated]
		set
		{
			_0024vpA = value;
		}
	}

	public int LoopTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024VpA;
		}
		[CompilerGenerated]
		set
		{
			_0024VpA = value;
		}
	}

	public bool _0024eLb()
	{
		return CurSelectedTimes >= GuaranteedTimes;
	}
}
