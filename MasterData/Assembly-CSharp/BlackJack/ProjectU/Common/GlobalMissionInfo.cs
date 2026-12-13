using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GlobalMissionInfo : CacheObject
{
	[CompilerGenerated]
	private int _0024bKA;

	[CompilerGenerated]
	private int _0024BKA;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024bKA;
		}
		[CompilerGenerated]
		set
		{
			_0024bKA = value;
		}
	}

	public int Progress
	{
		[CompilerGenerated]
		get
		{
			return _0024BKA;
		}
		[CompilerGenerated]
		set
		{
			_0024BKA = value;
		}
	}

	public GlobalMissionInfo _0024ujb()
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
