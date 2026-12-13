using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class CardGuaranteeTimesInfo
{
	[CompilerGenerated]
	private int _0024QoA;

	[CompilerGenerated]
	private int _0024roA;

	[CompilerGenerated]
	private int _0024RoA;

	[CompilerGenerated]
	private int _0024soA;

	public int GuaranteedId
	{
		[CompilerGenerated]
		get
		{
			return _0024QoA;
		}
		[CompilerGenerated]
		set
		{
			_0024QoA = value;
		}
	}

	public int GuaranteedTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024roA;
		}
		[CompilerGenerated]
		set
		{
			_0024roA = value;
		}
	}

	public int CurSelectedTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024RoA;
		}
		[CompilerGenerated]
		set
		{
			_0024RoA = value;
		}
	}

	public int LoopTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024soA;
		}
		[CompilerGenerated]
		set
		{
			_0024soA = value;
		}
	}

	public bool _0024UKb()
	{
		return CurSelectedTimes >= GuaranteedTimes;
	}
}
