using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class UpdateCache<T> : CacheObject where T : class
{
	[CompilerGenerated]
	private T _0024QVA;

	public T Data
	{
		[CompilerGenerated]
		get
		{
			return _0024QVA;
		}
		[CompilerGenerated]
		set
		{
			_0024QVA = value;
		}
	}

	public UpdateCache(T _1)
	{
		Data = _1;
	}

	public bool _0024ZMb()
	{
		return Data != null;
	}

	public void _0024anb()
	{
		Data = null;
		Dirty = true;
	}
}
