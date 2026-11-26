using System;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

public class GraphEventBase<T>
{
	private event Action<T> _eventList;

	public void Register(Action<T> callback)
	{
		_eventList += callback;
	}

	public void UnRegister(Action<T> callback)
	{
		_eventList -= callback;
	}

	public void SendMessage(T data)
	{
		_eventList?.Invoke(data);
	}

	public void Clear()
	{
		_eventList = null;
	}
}
