using System;
using System.Collections.Generic;
using UnityEngine;

namespace CSnap.Client;

public class SignalHub
{
	private Dictionary<Type, ISignal> signals = new Dictionary<Type, ISignal>();

	public SType Get<SType>() where SType : ISignal, new()
	{
		Type typeFromHandle = typeof(SType);
		if (signals.TryGetValue(typeFromHandle, out var value))
		{
			return (SType)value;
		}
		return (SType)Bind(typeFromHandle);
	}

	public void AddListenerToHash(string signalHash, Action handler)
	{
		ISignal signalByHash = GetSignalByHash(signalHash);
		if (signalByHash != null && signalByHash is ASignal)
		{
			(signalByHash as ASignal).AddListener(handler);
		}
	}

	public void RemoveListenerFromHash(string signalHash, Action handler)
	{
		ISignal signalByHash = GetSignalByHash(signalHash);
		if (signalByHash != null && signalByHash is ASignal)
		{
			(signalByHash as ASignal).RemoveListener(handler);
		}
	}

	private ISignal Bind(Type signalType)
	{
		if (signals.TryGetValue(signalType, out var value))
		{
			Debug.LogError($"Signal already registered for type {signalType.ToString()}");
			return value;
		}
		value = (ISignal)Activator.CreateInstance(signalType);
		signals.Add(signalType, value);
		return value;
	}

	private ISignal Bind<T>() where T : ISignal, new()
	{
		return Bind(typeof(T));
	}

	private ISignal GetSignalByHash(string signalHash)
	{
		foreach (ISignal value in signals.Values)
		{
			if (value.Hash == signalHash)
			{
				return value;
			}
		}
		return null;
	}
}
