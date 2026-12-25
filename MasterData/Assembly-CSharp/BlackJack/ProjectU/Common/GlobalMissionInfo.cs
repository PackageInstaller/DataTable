using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GlobalMissionInfo : CacheObject
{
	[CompilerGenerated]
	private int _0024uKA;

	[CompilerGenerated]
	private int _0024UKA;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024uKA;
		}
		[CompilerGenerated]
		set
		{
			_0024uKA = value;
		}
	}

	public int Progress
	{
		[CompilerGenerated]
		get
		{
			return _0024UKA;
		}
		[CompilerGenerated]
		set
		{
			_0024UKA = value;
		}
	}

	public GlobalMissionInfo _0024akb()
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
