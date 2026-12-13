using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class UpdateCache<T> : CacheObject where T : class
{
	[CompilerGenerated]
	private T _0024ZTA;

	public T Data
	{
		[CompilerGenerated]
		get
		{
			return _0024ZTA;
		}
		[CompilerGenerated]
		set
		{
			_0024ZTA = value;
		}
	}

	public UpdateCache(T _1)
	{
		Data = _1;
	}

	public bool _0024wMb()
	{
		return Data != null;
	}

	public void _0024WMb()
	{
		Data = null;
		Dirty = true;
	}
}
