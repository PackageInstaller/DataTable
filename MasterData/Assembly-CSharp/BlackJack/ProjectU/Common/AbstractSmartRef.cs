using System;

namespace BlackJack.ProjectU.Common;

[Serializable]
public abstract class AbstractSmartRef : ISmartRef, IDisposable
{
	public abstract void _0024hjd();

	public void _0024Hjd()
	{
		_0024ijd();
		SmartReferenceUtils._0024Zpb(this);
	}

	protected abstract void _0024ijd();

	public virtual void Dispose()
	{
	}
}
