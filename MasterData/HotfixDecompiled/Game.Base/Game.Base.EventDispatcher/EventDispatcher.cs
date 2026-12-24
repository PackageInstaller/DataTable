namespace Game.Base.EventDispatcher
{
	public class EventDispatcher
	{
		private readonly Dictionary<Type, List<EventListenerInfo>> EventsMap = new Dictionary<Type, List<EventListenerInfo>>();

		private readonly Dictionary<Type, List<EventListenerInfo>> logicEventsMap = new Dictionary<Type, List<EventListenerInfo>>();

		private readonly object logicEventsGate = new object();

		public bool HasLogicListeners
		{
			get
			{
				switch (0)
				{
				default:
				{
					object obj = logicEventsGate;
					bool lockTaken = (byte)(0) != 0;
					try
					{
						switch (0)
						{
						default:
							System.Threading.Monitor.Enter(obj, ref lockTaken);
							return logicEventsMap.Count > ExprUtility.Multiply((-1691519837), (0));
						}
					}
					finally
					{
						if (lockTaken)
						{
							System.Threading.Monitor.Exit(obj);
						}
					}
				}
				}
			}
		}

		public void Dispose()
		{
			((EventDispatcher)(this)).ClearViewEvents();
			((EventDispatcher)(this)).ClearLogicEvents();
		}

		public void ClearViewEvents()
		{
			EventsMap.Clear();
		}

		public void ClearLogicEvents()
		{
			switch (0)
			{
			}
			object obj = logicEventsGate;
			bool lockTaken = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			try
			{
				switch (0)
				{
				}
				System.Threading.Monitor.Enter(obj, ref lockTaken);
				logicEventsMap.Clear();
			}
			finally
			{
				if (lockTaken)
				{
					System.Threading.Monitor.Exit(obj);
				}
			}
		}

		public void RegisterEvent<T>(Action<T> listener, bool bInsertFront = false)
		{
			if (bInsertFront)
			{
				((EventDispatcher)(this)).RegisterEvent((Type)(typeof(T)), (Delegate)(listener), (2147483647), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
			}
			else
			{
				((EventDispatcher)(this)).RegisterEvent((Type)(typeof(T)), (Delegate)(listener), (-2147483648), (((byte)(0))) != 0);
			}
		}

		public void RegisterEventWithResult<T>(EventDispatcherParamDelegate<T> listener, bool bInsertFront = false)
		{
			if (bInsertFront)
			{
				((EventDispatcher)(this)).RegisterEvent((Type)(typeof(T)), (Delegate)(listener), (ExprUtility.Multiply((1818923289), (1456587991))), (((byte)(1))) != 0);
			}
			else
			{
				((EventDispatcher)(this)).RegisterEvent((Type)(typeof(T)), (Delegate)(listener), (-2147483648), (((byte)(0))) != 0);
			}
		}

		public void RegisterEvent<T>(Action listener, bool bInsertFront = false)
		{
			if (bInsertFront)
			{
				((EventDispatcher)(this)).RegisterEvent((Type)(typeof(T)), (Delegate)(listener), (2147483647), (((byte)(1))) != 0);
			}
			else
			{
				((EventDispatcher)(this)).RegisterEvent((Type)(typeof(T)), (Delegate)(listener), (-2147483648), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			}
		}

		public void RegisterEvent(Type eventType, Delegate listener, int priority = int.MinValue, bool bInsertFront = false)
		{
			((EventDispatcher)(this)).RegisterEvent((Dictionary<Type, List<EventListenerInfo>>)(EventsMap), (Type)(eventType), (Delegate)(listener), (priority), ((bInsertFront ? ((byte)1) : ((byte)0))) != 0);
		}

		public void RegisterLogicEvent<T>(Action<T> listener, bool bInsertFront = false)
		{
			((EventDispatcher)(this)).RegisterLogicEvent((Type)(typeof(T)), (Delegate)(listener), (bInsertFront ? ExprUtility.Multiply((1818923289), (1456587991)) : -2147483648), ((bInsertFront ? ((byte)1) : ((byte)0))) != 0);
		}

		public void RegisterLogicEvent<T>(Action listener, bool bInsertFront = false)
		{
			((EventDispatcher)(this)).RegisterLogicEvent((Type)(typeof(T)), (Delegate)(listener), (bInsertFront ? ExprUtility.Multiply((1818923289), (1456587991)) : -2147483648), ((bInsertFront ? ((byte)1) : ((byte)0))) != 0);
		}

		public void RegisterLogicEvent(Type eventType, Delegate listener, int priority = int.MinValue, bool bInsertFront = false)
		{
			switch (0)
			{
			}
			object obj = logicEventsGate;
			bool lockTaken = (byte)(0) != 0;
			try
			{
				switch (0)
				{
				}
				System.Threading.Monitor.Enter(obj, ref lockTaken);
				((EventDispatcher)(this)).RegisterEvent((Dictionary<Type, List<EventListenerInfo>>)(logicEventsMap), (Type)(eventType), (Delegate)(listener), (priority), ((bInsertFront ? ((byte)1) : ((byte)0))) != 0);
			}
			finally
			{
				if (lockTaken)
				{
					System.Threading.Monitor.Exit(obj);
				}
			}
		}

		private void RegisterEvent(Dictionary<Type, List<EventListenerInfo>> eventsMap, Type eventType, Delegate listener, int priority, bool bInsertFront)
		{
			if ((object)listener == null)
			{
				return;
			}
			int num = 6;
			List<EventListenerInfo> value = default;
			int num2 = default;
			EventListenerInfo eventListenerInfo2 = default;
			int count = default;
			EventListenerInfo eventListenerInfo = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					num = ((!(value[num2].listener == listener)) ? 7 : 4);
					break;
				case 11:
					eventListenerInfo2 = null;
					num2 = 0;
					count = value.Count;
					goto IL_0119;
				case 8:
					eventListenerInfo2.invalid = (byte)(1) != 0;
					value.RemoveAt(num2);
					goto IL_0180;
				case 4:
					eventListenerInfo2 = value[num2];
					goto IL_0131;
				case 3:
					if (eventListenerInfo2.priority == priority)
					{
						return;
					}
					num = 8;
					break;
				case 5:
					((EventDispatcher)(this)).InsertFront((List<EventListenerInfo>)(value), (EventListenerInfo)(eventListenerInfo));
					return;
				case 2:
					eventListenerInfo = new EventListenerInfo(listener, priority);
					eventListenerInfo.invalid = (byte)(0) != 0;
					num = (bInsertFront ? 5 : 10);
					break;
				case 1:
					if (num2 < count)
					{
						num = 9;
						break;
					}
					goto IL_0131;
				default:
					value = null;
					eventsMap.TryGetValue(eventType, out value);
					if (value == null)
					{
						num = 0;
						break;
					}
					goto IL_010d;
				case 0:
					value = (eventsMap[eventType] = new List<EventListenerInfo>());
					goto IL_010d;
				case 7:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0119;
				case 10:
					{
						((EventDispatcher)(this)).InsertBack((List<EventListenerInfo>)(value), (EventListenerInfo)(eventListenerInfo));
						return;
					}
					IL_010d:
					num = 11;
					break;
					IL_0180:
					num = 2;
					break;
					IL_0119:
					num = 1;
					break;
					IL_0131:
					if (eventListenerInfo2 != null)
					{
						num = 3;
						break;
					}
					goto IL_0180;
				}
			}
		}

		private void InsertFront(List<EventListenerInfo> listeners, EventListenerInfo listener)
		{
			int num = 0;
			int num2 = default;
			int num3 = default;
			int count = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = -1;
					num3 = 0;
					count = listeners.Count;
					goto IL_0089;
				case 6:
					listeners.Add(listener);
					return;
				case 5:
					num = ((num2 == -1) ? 6 : 4);
					break;
				case 1:
					num = ((listeners[num3].priority > listener.priority) ? 7 : 3);
					break;
				case 7:
					num3 += 1;
					goto IL_0089;
				case 2:
					if (num3 >= count)
					{
						goto IL_009a;
					}
					num = 1;
					break;
				case 3:
					num2 = num3;
					goto IL_009a;
				case 4:
					{
						listeners.Insert(num2, listener);
						return;
					}
					IL_009a:
					num = 5;
					break;
					IL_0089:
					num = 2;
					break;
				}
			}
		}

		private void InsertBack(List<EventListenerInfo> listeners, EventListenerInfo listener)
		{
			int num = 3;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					num = ((num2 == -1) ? 0 : 5);
					break;
				case 1:
					if (num3 < 0)
					{
						goto IL_0086;
					}
					num = 2;
					break;
				default:
					num2 = -1;
					num3 = ExprUtility.Subtract((listeners.Count), (1));
					goto IL_00d0;
				case 4:
					num2 = num3;
					goto IL_0086;
				case 0:
					listeners.Insert(0, listener);
					return;
				case 2:
					num = ((listeners[num3].priority >= listener.priority) ? 4 : 6);
					break;
				case 6:
					num3 -= 1;
					goto IL_00d0;
				case 5:
					{
						listeners.Insert(num2 + (1), listener);
						return;
					}
					IL_0086:
					num = 7;
					break;
					IL_00d0:
					num = 1;
					break;
				}
			}
		}

		public void UnRegisterEvent(Type eventType, Action listener)
		{
			EventDispatcher.UnRegisterEvent((Dictionary<Type, List<EventListenerInfo>>)(EventsMap), (Type)(eventType), (Delegate)(listener));
		}

		public void UnRegisterEvent<T>(Type eventType, Action<T> listener)
		{
			EventDispatcher.UnRegisterEvent((Dictionary<Type, List<EventListenerInfo>>)(EventsMap), (Type)(eventType), (Delegate)(listener));
		}

		public void UnRegisterEvent<T>(Action<T> listener)
		{
			EventDispatcher.UnRegisterEvent((Dictionary<Type, List<EventListenerInfo>>)(EventsMap), (Type)(typeof(T)), (Delegate)(listener));
		}

		public void UnRegisterLogicEvent(Type eventType, Delegate listener)
		{
			switch (0)
			{
			}
			object obj = logicEventsGate;
			bool lockTaken = (byte)(0) != 0;
			try
			{
				switch (0)
				{
				}
				System.Threading.Monitor.Enter(obj, ref lockTaken);
				EventDispatcher.UnRegisterEvent((Dictionary<Type, List<EventListenerInfo>>)(logicEventsMap), (Type)(eventType), (Delegate)(listener));
			}
			finally
			{
				if (lockTaken)
				{
					System.Threading.Monitor.Exit(obj);
				}
			}
		}

		public void UnRegisterLogicEvent<T>(Action<T> listener)
		{
			((EventDispatcher)(this)).UnRegisterLogicEvent((Type)(typeof(T)), (Delegate)(listener));
		}

		public void UnRegisterLogicEvent<T>(Action listener)
		{
			((EventDispatcher)(this)).UnRegisterLogicEvent((Type)(typeof(T)), (Delegate)(listener));
		}

		private static void UnRegisterEvent(Dictionary<Type, List<EventListenerInfo>> eventsMap, Type eventType, Delegate listener)
		{
			if ((object)listener == null)
			{
				return;
			}
			int num = 6;
			int num2 = default;
			List<EventListenerInfo> value = default;
			EventListenerInfo eventListenerInfo = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (num2 >= value.Count)
					{
						goto IL_010c;
					}
					num = 1;
					break;
				case 1:
					eventListenerInfo = value[num2];
					num = ((!eventListenerInfo.listener.Equals(listener)) ? 2 : 0);
					break;
				case 7:
					if (value.Count == 0)
					{
						num = 4;
						break;
					}
					return;
				case 4:
					eventsMap.Remove(eventType);
					return;
				case 3:
					num2 = 0;
					goto IL_0101;
				case 2:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0101;
				case 0:
					eventListenerInfo.invalid = (byte)(1) != 0;
					value.RemoveAt(num2);
					goto IL_010c;
				default:
					{
						if (!eventsMap.TryGetValue(eventType, out value))
						{
							return;
						}
						num = 3;
						break;
					}
					IL_0101:
					num = 5;
					break;
					IL_010c:
					num = 7;
					break;
				}
			}
		}

		public void UnRegisterEvent<T>(Action listener)
		{
			EventDispatcher.UnRegisterEvent((Dictionary<Type, List<EventListenerInfo>>)(EventsMap), (Type)(typeof(T)), (Delegate)(listener));
		}

		public void UnRegisterEventWithResult<T>(EventDispatcherParamDelegate<T> listener)
		{
			Type typeFromHandle = typeof(T);
			List<EventListenerInfo> value = null;
			EventsMap.TryGetValue(typeFromHandle, out value);
			if (value == null)
			{
				return;
			}
			int i = 0;
			for (int count = value.Count; i < count; i += 1)
			{
				EventListenerInfo eventListenerInfo = value[i];
				if (eventListenerInfo.listener.Equals(listener))
				{
					eventListenerInfo.invalid = (byte)(1) != 0;
					value.Remove(eventListenerInfo);
					break;
				}
			}
			if (value.Count == 0)
			{
				EventsMap.Remove(typeFromHandle);
			}
		}

		private static string ActionName(Delegate action)
		{
			if ((object)action != null)
			{
				return 0 switch
				{
					_ => ZString.Concat((string)("Event:"), (MethodInfo)(action.Method)), 
				};
			}
			return "undefine action";
		}

		public void FireEvent<T>(T evt)
		{
			if (ThreadBoundary.IsHostWorkerThread())
			{
				throw new InvalidOperationException("Raw EventDispatcher.FireEvent cannot run on battle worker: " + typeof(T).FullName);
			}
			AutoTestEventHook.Notify(evt, "EventDispatcher");
			FireEventMap(EventsMap, evt);
			if (!LogicListenerGate.IsOwnedElsewhere)
			{
				FireEventMap(logicEventsMap, evt, logicEventsGate);
			}
		}

		public void FireViewEvent<T>(T evt)
		{
			AutoTestEventHook.Notify(evt, "EventDispatcher");
			FireEventMap(EventsMap, evt);
		}

		public void FireLogicEvent<T>(T evt)
		{
			AutoTestEventHook.Notify(evt, "EventDispatcher.Logic");
			FireEventMap(logicEventsMap, evt, logicEventsGate);
		}

		private void FireEventMap<T>(Dictionary<Type, List<EventListenerInfo>> eventsMap, T evt)
		{
			FireEventMap(eventsMap, evt, null);
		}

		private unsafe void FireEventMap<T>(Dictionary<Type, List<EventListenerInfo>> eventsMap, T evt, object copyGate)
		{
			Type typeFromHandle = typeof(T);
			List<EventListenerInfo> list = default;
			using (ListPool<EventListenerInfo>.Get(out *(List<EventListenerInfo>*)((UIntPtr)(&list))))
			{
				list.Clear();
				if (copyGate == null)
				{
					if (eventsMap.TryGetValue(typeFromHandle, out var value) && value != null && value.Count > ExprUtility.Multiply((-1691519837), (0)))
					{
						list.AddRange(value);
					}
				}
				else
				{
					bool lockTaken = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					try
					{
						System.Threading.Monitor.Enter(copyGate, ref lockTaken);
						if (eventsMap.TryGetValue(typeFromHandle, out var value2) && value2 != null && value2.Count > 0)
						{
							list.AddRange(value2);
						}
					}
					finally
					{
						if (lockTaken)
						{
							System.Threading.Monitor.Exit(copyGate);
						}
					}
				}
				if (list.Count <= 0)
				{
					return;
				}
				ProfilerMarker marker = Event<T>.Marker;
				using (((ProfilerMarker*)((nint)(&marker)))->Auto())
				{
					int i = ExprUtility.Multiply((-1691519837), (0));
					for (int count = list.Count; i < count; i += 1)
					{
						EventListenerInfo eventListenerInfo = list[i];
						if (eventListenerInfo == null)
						{
							Log.Error((string)("EventDispatcher listenerInfo 为空!!!"));
						}
						else
						{
							if (eventListenerInfo.invalid)
							{
								continue;
							}
							if (eventListenerInfo.listener is Action<T> action)
							{
								try
								{
									action(evt);
								}
								catch (Exception ex)
								{
									Log.Error((Exception)(ex));
								}
							}
							else if (eventListenerInfo.listener is Action action2)
							{
								try
								{
									action2();
								}
								catch (Exception ex2)
								{
									Log.Error((Exception)(ex2));
								}
							}
						}
					}
				}
			}
		}

		public unsafe void FireEventWithResult<T>(T evt, ref EventDispatcherResult result)
		{
			Type type = evt.GetType();
			EventsMap.TryGetValue(type, out var value);
			if (value == null || value.Count <= ExprUtility.Multiply((-1691519837), (0)))
			{
				return;
			}
			List<EventListenerInfo> list = default;
			using (ListPool<EventListenerInfo>.Get(out *(List<EventListenerInfo>*)((UIntPtr)(&list))))
			{
				list.Clear();
				list.AddRange(value);
				ProfilerMarker marker = Event<T>.Marker;
				using (((ProfilerMarker*)((nint)(&marker)))->Auto())
				{
					int num = 0;
					int count = list.Count;
					while (num < count)
					{
						EventListenerInfo eventListenerInfo = list[num];
						if (eventListenerInfo == null)
						{
							Log.Error((string)("EventDispatcher listenerInfo 为空!!!"));
						}
						else if (!eventListenerInfo.invalid)
						{
							if (eventListenerInfo.listener is Action<T> action)
							{
								try
								{
									action(evt);
								}
								catch (Exception ex)
								{
									Log.Error((Exception)(ex));
								}
							}
							else if (eventListenerInfo.listener is EventDispatcherParamDelegate<T> eventDispatcherParamDelegate)
							{
								result.ThisIgnore = (byte)(0) != 0;
								try
								{
									eventDispatcherParamDelegate(evt, ref result);
								}
								catch (Exception ex2)
								{
									Log.Error((Exception)(ex2));
								}
								if (!result.ThisIgnore)
								{
									result.BeProcessed = (byte)(1) != 0;
								}
								if (result.Terminated)
								{
									break;
								}
							}
							else if (eventListenerInfo.listener is Action action2)
							{
								action2();
							}
						}
						num = ExprUtility.Add((num), (ExprUtility.Xor((-2097817526), (-2097817525))));
					}
				}
			}
		}

		public void Dispatch<T>(T param)
		{
			EventDispatcherResult result = default;
			Dispatch(param, ref result);
		}

		public void Dispatch<T>(T param, ref EventDispatcherResult result)
		{
			FireEventWithResult(param, ref result);
		}

		public void Register<T>(Action<T> action)
		{
			RegisterEvent(action, (byte)(0) != 0);
		}

		public void RegisterWithResult<T>(EventDispatcherParamDelegate<T> action)
		{
			RegisterEventWithResult(action, (byte)(0) != 0);
		}

		public void UnRegister<T>(Action<T> action)
		{
			UnRegisterEvent(action);
		}

		public void UnRegister<T>(EventDispatcherParamDelegate<T> action)
		{
			UnRegisterEventWithResult(action);
		}
	}
}
