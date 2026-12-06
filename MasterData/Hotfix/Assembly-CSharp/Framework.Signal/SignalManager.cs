using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Framework.Signal;

public class SignalManager : IDisposable
{
	private Dictionary<string, object> _signalMap = new Dictionary<string, object>();

	public void Dispose()
	{
		_signalMap.Clear();
	}

	public void Subscribe<T>(T listener)
	{
		Get<T>().Subscribe(listener);
	}

	public void Unsubscribe<T>(T listener)
	{
		Get<T>().Unsubscribe(listener);
	}

	public T Find<T>()
	{
		return Get<T>().Handler;
	}

	public void RaiseAsync<T>(params object[] args)
	{
		GameMain.RunTask(Task_RaiseAsync<T>(args));
	}

	private Signal<T> Get<T>()
	{
		object value = null;
		string fullName = typeof(T).FullName;
		if (fullName != null && !_signalMap.TryGetValue(fullName, out value))
		{
			Signal<T> signal = new Signal<T>();
			_signalMap.set_Item(fullName, (object)signal);
			return signal;
		}
		return (Signal<T>)value;
	}

	private void Raise<T>(params object[] args)
	{
		Get<T>().Func?.DynamicInvoke(args);
	}

	private IEnumerator Task_RaiseAsync<T>(params object[] args)
	{
		yield return new WaitForEndOfFrame();
		Raise<T>(args);
	}
}
