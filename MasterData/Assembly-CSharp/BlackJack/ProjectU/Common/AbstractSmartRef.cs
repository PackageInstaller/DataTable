using System;

namespace BlackJack.ProjectU.Common;

[Serializable]
public abstract class AbstractSmartRef : ISmartRef, IDisposable
{
	public abstract void _0024fEd();

	public void _0024FEd()
	{
		_0024gEd();
		SmartReferenceUtils._0024wpb(this);
	}

	protected abstract void _0024gEd();

	public virtual void Dispose()
	{
	}
}
