namespace Game.Base.UniScript.CanvasCore.Services
{
	public static class Threader
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass17_0
		{
			public Action function;

			internal void <StartAction>b__0()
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
					function();
					return;
				}
				TraceRt.E0((209706586));
				goto IL_0020;
			}
		}

		[CompilerGenerated]
		private sealed class <ThreadMonitor>d__26 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			public Thread thread;

			public Action callback;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <ThreadMonitor>d__26(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = 10;
				while (true)
				{
					switch (num)
					{
					case 6:
						callback();
						goto IL_0084;
					case 2:
						<>1__state = -1;
						if (((uint)thread.ThreadState & (uint)ExprUtility.Multiply((1057169443), (1866974592))) != (uint)(128))
						{
							num = 1;
							break;
						}
						goto IL_0084;
					case 4:
						return (byte)(0) != 0;
					default:
						num = <>1__state switch
						{
							1 => 8, 
							0 => 7, 
							2 => 2, 
							_ => 4, 
						};
						break;
					case 7:
						<>1__state = -1;
						goto IL_0106;
					case 9:
						<>2__current = null;
						<>1__state = 1;
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					case 1:
						thread.Join();
						if (callback != null)
						{
							num = 6;
							break;
						}
						goto IL_0084;
					case 8:
						<>1__state = -1;
						goto IL_0106;
					case 3:
						<>2__current = null;
						<>1__state = 2;
						return (byte)(1) != 0;
					case 0:
						num = ((!thread.IsAlive) ? 3 : 9);
						break;
					case 5:
						{
							return (byte)(0) != 0;
						}
						IL_0084:
						num = 5;
						break;
						IL_0106:
						num = 0;
						break;
					}
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}
		}

		private static int mainThreadId;

		public static SynchronizationContext UnitySynchronizationContext
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 0;
				SynchronizationContext synchronizationContext = default;
				while (true)
				{
					SynchronizationContext synchronizationContext2;
					switch (num)
					{
					case 2:
						synchronizationContext2 = synchronizationContext;
						TraceRt.WO((synchronizationContext2), (19267700));
						goto IL_004e;
					default:
						synchronizationContext2 = value;
						if (TraceRt.On)
						{
							synchronizationContext = synchronizationContext2;
							num = 2;
							break;
						}
						goto IL_004e;
					case 1:
						{
							field = synchronizationContext;
							return;
						}
						IL_004e:
						synchronizationContext = synchronizationContext2;
						num = 1;
						break;
					}
				}
			}
		}

		[LogTrackIgnore]
		public static bool applicationIsPlaying { get; private set; }

		[LogTrackIgnore]
		public static bool editorIsBatchMode { get; private set; }

		[LogTrackIgnore]
		public static bool isMainThread
		{
			get
			{
				int num = 4;
				int managedThreadId = default;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						return SynchronizationContext.Current == Threader.UnitySynchronizationContext;
					case 1:
						num = ((Threader.UnitySynchronizationContext != null) ? 0 : 2);
						continue;
					case 3:
						return managedThreadId == num2;
					case 2:
						return managedThreadId == (1);
					}
					num2 = mainThreadId;
					managedThreadId = Thread.CurrentThread.ManagedThreadId;
					num = ((num2 == 0) ? 1 : 3);
				}
			}
		}

		static Threader()
		{
			applicationIsPlaying = true;
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void InitPlayer()
		{
			applicationIsPlaying = true;
			UnitySynchronizationContext = SynchronizationContext.Current;
			mainThreadId = Thread.CurrentThread.ManagedThreadId;
		}

		public static Thread StartAction(Thread thread, Action function, Action callback = null)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0024;
			IL_0024:
			num = 1;
			goto IL_0008;
			IL_0008:
			<>c__DisplayClass17_0 obj = default;
			while (true)
			{
				<>c__DisplayClass17_0 obj2;
				switch (num)
				{
				case 3:
					obj2 = obj;
					thread.Abort();
					goto IL_0086;
				case 1:
					obj2 = new <>c__DisplayClass17_0();
					obj2.function = function;
					if (thread != null)
					{
						obj = obj2;
						num = 2;
						continue;
					}
					goto IL_0086;
				case 2:
					obj2 = obj;
					if (thread.IsAlive)
					{
						obj = obj2;
						num = 3;
						continue;
					}
					goto IL_0086;
				case 4:
					{
						thread = new Thread(obj.<StartAction>b__0);
						Threader.Begin((Thread)(thread), (Action)(callback));
						return thread;
					}
					IL_0086:
					obj = obj2;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((78219988));
			goto IL_0024;
		}

		public static Thread StartAction<T1>(Thread thread, Action<T1> function, T1 parameter1, Action callback = null)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((ExprUtility.Xor((676258206), (555757707))));
			}
			if (thread != null && thread.IsAlive)
			{
				thread.Abort();
			}
			thread = new Thread(() =>
			{
				if (TraceRt.On)
				{
					TraceRt.E0((262891466));
				}
				function(parameter1);
			});
			Threader.Begin((Thread)(thread), (Action)(callback));
			return thread;
		}

		public static Thread StartAction<T1, T2>(Thread thread, Action<T1, T2> function, T1 parameter1, T2 parameter2, Action callback = null)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((490865290));
			}
			if (thread != null && thread.IsAlive)
			{
				thread.Abort();
			}
			thread = new Thread(() =>
			{
				if (TraceRt.On)
				{
					TraceRt.E0((ExprUtility.Xor((-551499127), (-921226497))));
				}
				function(parameter1, parameter2);
			});
			Threader.Begin((Thread)(thread), (Action)(callback));
			return thread;
		}

		public static Thread StartAction<T1, T2, T3>(Thread thread, Action<T1, T2, T3> function, T1 parameter1, T2 parameter2, T3 parameter3, Action callback = null)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((481817343));
			}
			if (thread != null && thread.IsAlive)
			{
				thread.Abort();
			}
			thread = new Thread(() =>
			{
				if (TraceRt.On)
				{
					TraceRt.E0((117204493));
				}
				function(parameter1, parameter2, parameter3);
			});
			Threader.Begin((Thread)(thread), (Action)(callback));
			return thread;
		}

		public static Thread StartFunction<TResult>(Thread thread, Func<TResult> function, Action<TResult> callback = null)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((330642988));
			}
			if (thread != null && thread.IsAlive)
			{
				thread.Abort();
			}
			TResult result = default;
			thread = new Thread(() =>
			{
				if (TraceRt.On)
				{
					TraceRt.E0((410357150));
				}
				result = function();
			});
			Threader.Begin((Thread)(thread), (Action)((Action)(() =>
			{
				if (TraceRt.On)
				{
					TraceRt.E0((53948551));
				}
				callback(result);
			})));
			return thread;
		}

		public static Thread StartFunction<TResult, T1>(Thread thread, Func<T1, TResult> function, T1 parameter1, Action<TResult> callback = null)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((0x213A877E ^ 729277323));
			}
			if (thread != null && thread.IsAlive)
			{
				thread.Abort();
			}
			TResult result = default;
			thread = new Thread(() =>
			{
				if (TraceRt.On)
				{
					TraceRt.E0((171265479));
				}
				result = function(parameter1);
			});
			Threader.Begin((Thread)(thread), (Action)((Action)(() =>
			{
				if (TraceRt.On)
				{
					TraceRt.E0((72746712));
				}
				callback(result);
			})));
			return thread;
		}

		public static Thread StartFunction<TResult, T1, T2>(Thread thread, Func<T1, T2, TResult> function, T1 parameter1, T2 parameter2, Action<TResult> callback = null)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((234660124));
			}
			if (thread != null && thread.IsAlive)
			{
				thread.Abort();
			}
			TResult result = default;
			thread = new Thread(() =>
			{
				if (TraceRt.On)
				{
					TraceRt.E0((ExprUtility.Multiply((1662540641), (1963102343))));
				}
				result = function(parameter1, parameter2);
			});
			Threader.Begin((Thread)(thread), (Action)((Action)(() =>
			{
				if (TraceRt.On)
				{
					TraceRt.E0((256239962));
				}
				callback(result);
			})));
			return thread;
		}

		public static Thread StartFunction<TResult, T1, T2, T3>(Thread thread, Func<T1, T2, T3, TResult> function, T1 parameter1, T2 parameter2, T3 parameter3, Action<TResult> callback = null)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((335576147));
			}
			if (thread != null && thread.IsAlive)
			{
				thread.Abort();
			}
			TResult result = default;
			thread = new Thread(() =>
			{
				if (TraceRt.On)
				{
					TraceRt.E0((208388516));
				}
				result = function(parameter1, parameter2, parameter3);
			});
			Threader.Begin((Thread)(thread), (Action)((Action)(() =>
			{
				if (TraceRt.On)
				{
					TraceRt.E0((157163324));
				}
				callback(result);
			})));
			return thread;
		}

		private static void Begin(Thread thread, Action callback)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0018;
			IL_0018:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				thread.Start();
				return;
			}
			TraceRt.E0((499957456));
			goto IL_0018;
		}

		[IteratorStateMachine(typeof(<ThreadMonitor>d__26))]
		private static IEnumerator ThreadMonitor(Thread thread, Action callback)
		{
			return new <ThreadMonitor>d__26(0)
			{
				thread = thread,
				callback = callback
			};
		}
	}
}
