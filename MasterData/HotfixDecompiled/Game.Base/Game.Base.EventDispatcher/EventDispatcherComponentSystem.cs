namespace Game.Base.EventDispatcher
{
	public static class EventDispatcherComponentSystem
	{
		private sealed class ClearViewInvoker : IPresentationCommandInvoker
		{
			public static readonly ClearViewInvoker Instance = new ClearViewInvoker();

			public void Execute(object target, object argument, long extra)
			{
				((EventDispatcher)((EventDispatcher)target)).ClearViewEvents();
			}
		}

		[EntitySystem]
		public class Game_Base_EventDispatcher_EventDispatcherComponent_DestroySystem : DestroySystem<EventDispatcherComponent>
		{
			protected override void Destroy(EventDispatcherComponent self)
			{
				EventDispatcherComponentSystem.Destroy((EventDispatcherComponent)(self));
			}
		}

		[EntitySystem]
		public class Game_Base_EventDispatcher_EventDispatcherComponent_ResetSystem : ResetSystem<EventDispatcherComponent>
		{
			protected override void Reset(EventDispatcherComponent self)
			{
				EventDispatcherComponentSystem.Reset((EventDispatcherComponent)(self));
			}
		}

		[EntitySystem]
		private static void Destroy(this EventDispatcherComponent self)
		{
			EventDispatcherComponentSystem.DisposeDispatcher((EventDispatcherComponent)(self));
		}

		[EntitySystem]
		private static void Reset(this EventDispatcherComponent self)
		{
			EventDispatcherComponentSystem.DisposeDispatcher((EventDispatcherComponent)(self));
		}

		private unsafe static void DisposeDispatcher(EventDispatcherComponent self)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!ThreadBoundary.IsWorkerThread()) ? 0 : 2);
					break;
				case 0:
				{
					EventDispatcher eventDispatcher2 = ((EventDispatcherComponent)(self)).Dispatcher;
					((EventDispatcher)(eventDispatcher2)).ClearViewEvents();
					((EventDispatcher)(eventDispatcher2)).ClearLogicEvents();
					return;
				}
				case 2:
				{
					EventDispatcher eventDispatcher = ((EventDispatcherComponent)(self)).Dispatcher;
					((EventDispatcher)(eventDispatcher)).ClearLogicEvents();
					PresentationCommand presentationCommand = PresentationCommand.FromInvoker((IPresentationCommandInvoker)(ClearViewInvoker.Instance), (eventDispatcher), (null), (0));
					BattlePresentationDispatch.DispatchCommand(in *(PresentationCommand*)((UIntPtr)(&presentationCommand)), (((byte)(1))) != 0);
					return;
				}
				}
			}
		}

		public static void UnRegisterEvent<T>(this EventDispatcherComponent self, Type eventType, Action<T> listener)
		{
			if (self == null)
			{
				return;
			}
			if (ThreadBoundary.IsWorkerThread())
			{
				((EventDispatcher)(((EventDispatcherComponent)(self)).Dispatcher)).UnRegisterLogicEvent((Type)(eventType), (Delegate)(listener));
				return;
			}
			((EventDispatcherComponent)(self)).Dispatcher.UnRegisterEvent(eventType, listener);
			if (ThreadBoundary.DeferMainPresentationEnabled)
			{
				((EventDispatcher)(((EventDispatcherComponent)(self)).Dispatcher)).UnRegisterLogicEvent((Type)(eventType), (Delegate)(listener));
			}
		}

		public static void UnRegisterEvent<T>(this EventDispatcherComponent self, Action<T> listener)
		{
			if (self == null)
			{
				return;
			}
			if (ThreadBoundary.IsWorkerThread())
			{
				((EventDispatcherComponent)(self)).Dispatcher.UnRegisterLogicEvent(listener);
				return;
			}
			((EventDispatcherComponent)(self)).Dispatcher.UnRegisterEvent(listener);
			if (ThreadBoundary.DeferMainPresentationEnabled)
			{
				((EventDispatcherComponent)(self)).Dispatcher.UnRegisterLogicEvent(listener);
			}
		}

		public static void UnRegisterEvent<T>(this EventDispatcherComponent self, Action listener)
		{
			if (self == null)
			{
				return;
			}
			if (ThreadBoundary.IsWorkerThread())
			{
				((EventDispatcherComponent)(self)).Dispatcher.UnRegisterLogicEvent<T>(listener);
				return;
			}
			((EventDispatcherComponent)(self)).Dispatcher.UnRegisterEvent<T>(listener);
			if (ThreadBoundary.DeferMainPresentationEnabled)
			{
				((EventDispatcherComponent)(self)).Dispatcher.UnRegisterLogicEvent<T>(listener);
			}
		}

		public static void UnRegisterLogicEvent<T>(this EventDispatcherComponent self, Action<T> listener)
		{
			if (self != null)
			{
				((EventDispatcherComponent)(self)).UnRegisterLogicEvent((Type)(typeof(T)), (Delegate)(listener));
			}
		}

		public static void UnRegisterLogicEvent<T>(this EventDispatcherComponent self, Action listener)
		{
			if (self != null)
			{
				((EventDispatcherComponent)(self)).UnRegisterLogicEvent((Type)(typeof(T)), (Delegate)(listener));
			}
		}

		public static void UnRegisterEventWithResult<T>(this EventDispatcherComponent self, EventDispatcherParamDelegate<T> listener)
		{
			EventDispatcherComponentSystem.EnsureSynchronousResultDispatchAllowed((Type)(typeof(T)));
			if (self != null)
			{
				((EventDispatcherComponent)(self)).Dispatcher.UnRegisterEventWithResult(listener);
			}
		}

		internal static void EnsureSynchronousResultDispatchAllowed(Type eventType)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (ThreadBoundary.IsHostWorkerThread())
					{
						break;
					}
					return;
				case 0:
					throw new InvalidOperationException("Result-bearing dispatcher event cannot cross the battle thread boundary: " + eventType.FullName);
				}
				num = 0;
			}
		}
	}
}
