using System;

namespace BlackJack.ProjectU.Common;

[Serializable]
public abstract class SafeAbstractSmartRef : ISmartRef, IDisposable
{
	public abstract void _0024fEd();

	public void _0024FEd()
	{
		_0024GEd();
		SmartReferenceUtils._0024Wpb(this);
	}

	protected abstract void _0024GEd();

	public virtual void Dispose()
	{
	}
}
