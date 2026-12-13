using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class ShareOperationalActivityInfo : OperationalActivityInfoBase
{
	[CompilerGenerated]
	private bool _0024ClA;

	public bool IsAlreadyShared
	{
		[CompilerGenerated]
		get
		{
			return _0024ClA;
		}
		[CompilerGenerated]
		set
		{
			_0024ClA = value;
		}
	}
}
