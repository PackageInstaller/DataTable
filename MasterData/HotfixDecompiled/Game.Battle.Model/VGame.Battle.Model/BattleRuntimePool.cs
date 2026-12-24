namespace VGame.Battle.Model
{
	public sealed class BattleRuntimePool
	{
		private interface IPool
		{
			int Count { get; }

			void Clear();
		}

		private sealed class Pool<T> : IPool where T : class, new()
		{
			private readonly Stack<T> values = new Stack<T>();

			public int Count => values.Count;

			public T Rent()
			{
				if (TraceRt.On)
				{
					TraceRt.E0((96795240));
				}
				if (values.Count != 0)
				{
					Stack<T> stack = values;
					if (TraceRt.On)
					{
						TraceRt.WS((342472973));
					}
					return stack.Pop();
				}
				return new T();
			}

			public void Return(T value)
			{
				if (TraceRt.On)
				{
					TraceRt.E0((239074232));
				}
				Stack<T> stack = values;
				if (TraceRt.On)
				{
					TraceRt.WS((65375845));
				}
				stack.Push(value);
			}

			public void Clear()
			{
				if (TraceRt.On)
				{
					TraceRt.E0((252036563));
				}
				Stack<T> stack = values;
				if (TraceRt.On)
				{
					TraceRt.WS((179308805));
				}
				stack.Clear();
			}
		}

		private readonly Dictionary<System.Type, IPool> pools = new Dictionary<System.Type, IPool>();

		private readonly BattleThreadGuard threadGuard;

		public long RentCount { get; private set; }

		public long ReturnCount { get; private set; }

		public long CreatedCount { get; private set; }

		public BattleRuntimePool(BattleThreadGuard threadGuard)
		{
			this.threadGuard = threadGuard;
		}

		public T Rent<T>() where T : class, new()
		{
			if (TraceRt.On)
			{
				TraceRt.E0((303712320));
			}
			((BattleThreadGuard)(threadGuard)).AssertLogicDomain((string)("BattleRuntimePool.Rent"));
			Pool<T> pool = GetPool<T>();
			bool flag = pool.Count == 0;
			T result = pool.Rent();
			long num = ((BattleRuntimePool)(this)).RentCount;
			((BattleRuntimePool)(this)).RentCount = (num + (1));
			if (flag)
			{
				num = ((BattleRuntimePool)(this)).CreatedCount;
				((BattleRuntimePool)(this)).CreatedCount = (num + (1));
			}
			return result;
		}

		public void Return<T>(T value, Action<T> reset = null) where T : class, new()
		{
			if (TraceRt.On)
			{
				TraceRt.E0((159024694));
			}
			if (value != null)
			{
				((BattleThreadGuard)(threadGuard)).AssertLogicDomain((string)("BattleRuntimePool.Return"));
				reset?.Invoke(value);
				GetPool<T>().Return(value);
				long num = ((BattleRuntimePool)(this)).ReturnCount;
				((BattleRuntimePool)(this)).ReturnCount = (num + ExprUtility.Xor((-2097817526), (-2097817525)));
			}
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
				Dictionary<System.Type, IPool>.ValueCollection.Enumerator enumerator = pools.Values.GetEnumerator();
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
							((BattleRuntimePool.IPool)(enumerator.Current)).Clear();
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
				Dictionary<System.Type, IPool> dictionary = default;
				while (true)
				{
					Dictionary<System.Type, IPool> dictionary2;
					switch (num)
					{
					case 2:
						dictionary2 = dictionary;
						TraceRt.WS((365158653));
						goto IL_0118;
					default:
						dictionary2 = pools;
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
							((BattleRuntimePool)(this)).RentCount = (0);
							((BattleRuntimePool)(this)).ReturnCount = (0);
							((BattleRuntimePool)(this)).CreatedCount = (0);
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
			TraceRt.E0((328482333));
			goto IL_0020;
		}

		private Pool<T> GetPool<T>() where T : class, new()
		{
			if (TraceRt.On)
			{
				TraceRt.E0((355579080));
			}
			System.Type typeFromHandle = typeof(T);
			if (!pools.TryGetValue(typeFromHandle, out var value))
			{
				value = new Pool<T>();
				Dictionary<System.Type, IPool> dictionary = pools;
				IPool value2 = value;
				if (TraceRt.On)
				{
					TraceRt.WS((275771355));
				}
				dictionary.Add(typeFromHandle, value2);
			}
			return (Pool<T>)value;
		}
	}
}
