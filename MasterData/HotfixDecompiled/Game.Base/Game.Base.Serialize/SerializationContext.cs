namespace Game.Base.Serialize
{
	public static class SerializationContext
	{
		public class SerializationFrame : IDisposable
		{
			private const int MaxKeptCapacity = 4096;

			public List<object> allTasks = new List<object>();

			public List<object> allParameters = new List<object>();

			public Stack<(int tasks, int parameters)> collectStarts = new Stack<(int, int)>();

			public bool IsOffline;

			public bool noInterSerialize;

			public bool DeferGraphPostDeserialize;

			public List<object> DeferredGraphs = new List<object>();

			public bool SkipGraphValidate;

			public List<object> PendingValidateGraphs = new List<object>();

			public List<Action> EndActions = new List<Action>();

			void IDisposable.Dispose()
			{
				if (_frameStack == null)
				{
					return;
				}
				int num = 7;
				int num2 = default;
				Action action = default;
				while (true)
				{
					switch (num)
					{
					case 4:
						num2 = ExprUtility.Subtract((EndActions.Count), (1));
						goto IL_00e7;
					case 1:
						num = ((num2 >= 0) ? 8 : 3);
						break;
					case 6:
						num2 -= 1;
						goto IL_00e7;
					case 5:
						if (_frameStack.Peek() != this)
						{
							return;
						}
						num = 4;
						break;
					case 8:
					{
						Action action2 = EndActions[num2];
						if (action2 == null)
						{
							action = action2;
							num = 0;
						}
						else
						{
							action = action2;
							num = 2;
						}
						break;
					}
					case 2:
						action();
						goto case 0;
					default:
						if (_frameStack.Count == 0)
						{
							return;
						}
						num = 5;
						break;
					case 0:
						num = 6;
						break;
					case 3:
						{
							Graph.ValidateDeferred((List<object>)(PendingValidateGraphs));
							_frameStack.Pop();
							((SerializationContext.SerializationFrame)(this)).Reset();
							((ObjectPool<SerializationContext.SerializationFrame>)(ObjectPool<SerializationFrame>.Shared)).Release((SerializationContext.SerializationFrame)(this));
							return;
						}
						IL_00e7:
						num = 1;
						break;
					}
				}
			}

			private void Reset()
			{
				SerializationContext.SerializationFrame.ClearList((List<object>)(allTasks));
				SerializationContext.SerializationFrame.ClearList((List<object>)(allParameters));
				collectStarts.Clear();
				DeferredGraphs.Clear();
				PendingValidateGraphs.Clear();
				EndActions.Clear();
				IsOffline = (byte)(0) != 0;
				noInterSerialize = (byte)(0) != 0;
				DeferGraphPostDeserialize = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				SkipGraphValidate = (byte)(0) != 0;
			}

			private static void ClearList(List<object> list)
			{
				switch (0)
				{
				}
				list.Clear();
				if (list.Capacity > 4096)
				{
					list.TrimExcess();
				}
			}
		}

		public readonly struct SkipGraphValidateScope : IDisposable
		{
			private readonly SerializationFrame _frame;

			private readonly bool _previous;

			public SkipGraphValidateScope(SerializationFrame frame)
			{
				int num = 1;
				ref SkipGraphValidateScope reference3 = default;
				ref SkipGraphValidateScope reference = default;
				int previous = default;
				while (true)
				{
					ref SkipGraphValidateScope reference2;
					int num2;
					switch (num)
					{
					case 0:
						reference2 = ref reference3;
						num2 = (frame.SkipGraphValidate ? 1 : 0);
						goto IL_008a;
					case 2:
						reference._previous = (byte)previous != 0;
						if (frame != null)
						{
							num = 3;
							continue;
						}
						return;
					case 4:
						reference2 = ref reference3;
						num2 = 0;
						goto IL_008a;
					case 3:
						{
							frame.SkipGraphValidate = (byte)(1) != 0;
							return;
						}
						IL_008a:
						previous = num2;
						reference = ref reference2;
						num = 2;
						continue;
					}
					_frame = frame;
					if (frame != null)
					{
						reference3 = ref this;
						num = 0;
					}
					else
					{
						reference3 = ref this;
						num = 4;
					}
				}
			}

			public void Dispose()
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (_frame != null)
						{
							break;
						}
						return;
					case 0:
						_frame.SkipGraphValidate = _previous;
						return;
					}
					num = 0;
				}
			}
		}

		[ThreadStatic]
		private static Stack<SerializationFrame> _frameStack;

		public static SerializationFrame Current
		{
			get
			{
				if (_frameStack != null)
				{
					int num = 1;
					Stack<SerializationFrame> stack = default;
					while (true)
					{
						switch (num)
						{
						case 0:
							return null;
						case 2:
							return stack.Peek();
						case 3:
						{
							Stack<SerializationFrame> frameStack = _frameStack;
							if (frameStack == null)
							{
								stack = frameStack;
								num = 0;
							}
							else
							{
								stack = frameStack;
								num = 2;
							}
							continue;
						}
						}
						if (_frameStack.Count == 0)
						{
							break;
						}
						num = 3;
					}
				}
				return null;
			}
		}

		public static bool IsOffline
		{
			get
			{
				int num = 2;
				SerializationFrame serializationFrame = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						return (byte)(0) != 0;
					case 1:
						return serializationFrame.IsOffline;
					}
					SerializationFrame serializationFrame2 = SerializationContext.Current;
					if (serializationFrame2 == null)
					{
						serializationFrame = serializationFrame2;
						num = 0;
					}
					else
					{
						serializationFrame = serializationFrame2;
						num = 1;
					}
				}
			}
		}

		private static void EnsureStackInitialized()
		{
			if (_frameStack == null)
			{
				_frameStack = new Stack<SerializationFrame>();
			}
		}

		public static void RegisterEnd(Action action)
		{
			if (action == null)
			{
				return;
			}
			int num = 0;
			SerializationFrame serializationFrame = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 1:
					serializationFrame.EndActions.Add(action);
					return;
				}
				SerializationFrame serializationFrame2 = SerializationContext.Current;
				if (serializationFrame2 == null)
				{
					serializationFrame = serializationFrame2;
					num = 2;
				}
				else
				{
					serializationFrame = serializationFrame2;
					num = 1;
				}
			}
		}

		public static SerializationFrame BeginFrame(bool isOffline)
		{
			int num = 0;
			SerializationFrame serializationFrame4 = default;
			SerializationFrame serializationFrame = default;
			int isOffline2 = default;
			SerializationFrame serializationFrame2 = default;
			while (true)
			{
				SerializationFrame serializationFrame3;
				int num2;
				switch (num)
				{
				case 2:
					serializationFrame3 = serializationFrame4;
					num2 = (((Threader.applicationIsPlaying ? 1 : 0) == 0) ? 1 : 0);
					goto IL_0080;
				case 3:
					serializationFrame3 = serializationFrame4;
					num2 = 1;
					goto IL_0080;
				case 1:
					{
						serializationFrame.IsOffline = (byte)isOffline2 != 0;
						_frameStack.Push(serializationFrame2);
						return serializationFrame2;
					}
					IL_0080:
					isOffline2 = num2;
					serializationFrame = serializationFrame3;
					num = 1;
					continue;
				}
				SerializationContext.EnsureStackInitialized();
				serializationFrame2 = ((ObjectPool<SerializationContext.SerializationFrame>)(ObjectPool<SerializationFrame>.Shared)).Get();
				SerializationFrame serializationFrame5 = serializationFrame2;
				if (!isOffline)
				{
					serializationFrame4 = serializationFrame5;
					num = 2;
				}
				else
				{
					serializationFrame4 = serializationFrame5;
					num = 3;
				}
			}
		}

		public static SkipGraphValidateScope SuppressGraphValidate()
		{
			return new SkipGraphValidateScope(SerializationContext.Current);
		}
	}
}
