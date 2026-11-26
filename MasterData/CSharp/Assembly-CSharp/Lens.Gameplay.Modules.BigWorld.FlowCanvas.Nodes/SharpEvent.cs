using System.Reflection;
using Lens.Gameplay.Modules.BigWorld.CanvasCore;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

public abstract class SharpEvent
{
	public object instance { get; private set; }

	public EventInfo eventInfo { get; private set; }

	public static SharpEvent Create(EventInfo eventInfo)
	{
		if (eventInfo == null)
		{
			return null;
		}
		SharpEvent sharpEvent = (SharpEvent)typeof(SharpEvent<>).RTMakeGenericType(eventInfo.EventHandlerType).CreateObjectUninitialized();
		sharpEvent.eventInfo = eventInfo;
		return sharpEvent;
	}

	public void SetInstance(object instance)
	{
		this.instance = instance;
	}

	public void StartListening(ReflectedDelegateEvent reflectedEvent, ReflectedDelegateEvent.DelegateEventCallback callback)
	{
		if (reflectedEvent != null && callback != null)
		{
			reflectedEvent.Add(callback);
			eventInfo.AddEventHandler(instance, reflectedEvent.AsDelegate());
		}
	}

	public void StopListening(ReflectedDelegateEvent reflectedEvent, ReflectedDelegateEvent.DelegateEventCallback callback)
	{
		if (reflectedEvent != null && callback != null)
		{
			reflectedEvent.Remove(callback);
			eventInfo.RemoveEventHandler(instance, reflectedEvent.AsDelegate());
		}
	}
}
public class SharpEvent<T> : SharpEvent
{
}
