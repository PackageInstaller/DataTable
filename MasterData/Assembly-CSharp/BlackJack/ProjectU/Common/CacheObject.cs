using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class CacheObject
{
	[CompilerGenerated]
	private bool _0024pVA;

	public bool Dirty
	{
		[CompilerGenerated]
		get
		{
			return _0024pVA;
		}
		[CompilerGenerated]
		set
		{
			_0024pVA = value;
		}
	}

	public CacheObject()
	{
		Dirty = false;
	}
}
