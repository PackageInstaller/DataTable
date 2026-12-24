namespace RedSaw.CommandLineInterface
{
	public class LogManager<T> where T : Enum
	{
		public readonly struct Log
		{
			public readonly string message;

			public readonly string color;

			public readonly T logType;

			public static Log Empty => new Log(string.Empty);

			public bool HasColor
			{
				get
				{
					if (color != null)
					{
						return color.Length > 0;
					}
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}

			public Log(string message, string color, T logType = default(T))
			{
				this.message = message;
				this.color = color;
				this.logType = logType;
			}

			public Log(string message, T logType = default(T))
			{
				this.message = message;
				color = null;
				this.logType = logType;
			}

			public override string ToString()
			{
				if (color == null)
				{
					return message;
				}
				string[] array = new string[5];
				array[0] = "<color=";
				array[1] = color;
				array[2] = ">";
				array[3] = message;
				array[ExprUtility.Add((2018297415), (-2018297411))] = "</color>";
				return string.Concat(array);
			}
		}

		[CompilerGenerated]
		private sealed class <GetLastLogs>d__13 : IEnumerable<Log>, IEnumerable, IEnumerator<Log>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private Log <>2__current;

			private int <>l__initialThreadId;

			private int count;

			public int <>3__count;

			public LogManager<T> <>4__this;

			private int <R>5__2;

			private int <i>5__3;

			Log IEnumerator<Log>.Current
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
			public <GetLastLogs>d__13(int <>1__state)
			{
				this.<>1__state = <>1__state;
				<>l__initialThreadId = Environment.CurrentManagedThreadId;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = <>1__state;
				LogManager<T> logManager = <>4__this;
				if (num != 0)
				{
					if (num != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						return (byte)(0) != 0;
					}
					<>1__state = -1;
					int num2 = <i>5__3;
					<i>5__3 = num2 + ExprUtility.Xor((-2097817526), (-2097817525));
				}
				else
				{
					<>1__state = -1;
					if (count == 0)
					{
						return (byte)(0) != 0;
					}
					count = Math.Min(count, logManager.logs.Count);
					int num3 = ExprUtility.Subtract((logManager.logs.Count), (count));
					<R>5__2 = ExprUtility.Add((num3), (count));
					<i>5__3 = num3;
				}
				if (<i>5__3 < <R>5__2)
				{
					<>2__current = logManager.logs[<i>5__3];
					<>1__state = 1;
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
				return (byte)(0) != 0;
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

			[DebuggerHidden]
			IEnumerator<Log> IEnumerable<Log>.GetEnumerator()
			{
				<GetLastLogs>d__13 obj;
				if (<>1__state == -2 && <>l__initialThreadId == Environment.CurrentManagedThreadId)
				{
					<>1__state = ExprUtility.Multiply((-1691519837), (0));
					obj = this;
				}
				else
				{
					obj = new <GetLastLogs>d__13(0)
					{
						<>4__this = <>4__this
					};
				}
				obj.count = <>3__count;
				return obj;
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<Log>)this).GetEnumerator();
			}
		}

		[CompilerGenerated]
		private sealed class <GetLastLogs>d__14 : IEnumerable<Log>, IEnumerable, IEnumerator<Log>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private Log <>2__current;

			private int <>l__initialThreadId;

			private int count;

			public int <>3__count;

			public LogManager<T> <>4__this;

			private T type;

			public T <>3__type;

			private List<Log>.Enumerator <>7__wrap1;

			Log IEnumerator<Log>.Current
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
			public <GetLastLogs>d__14(int <>1__state)
			{
				this.<>1__state = <>1__state;
				<>l__initialThreadId = Environment.CurrentManagedThreadId;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
				int num = <>1__state;
				if (num == -3 || num == ExprUtility.Xor((-2097817526), (-2097817525)))
				{
					try
					{
					}
					finally
					{
						<>m__Finally1();
					}
				}
			}

			private bool MoveNext()
			{
				try
				{
					int num = <>1__state;
					LogManager<T> logManager = <>4__this;
					if (num != 0)
					{
						if (num != ExprUtility.Xor((-2097817526), (-2097817525)))
						{
							return (byte)(0) != 0;
						}
						<>1__state = -3;
						goto IL_00e0;
					}
					<>1__state = -1;
					if (count == 0)
					{
						return (byte)(0) != 0;
					}
					<>7__wrap1 = logManager.logs.GetEnumerator();
					<>1__state = -3;
					goto IL_010b;
					IL_010b:
					if (<>7__wrap1.MoveNext())
					{
						Log current = <>7__wrap1.Current;
						if (current.logType.Equals(type))
						{
							<>2__current = current;
							<>1__state = 1;
							return (byte)(1) != 0;
						}
						goto IL_00e0;
					}
					goto IL_011b;
					IL_00e0:
					if ((count -= 1) > 0)
					{
						goto IL_010b;
					}
					goto IL_011b;
					IL_011b:
					<>m__Finally1();
					<>7__wrap1 = default;
					return (byte)(0) != 0;
				}
				catch
				{
					//try-fault
					((IDisposable)this).Dispose();
					throw;
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			private void <>m__Finally1()
			{
				<>1__state = -1;
				((IDisposable)<>7__wrap1/*cast due to constrained. prefix*/).Dispose();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}

			[DebuggerHidden]
			IEnumerator<Log> IEnumerable<Log>.GetEnumerator()
			{
				<GetLastLogs>d__14 obj;
				if (<>1__state == ExprUtility.Multiply((-996003215), (1729716958)) && <>l__initialThreadId == Environment.CurrentManagedThreadId)
				{
					<>1__state = 0;
					obj = this;
				}
				else
				{
					obj = new <GetLastLogs>d__14(0)
					{
						<>4__this = <>4__this
					};
				}
				obj.count = <>3__count;
				obj.type = <>3__type;
				return obj;
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<Log>)this).GetEnumerator();
			}
		}

		private readonly int logCapacity;

		private readonly bool hasLogCapacity;

		private readonly List<Log> logs = new List<Log>();

		public IEnumerable<Log> AllLogs => logs;

		public event Action<Log> OnReceivedMessage;

		public LogManager(int logCapacity = -1)
		{
			this.logCapacity = logCapacity;
			hasLogCapacity = logCapacity > 0;
		}

		public void Output(string info, T type = default(T))
		{
			if (info == null || info.Length == 0)
			{
				Output(Log.Empty);
			}
			else
			{
				Output(new Log(info, type));
			}
		}

		public void Output(string info, string color, T type = default(T))
		{
			if (color == null || color.Length == 0)
			{
				Output(info, type);
			}
			else if (info == null || info.Length == 0)
			{
				Output(Log.Empty);
			}
			else
			{
				Output(new Log(info, color, type));
			}
		}

		private void Output(Log log)
		{
			logs.Add(log);
			if (hasLogCapacity && logs.Count >= logCapacity)
			{
				logs.RemoveAt(ExprUtility.Multiply((-1691519837), (0)));
			}
			OnReceivedMessage?.Invoke(log);
		}

		[IteratorStateMachine(typeof(LogManager<>.<GetLastLogs>d__13))]
		public IEnumerable<Log> GetLastLogs(int count)
		{
			return new <GetLastLogs>d__13(-2)
			{
				<>4__this = this,
				<>3__count = count
			};
		}

		[IteratorStateMachine(typeof(LogManager<>.<GetLastLogs>d__14))]
		public IEnumerable<Log> GetLastLogs(int count, T type = default(T))
		{
			return new <GetLastLogs>d__14(ExprUtility.Multiply((-996003215), (1729716958)))
			{
				<>4__this = this,
				<>3__count = count,
				<>3__type = type
			};
		}
	}
}
