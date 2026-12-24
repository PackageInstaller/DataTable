namespace Slate.ActionClips
{
	public abstract class DispatchEventClip<TEvent> : DispatchEventClipBase where TEvent : struct
	{
		public TEvent EventParam;

		protected override void OnEnter()
		{
			((Slate.ActionClip)(this)).OnEnter();
			Dispatch();
		}

		protected virtual void Dispatch()
		{
			if (YIUIComponent.ClientScene == null)
			{
				return;
			}
			EEventType eventType = EventType;
			if (eventType != (EEventType)(1))
			{
				if (eventType == (EEventType)2 && ET.Singleton<ET.EventSystem>.Instance != null)
				{
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					ET.Scene clientScene = YIUIComponent.ClientScene;
					TEvent eventParam = EventParam;
					TraceRt.ViewEnter((503061609));
					ETTask eTTask = eventSystem.PublishAsync(clientScene, eventParam);
					TraceRt.ViewExit();
					((ETTask)(eTTask)).Coroutine();
				}
			}
			else
			{
				((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>()?.Dispatch(EventParam);
			}
		}
	}
}
