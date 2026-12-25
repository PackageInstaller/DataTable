using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class WayPointNode
{
	[CompilerGenerated]
	private WayPointNode _0024ZwA;

	[CompilerGenerated]
	private WayPointNode _0024aWA;

	public int WayPointId;

	public WayPointNode PrevNode
	{
		[CompilerGenerated]
		get
		{
			return _0024ZwA;
		}
		[CompilerGenerated]
		set
		{
			_0024ZwA = value;
		}
	}

	public WayPointNode NextNode
	{
		[CompilerGenerated]
		get
		{
			return _0024aWA;
		}
		[CompilerGenerated]
		set
		{
			_0024aWA = value;
		}
	}
}
