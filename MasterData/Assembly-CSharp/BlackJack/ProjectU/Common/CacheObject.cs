using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class CacheObject
{
	[CompilerGenerated]
	private bool _0024KwA;

	public bool Dirty
	{
		[CompilerGenerated]
		get
		{
			return _0024KwA;
		}
		[CompilerGenerated]
		set
		{
			_0024KwA = value;
		}
	}

	public CacheObject()
	{
		Dirty = false;
	}
}
