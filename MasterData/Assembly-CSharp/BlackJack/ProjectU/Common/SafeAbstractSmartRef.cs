using System;

namespace BlackJack.ProjectU.Common;

[Serializable]
public abstract class SafeAbstractSmartRef : ISmartRef, IDisposable
{
	public abstract void _0024hjd();

	public void _0024Hjd()
	{
		_0024Ijd();
		SmartReferenceUtils._0024aPb(this);
	}

	protected abstract void _0024Ijd();

	public virtual void Dispose()
	{
	}
}
