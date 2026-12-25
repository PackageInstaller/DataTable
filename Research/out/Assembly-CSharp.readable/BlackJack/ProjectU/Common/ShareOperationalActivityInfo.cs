using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class ShareOperationalActivityInfo : OperationalActivityInfoBase
{
	[CompilerGenerated]
	private bool _0024VlA;

	public bool IsAlreadyShared
	{
		[CompilerGenerated]
		get
		{
			return _0024VlA;
		}
		[CompilerGenerated]
		set
		{
			_0024VlA = value;
		}
	}
}
