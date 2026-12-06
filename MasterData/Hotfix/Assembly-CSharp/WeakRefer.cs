using System;

public class WeakRefer<T> where T : class
{
	private WeakReference _innerObj;

	public WeakRefer()
	{
		_innerObj = null;
	}

	public WeakRefer(object obj)
	{
		Set(obj);
	}

	public static implicit operator T(WeakRefer<T> data)
	{
		return data.Get();
	}

	public T Get()
	{
		T result = null;
		if (_innerObj?.Target != null)
		{
			return _innerObj.Target as T;
		}
		return result;
	}

	public void Set(object obj)
	{
		_innerObj = new WeakReference(obj);
	}

	public bool IsNull()
	{
		return Get() == null;
	}
}
