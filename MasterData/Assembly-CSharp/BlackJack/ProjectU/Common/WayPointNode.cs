using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class WayPointNode
{
	[CompilerGenerated]
	private WayPointNode _0024ewA;

	[CompilerGenerated]
	private WayPointNode _0024EwA;

	public int WayPointId;

	public WayPointNode PrevNode
	{
		[CompilerGenerated]
		get
		{
			return _0024ewA;
		}
		[CompilerGenerated]
		set
		{
			_0024ewA = value;
		}
	}

	public WayPointNode NextNode
	{
		[CompilerGenerated]
		get
		{
			return _0024EwA;
		}
		[CompilerGenerated]
		set
		{
			_0024EwA = value;
		}
	}
}
