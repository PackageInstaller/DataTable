using System;

namespace IQIGame.Onigao.GamePlay;

public abstract class TObject : IDisposable
{
	public virtual void Dispose()
	{
		OnDispose();
	}

	protected abstract void OnDispose();
}
