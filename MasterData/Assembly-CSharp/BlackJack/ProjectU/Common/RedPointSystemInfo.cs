using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RedPointSystemInfo
{
	[CompilerGenerated]
	private RedPointCharSetUpInfo _0024rOA;

	[CompilerGenerated]
	private bool _0024ROA;

	public RedPointCharSetUpInfo CharsSetUpInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024rOA;
		}
		[CompilerGenerated]
		set
		{
			_0024rOA = value;
		}
	}

	public bool CharSetupInited
	{
		[CompilerGenerated]
		get
		{
			return _0024ROA;
		}
		[CompilerGenerated]
		set
		{
			_0024ROA = value;
		}
	}

	public RedPointSystemInfo()
	{
		CharSetupInited = false;
		CharsSetUpInfo = new RedPointCharSetUpInfo();
	}
}
