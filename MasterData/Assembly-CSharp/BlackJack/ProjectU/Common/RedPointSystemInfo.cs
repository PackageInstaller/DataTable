using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RedPointSystemInfo
{
	[CompilerGenerated]
	private RedPointCharSetUpInfo _0024yoA;

	[CompilerGenerated]
	private bool _0024YoA;

	public RedPointCharSetUpInfo CharsSetUpInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024yoA;
		}
		[CompilerGenerated]
		set
		{
			_0024yoA = value;
		}
	}

	public bool CharSetupInited
	{
		[CompilerGenerated]
		get
		{
			return _0024YoA;
		}
		[CompilerGenerated]
		set
		{
			_0024YoA = value;
		}
	}

	public RedPointSystemInfo()
	{
		CharSetupInited = false;
		CharsSetUpInfo = new RedPointCharSetUpInfo();
	}
}
