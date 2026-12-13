using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GlobalMissionInfo : CacheObject
{
	[CompilerGenerated]
	private int _0024QJA;

	[CompilerGenerated]
	private int _0024rJA;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024QJA;
		}
		[CompilerGenerated]
		set
		{
			_0024QJA = value;
		}
	}

	public int Progress
	{
		[CompilerGenerated]
		get
		{
			return _0024rJA;
		}
		[CompilerGenerated]
		set
		{
			_0024rJA = value;
		}
	}

	public GlobalMissionInfo _0024Qjb()
	{
		return new GlobalMissionInfo
		{
			Id = Id,
			Progress = Progress
		};
	}

	public override string ToString()
	{
		return $"Id:{Id} Progress:{Progress}";
	}
}
