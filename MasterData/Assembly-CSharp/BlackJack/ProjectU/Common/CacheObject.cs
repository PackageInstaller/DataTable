using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class CacheObject
{
	[CompilerGenerated]
	private bool _0024yTA;

	public bool Dirty
	{
		[CompilerGenerated]
		get
		{
			return _0024yTA;
		}
		[CompilerGenerated]
		set
		{
			_0024yTA = value;
		}
	}

	public CacheObject()
	{
		Dirty = false;
	}
}
