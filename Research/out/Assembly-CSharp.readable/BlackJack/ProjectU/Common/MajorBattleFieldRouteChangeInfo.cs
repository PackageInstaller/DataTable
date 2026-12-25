using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public sealed class MajorBattleFieldRouteChangeInfo
{
	[CompilerGenerated]
	private int _0024tjb;

	[CompilerGenerated]
	private int _0024Tjb;

	[CompilerGenerated]
	private MajorBattleFieldRouteConnectivityConfig _0024ujb;

	[CompilerGenerated]
	private MajorBattleFieldRouteConnectivityConfig _0024Ujb;

	public int RouteId
	{
		[CompilerGenerated]
		get
		{
			return _0024tjb;
		}
		[CompilerGenerated]
		set
		{
			_0024tjb = value;
		}
	}

	public int EventId
	{
		[CompilerGenerated]
		get
		{
			return _0024Tjb;
		}
		[CompilerGenerated]
		set
		{
			_0024Tjb = value;
		}
	}

	public MajorBattleFieldRouteConnectivityConfig OldDirection
	{
		[CompilerGenerated]
		get
		{
			return _0024ujb;
		}
		[CompilerGenerated]
		set
		{
			_0024ujb = value;
		}
	}

	public MajorBattleFieldRouteConnectivityConfig NewDirection
	{
		[CompilerGenerated]
		get
		{
			return _0024Ujb;
		}
		[CompilerGenerated]
		set
		{
			_0024Ujb = value;
		}
	}
}
