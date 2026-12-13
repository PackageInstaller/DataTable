using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class WayPointNode
{
	[CompilerGenerated]
	private WayPointNode _0024nuA;

	[CompilerGenerated]
	private WayPointNode _0024NuA;

	public int WayPointId;

	public WayPointNode PrevNode
	{
		[CompilerGenerated]
		get
		{
			return _0024nuA;
		}
		[CompilerGenerated]
		set
		{
			_0024nuA = value;
		}
	}

	public WayPointNode NextNode
	{
		[CompilerGenerated]
		get
		{
			return _0024NuA;
		}
		[CompilerGenerated]
		set
		{
			_0024NuA = value;
		}
	}
}
