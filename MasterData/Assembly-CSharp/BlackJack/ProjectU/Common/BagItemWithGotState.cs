using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BagItemWithGotState : BagItem
{
	[CompilerGenerated]
	private bool _0024sz;

	public bool IsGot
	{
		[CompilerGenerated]
		get
		{
			return _0024sz;
		}
		[CompilerGenerated]
		set
		{
			_0024sz = value;
		}
	}

	public BagItemWithGotState(BagItem p1, bool p2)
		: base(p1)
	{
		IsGot = p2;
	}
}
