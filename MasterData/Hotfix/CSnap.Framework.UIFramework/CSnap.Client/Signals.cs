using System;

namespace CSnap.Client;

public static class Signals
{
	private static readonly SignalHub hub = new SignalHub();

	public static SType Get<SType>() where SType : ISignal, new()
	{
		return hub.Get<SType>();
	}

	public static void AddListenerToHash(string signalHash, Action handler)
	{
		hub.AddListenerToHash(signalHash, handler);
	}

	public static void RemoveListenerFromHash(string signalHash, Action handler)
	{
		hub.RemoveListenerFromHash(signalHash, handler);
	}
}
