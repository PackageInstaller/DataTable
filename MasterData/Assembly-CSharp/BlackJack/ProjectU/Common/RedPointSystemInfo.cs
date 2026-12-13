using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RedPointSystemInfo
{
	[CompilerGenerated]
	private RedPointCharSetUpInfo _0024NNA;

	[CompilerGenerated]
	private bool _0024oNA;

	public RedPointCharSetUpInfo CharsSetUpInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024NNA;
		}
		[CompilerGenerated]
		set
		{
			_0024NNA = value;
		}
	}

	public bool CharSetupInited
	{
		[CompilerGenerated]
		get
		{
			return _0024oNA;
		}
		[CompilerGenerated]
		set
		{
			_0024oNA = value;
		}
	}

	public RedPointSystemInfo()
	{
		CharSetupInited = false;
		CharsSetUpInfo = new RedPointCharSetUpInfo();
	}
}
