using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class UpdateCache<T> : CacheObject where T : class
{
	[CompilerGenerated]
	private T _0024mwA;

	public T Data
	{
		[CompilerGenerated]
		get
		{
			return _0024mwA;
		}
		[CompilerGenerated]
		set
		{
			_0024mwA = value;
		}
	}

	public UpdateCache(T p1)
	{
		Data = p1;
	}

	public bool _0024FNb()
	{
		return Data != null;
	}

	public void _0024gNb()
	{
		Data = null;
		Dirty = true;
	}
}
