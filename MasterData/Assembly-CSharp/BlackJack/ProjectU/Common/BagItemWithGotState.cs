using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BagItemWithGotState : BagItem
{
	[CompilerGenerated]
	private bool _0024YY;

	public bool IsGot
	{
		[CompilerGenerated]
		get
		{
			return _0024YY;
		}
		[CompilerGenerated]
		set
		{
			_0024YY = value;
		}
	}

	public BagItemWithGotState(BagItem _1, bool _1)
		: base(_1)
	{
		IsGot = _1;
	}
}
