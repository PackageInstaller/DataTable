namespace Game.Base.EventDispatcher
{
	public class EventDispatcherSystem
	{
		private static EventDispatcherSystem _instance;

		private EventDispatcher dispatcher;

		public static EventDispatcherSystem Instance
		{
			get
			{
				if (_instance == null)
				{
					switch (0)
					{
					}
					_instance = new EventDispatcherSystem();
					((EventDispatcherSystem)(_instance)).Init((EventDispatcher)(new EventDispatcher()));
				}
				return _instance;
			}
		}

		public void Init(EventDispatcher d)
		{
			dispatcher = d;
		}

		public void RegisterEventGlobal<T>(Action<T> action)
		{
			dispatcher.RegisterEvent(action, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0);
		}

		public void UnRegisterEventGlobal<T>(Action<T> action)
		{
			dispatcher.UnRegister(action);
		}

		public void FireEventGlobal<T>(T evt)
		{
			dispatcher.FireEvent(evt);
		}

		public void RegisterEvent<T>(Entity entity, Action<T> action)
		{
			((Entity)(entity)).GetComponent<EventDispatcherComponent>()?.RegisterEvent(action, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0);
		}

		public void FireEvent<T>(Entity entity, T evt)
		{
			((Entity)(entity)).GetComponent<EventDispatcherComponent>()?.FireEvent(evt);
		}
	}
}
