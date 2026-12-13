using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class CardGuaranteeTimesInfo
{
	[CompilerGenerated]
	private int _0024bpA;

	[CompilerGenerated]
	private int _0024BpA;

	[CompilerGenerated]
	private int _0024cpA;

	[CompilerGenerated]
	private int _0024CpA;

	public int GuaranteedId
	{
		[CompilerGenerated]
		get
		{
			return _0024bpA;
		}
		[CompilerGenerated]
		set
		{
			_0024bpA = value;
		}
	}

	public int GuaranteedTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024BpA;
		}
		[CompilerGenerated]
		set
		{
			_0024BpA = value;
		}
	}

	public int CurSelectedTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024cpA;
		}
		[CompilerGenerated]
		set
		{
			_0024cpA = value;
		}
	}

	public int LoopTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024CpA;
		}
		[CompilerGenerated]
		set
		{
			_0024CpA = value;
		}
	}

	public bool _0024yKb()
	{
		return CurSelectedTimes >= GuaranteedTimes;
	}
}
