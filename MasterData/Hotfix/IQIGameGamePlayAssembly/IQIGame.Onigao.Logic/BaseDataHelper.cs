using System;

namespace IQIGame.Onigao.Logic;

public abstract class BaseDataHelper<T> : IDisposable
{
	public virtual void Dispose()
	{
	}

	public virtual bool IsMatch(T t)
	{
		return false;
	}
}
