namespace VGame.Battle.Model
{
	public sealed class BattleEventBus
	{
		private interface IChannel
		{
			int Count { get; }

			void Subscribe(Delegate callback, int priority, bool insertFront);

			void Unsubscribe(Delegate callback);

			int Publish(object battleEvent, Action<Exception> exceptionHandler);

			void Clear();
		}

		private sealed class Listener<T>
		{
			public Delegate Callback;

			public int Priority;

			public long Order;

			public bool Active;
		}

		private sealed class Channel<T> : IChannel
		{
			[StructLayout(LayoutKind.Sequential, Size = 1)]
			private struct ListenerComparer : IComparer<Listener<T>>
			{
				public int Compare(Listener<T> left, Listener<T> right)
				{
					int num = right.Priority.CompareTo(left.Priority);
					if (num == 0)
					{
						return left.Order.CompareTo(right.Order);
					}
					return num;
				}
			}

			private readonly List<Listener<T>> listeners = new List<Listener<T>>();

			private int dispatchDepth;

			private bool needsCompact;

			private long frontOrder;

			private long backOrder;

			public int Count
			{
				get;
				[CompilerGenerated]
				private set
				{
					int num = value;
					if (TraceRt.On)
					{
						num = TraceRt.WI((num), (419003488));
					}
					field = num;
				}
			}

			public void Subscribe(Action<T> callback, int priority = int.MinValue, bool insertFront = false)
			{
				if (TraceRt.On)
				{
					TraceRt.E2((75669875), (priority), (insertFront ? 1 : 0));
				}
				Subscribe((Delegate)callback, priority, insertFront);
			}

			public void Subscribe(Delegate callback, int priority, bool insertFront)
			{
				if (TraceRt.On)
				{
					TraceRt.E2((419990287), (priority), (insertFront ? 1 : 0));
				}
				if ((object)callback == null)
				{
					throw new System.ArgumentNullException("callback");
				}
				if (!(callback is Action<T>) && !(callback is System.Action))
				{
					throw new ArgumentException("Unsupported battle event callback: " + callback.GetType().FullName, "callback");
				}
				int count;
				for (int i = 0; i < listeners.Count; i += 1)
				{
					Listener<T> listener = listeners[i];
					if (!listener.Active || listener.Callback != callback)
					{
						continue;
					}
					if (listener.Priority == priority)
					{
						return;
					}
					int num = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num = TraceRt.WI((num), (268839050));
					}
					listener.Active = (byte)num != 0;
					count = Count;
					Count = count - (1);
					int num2 = 1;
					if (TraceRt.On)
					{
						num2 = TraceRt.WI((num2), (327119655));
					}
					needsCompact = (byte)num2 != 0;
					break;
				}
				Listener<T> listener2 = new Listener<T>();
				if (TraceRt.On)
				{
					TraceRt.WO((callback), (357037168));
				}
				listener2.Callback = callback;
				int num3 = priority;
				if (TraceRt.On)
				{
					num3 = TraceRt.WI((num3), (68700091));
				}
				listener2.Priority = num3;
				long num6;
				if (!insertFront)
				{
					long num4 = backOrder + (1);
					long num5 = num4;
					if (TraceRt.On)
					{
						num5 = TraceRt.WL((num5), (ExprUtility.Multiply((-1419944349), (-1092689645))));
					}
					backOrder = num5;
					num6 = num4;
				}
				else
				{
					long num4 = ExprUtility.Subtract((frontOrder), (ExprUtility.Xor((-2097817526), (-2097817525))));
					long num7 = num4;
					if (TraceRt.On)
					{
						num7 = TraceRt.WL((num7), (196008091));
					}
					frontOrder = num7;
					num6 = num4;
				}
				if (TraceRt.On)
				{
					num6 = TraceRt.WL((num6), (47155119));
				}
				listener2.Order = num6;
				int num8 = ExprUtility.Xor((-2097817526), (-2097817525));
				if (TraceRt.On)
				{
					num8 = TraceRt.WI((num8), (95287157));
				}
				listener2.Active = (byte)num8 != 0;
				Listener<T> listener3 = listener2;
				if (dispatchDepth > 0)
				{
					List<Listener<T>> list = listeners;
					if (TraceRt.On)
					{
						TraceRt.WS((ExprUtility.Xor((819886647), (770786659))));
					}
					list.Add(listener3);
					int num9 = 1;
					if (TraceRt.On)
					{
						num9 = TraceRt.WI((num9), (ExprUtility.Multiply((1778605609), (972809751))));
					}
					needsCompact = (byte)num9 != 0;
				}
				else
				{
					InsertOrdered(listener3, insertFront);
				}
				count = Count;
				Count = count + (1);
			}

			public void Unsubscribe(Action<T> callback)
			{
				if (TraceRt.On)
				{
					TraceRt.E0((311219768));
				}
				Unsubscribe((Delegate)callback);
			}

			public void Unsubscribe(Delegate callback)
			{
				if (TraceRt.On)
				{
					TraceRt.E0((168313322));
				}
				for (int i = 0; i < listeners.Count; i += ExprUtility.Xor((-2097817526), (-2097817525)))
				{
					Listener<T> listener = listeners[i];
					if (listener.Active && !(listener.Callback != callback))
					{
						int num = 0;
						if (TraceRt.On)
						{
							num = TraceRt.WI((num), (64858945));
						}
						listener.Active = (byte)num != 0;
						int count = Count;
						Count = count - (1);
						int num2 = 1;
						if (TraceRt.On)
						{
							num2 = TraceRt.WI((num2), (460803802));
						}
						needsCompact = (byte)num2 != 0;
						break;
					}
				}
				if (dispatchDepth == 0)
				{
					Compact();
				}
			}

			public int Publish(T battleEvent, Action<Exception> exceptionHandler)
			{
				if (TraceRt.On)
				{
					TraceRt.E0((ExprUtility.Xor((-92926193), (-81020285))));
				}
				int num = ExprUtility.Multiply((-1691519837), (0));
				int count = listeners.Count;
				int num2 = dispatchDepth + ExprUtility.Xor((-2097817526), (-2097817525));
				if (TraceRt.On)
				{
					num2 = TraceRt.WI((num2), (111419634));
				}
				dispatchDepth = num2;
				try
				{
					for (int num3 = 0; num3 < count; num3 = ExprUtility.Add((num3), (1)))
					{
						Listener<T> listener = listeners[num3];
						if (listener.Active)
						{
							try
							{
								if (listener.Callback is Action<T> action)
								{
									action(battleEvent);
								}
								else
								{
									((System.Action)listener.Callback)();
								}
								num = ExprUtility.Add((num), (ExprUtility.Xor((-2097817526), (-2097817525))));
							}
							catch (Exception obj)
							{
								exceptionHandler?.Invoke(obj);
							}
						}
					}
					return num;
				}
				finally
				{
					int num4 = ExprUtility.Subtract((dispatchDepth), (1));
					if (TraceRt.On)
					{
						num4 = TraceRt.WI((num4), (416992247));
					}
					dispatchDepth = num4;
					if (dispatchDepth == 0)
					{
						Compact();
					}
				}
			}

			public int Publish(object battleEvent, Action<Exception> exceptionHandler)
			{
				if (TraceRt.On)
				{
					TraceRt.E0((389915426));
				}
				return Publish((T)battleEvent, exceptionHandler);
			}

			public void Clear()
			{
				if (TraceRt.On)
				{
					TraceRt.E0((ExprUtility.Add((232699029), (100511213))));
				}
				List<Listener<T>> list = listeners;
				if (TraceRt.On)
				{
					TraceRt.WS((137006213));
				}
				list.Clear();
				int num = 0;
				if (TraceRt.On)
				{
					num = TraceRt.WI((num), (114985851));
				}
				dispatchDepth = num;
				Count = 0;
				int num2 = 0;
				if (TraceRt.On)
				{
					num2 = TraceRt.WI((num2), (348364158));
				}
				needsCompact = (byte)num2 != 0;
				long num3 = ExprUtility.Multiply((-1691519837), (0));
				if (TraceRt.On)
				{
					num3 = TraceRt.WL((num3), (501774531));
				}
				frontOrder = num3;
				long num4 = 0;
				if (TraceRt.On)
				{
					num4 = TraceRt.WL((num4), (489312744));
				}
				backOrder = num4;
			}

			private void Compact()
			{
				if (TraceRt.On)
				{
					TraceRt.E0((414404986));
				}
				if (!needsCompact)
				{
					return;
				}
				for (int num = listeners.Count - (1); num >= 0; num -= 1)
				{
					if (!listeners[num].Active)
					{
						List<Listener<T>> list = listeners;
						int index = num;
						if (TraceRt.On)
						{
							TraceRt.WS((232159735));
						}
						list.RemoveAt(index);
					}
				}
				InsertionSort.Sort<Listener<T>, ListenerComparer>(listeners);
				int num2 = ExprUtility.Multiply((-1691519837), (0));
				if (TraceRt.On)
				{
					num2 = TraceRt.WI((num2), (258704123));
				}
				needsCompact = (byte)num2 != 0;
			}

			private void InsertOrdered(Listener<T> listener, bool insertFront)
			{
				if (TraceRt.On)
				{
					TraceRt.E1((ExprUtility.Add((-2045371308), (-1981835129))), (insertFront ? 1 : 0));
				}
				int num = listeners.Count;
				if (insertFront)
				{
					for (int i = ExprUtility.Multiply((-1691519837), (0)); i < listeners.Count; i += 1)
					{
						if (listeners[i].Priority <= listener.Priority)
						{
							num = i;
							break;
						}
					}
				}
				else
				{
					for (int num2 = listeners.Count - (1); num2 >= 0; num2 -= 1)
					{
						if (listeners[num2].Priority >= listener.Priority)
						{
							num = ExprUtility.Add((num2), (1));
							break;
						}
						num = 0;
					}
				}
				List<Listener<T>> list = listeners;
				int index = num;
				if (TraceRt.On)
				{
					TraceRt.WS((308025795));
				}
				list.Insert(index, listener);
			}
		}

		private readonly Dictionary<System.Type, IChannel> channels = new Dictionary<System.Type, IChannel>();

		private readonly BattleThreadGuard threadGuard;

		public long PublishCount { get; private set; }

		public long ListenerInvokeCount { get; private set; }

		public Action<Exception> ExceptionHandler
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				Action<Exception> action = default;
				BattleEventBus battleEventBus = default;
				while (true)
				{
					BattleEventBus battleEventBus2;
					Action<Exception> action2;
					switch (num)
					{
					default:
						battleEventBus2 = this;
						action2 = value;
						if (TraceRt.On)
						{
							action = action2;
							battleEventBus = battleEventBus2;
							num = 2;
							break;
						}
						goto IL_005a;
					case 2:
						battleEventBus2 = battleEventBus;
						action2 = action;
						TraceRt.WO((action2), (ExprUtility.Add((-1704743879), (2002607181))));
						goto IL_005a;
					case 0:
						{
							battleEventBus.<ExceptionHandler>k__BackingField = action;
							return;
						}
						IL_005a:
						action = action2;
						battleEventBus = battleEventBus2;
						num = 0;
						break;
					}
				}
			}
		}

		public int ListenerCount
		{
			get
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0038;
				IL_0038:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
				{
					int num2 = 0;
					Dictionary<System.Type, IChannel>.ValueCollection.Enumerator enumerator = channels.Values.GetEnumerator();
					try
					{
						while (true)
						{
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 1:
									if (enumerator.MoveNext())
									{
										num = 0;
										continue;
									}
									return num2;
								}
								break;
							}
							IChannel current = enumerator.Current;
							num2 += ((BattleEventBus.IChannel)(current)).Count;
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
				TraceRt.E0((ExprUtility.Xor((1159365639), (1375839171))));
				goto IL_0038;
			}
		}

		public BattleEventBus(BattleThreadGuard threadGuard)
		{
			this.threadGuard = threadGuard;
		}

		public void Subscribe<T>(Action<T> callback, int priority = int.MinValue, bool insertFront = false)
		{
			if (TraceRt.On)
			{
				TraceRt.E2((367340810), (priority), (insertFront ? 1 : 0));
			}
			((BattleThreadGuard)(threadGuard)).AssertLogicDomain((string)("BattleEventBus.Subscribe"));
			GetOrCreate<T>().Subscribe(callback, priority, insertFront);
		}

		public void Subscribe(System.Type eventType, Delegate callback, int priority = int.MinValue, bool insertFront = false)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_003b;
			IL_003b:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((BattleThreadGuard)(threadGuard)).AssertLogicDomain((string)("BattleEventBus.Subscribe"));
				((BattleEventBus.IChannel)(((BattleEventBus)(this)).GetOrCreate((System.Type)(eventType)))).Subscribe((Delegate)(callback), (priority), ((insertFront ? ((byte)1) : ((byte)0))) != 0);
				return;
			}
			TraceRt.E2((17085171), (priority), (insertFront ? 1 : 0));
			goto IL_003b;
		}

		public void Unsubscribe<T>(Action<T> callback)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((367152337));
			}
			((BattleThreadGuard)(threadGuard)).AssertLogicDomain((string)("BattleEventBus.Unsubscribe"));
			if (channels.TryGetValue(typeof(T), out var value))
			{
				((Channel<T>)value).Unsubscribe(callback);
			}
		}

		public void Unsubscribe(System.Type eventType, Delegate callback)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_006b;
			IL_006b:
			num = 0;
			goto IL_0008;
			IL_0008:
			IChannel value = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((BattleEventBus.IChannel)(value)).Unsubscribe((Delegate)(callback));
					return;
				case 0:
					((BattleThreadGuard)(threadGuard)).AssertLogicDomain((string)("BattleEventBus.Unsubscribe"));
					if (channels.TryGetValue(eventType, out value))
					{
						goto IL_0063;
					}
					return;
				}
				break;
				IL_0063:
				num = 1;
			}
			TraceRt.E0((78306202));
			goto IL_006b;
		}

		public bool HasListeners<T>()
		{
			if (channels.TryGetValue(typeof(T), out var value))
			{
				return ((Channel<T>)value).Count > 0;
			}
			return (byte)(0) != 0;
		}

		public void Publish<T>(T battleEvent)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((156847037));
			}
			((BattleThreadGuard)(threadGuard)).AssertLogicDomain((string)("BattleEventBus.Publish"));
			long num = ((BattleEventBus)(this)).PublishCount;
			((BattleEventBus)(this)).PublishCount = (ExprUtility.Add((num), (1)));
			if (channels.TryGetValue(typeof(T), out var value))
			{
				((BattleEventBus)(this)).ListenerInvokeCount = (ExprUtility.Add((((BattleEventBus)(this)).ListenerInvokeCount), (((Channel<T>)value).Publish(battleEvent, ((BattleEventBus)(this)).ExceptionHandler))));
			}
		}

		public void Publish(System.Type eventType, object battleEvent)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_001f;
			IL_001f:
			num = 0;
			goto IL_000b;
			IL_000b:
			IChannel value = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					((BattleThreadGuard)(threadGuard)).AssertLogicDomain((string)("BattleEventBus.Publish"));
					long num2 = ((BattleEventBus)(this)).PublishCount;
					((BattleEventBus)(this)).PublishCount = (num2 + ExprUtility.Xor((-2097817526), (-2097817525)));
					if (channels.TryGetValue(eventType, out value))
					{
						goto IL_00a5;
					}
					return;
				}
				case 2:
					((BattleEventBus)(this)).ListenerInvokeCount = (((BattleEventBus)(this)).ListenerInvokeCount + ((BattleEventBus.IChannel)(value)).Publish((battleEvent), (Action<Exception>)(((BattleEventBus)(this)).ExceptionHandler)));
					return;
				}
				break;
				IL_00a5:
				num = 2;
			}
			TraceRt.E0((433704300));
			goto IL_001f;
		}

		public void Clear()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
			{
				Dictionary<System.Type, IChannel>.ValueCollection.Enumerator enumerator = channels.Values.GetEnumerator();
				try
				{
					while (true)
					{
						IL_0087:
						num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0062;
								}
								num = 1;
								continue;
							}
							((BattleEventBus.IChannel)(enumerator.Current)).Clear();
							goto IL_0087;
							continue;
							end_IL_0062:
							break;
						}
						break;
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
				num = 0;
				Dictionary<System.Type, IChannel> dictionary = default;
				while (true)
				{
					Dictionary<System.Type, IChannel> dictionary2;
					switch (num)
					{
					case 2:
						dictionary2 = dictionary;
						TraceRt.WS((421408061));
						goto IL_0118;
					default:
						dictionary2 = channels;
						if (TraceRt.On)
						{
							dictionary = dictionary2;
							num = 2;
							break;
						}
						goto IL_0118;
					case 1:
						{
							dictionary.Clear();
							((BattleEventBus)(this)).PublishCount = (0);
							((BattleEventBus)(this)).ListenerInvokeCount = (0);
							return;
						}
						IL_0118:
						dictionary = dictionary2;
						num = 1;
						break;
					}
				}
			}
			}
			TraceRt.E0((533258295));
			goto IL_0020;
		}

		private Channel<T> GetOrCreate<T>()
		{
			if (TraceRt.On)
			{
				TraceRt.E0((222139910));
			}
			System.Type typeFromHandle = typeof(T);
			if (!channels.TryGetValue(typeFromHandle, out var value))
			{
				value = new Channel<T>();
				Dictionary<System.Type, IChannel> dictionary = channels;
				IChannel value2 = value;
				if (TraceRt.On)
				{
					TraceRt.WS((35005494));
				}
				dictionary.Add(typeFromHandle, value2);
			}
			return (Channel<T>)value;
		}

		private IChannel GetOrCreate(System.Type eventType)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_004e;
			IL_004e:
			num = 3;
			goto IL_0008;
			IL_0008:
			IChannel value = default;
			Dictionary<System.Type, IChannel> dictionary2 = default;
			System.Type type3 = default;
			IChannel channel2 = default;
			while (true)
			{
				Dictionary<System.Type, IChannel> dictionary;
				System.Type type2;
				IChannel channel;
				switch (num)
				{
				case 3:
					if (!channels.TryGetValue(eventType, out value))
					{
						num = 4;
						continue;
					}
					goto IL_010e;
				case 2:
					dictionary = dictionary2;
					type2 = type3;
					channel = channel2;
					TraceRt.WS((512651767));
					goto IL_00ff;
				case 0:
					dictionary2.Add(type3, channel2);
					goto IL_010e;
				case 4:
					{
						System.Type typeFromHandle = typeof(Channel<>);
						System.Type[] array = new System.Type[ExprUtility.Xor((-2097817526), (-2097817525))];
						array[0] = eventType;
						value = (IChannel)Activator.CreateInstance(typeFromHandle.MakeGenericType(array));
						dictionary = channels;
						type2 = eventType;
						channel = value;
						if (TraceRt.On)
						{
							channel2 = channel;
							type3 = type2;
							dictionary2 = dictionary;
							num = 2;
							continue;
						}
						goto IL_00ff;
					}
					IL_010e:
					return value;
					IL_00ff:
					channel2 = channel;
					type3 = type2;
					dictionary2 = dictionary;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((159018987));
			goto IL_004e;
		}
	}
}
