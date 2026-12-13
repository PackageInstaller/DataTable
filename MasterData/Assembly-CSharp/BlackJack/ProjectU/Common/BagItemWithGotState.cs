using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BagItemWithGotState : BagItem
{
	[CompilerGenerated]
	private bool _0024Bz;

	public bool IsGot
	{
		[CompilerGenerated]
		get
		{
			return _0024Bz;
		}
		[CompilerGenerated]
		set
		{
			_0024Bz = value;
		}
	}

	public BagItemWithGotState(BagItem _1, bool _1)
		: base(_1)
	{
		IsGot = _1;
	}
}
