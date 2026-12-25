using System;

namespace BlackJack.ProjectU.Common;

[Serializable]
public abstract class SafeAbstractSmartRef : ISmartRef, IDisposable
{
	public abstract void _0024jkd();

	public void _0024Jkd()
	{
		_0024Kkd();
		SmartReferenceUtils._0024Hqb(this);
	}

	protected abstract void _0024Kkd();

	public virtual void Dispose()
	{
	}
}
