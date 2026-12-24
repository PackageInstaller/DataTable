namespace cfg.buff
{
	public class TbBuff : TableBase<Buff>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<Buff, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(Buff x)
			{
				return new ValueDropdownItem(((Buff)(x)).Id + " " + ((Buff)(x)).DisplayName(), ((Buff)(x)).Id);
			}
		}

		private readonly Dictionary<int, Buff> _dataMap;

		private readonly List<Buff> _dataList;

		public override string NameSpace => "buff";

		public Dictionary<int, Buff> DataMap => _dataMap;

		public List<Buff> DataList => _dataList;

		public Buff this[int key] => _dataMap[key];

		public TbBuff(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					Buff buff = Buff.DeserializeBuff((ByteBuf)(_buf));
					_dataList.Add(buff);
					_dataMap.Add(((Buff)(buff)).Id, buff);
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				}
				default:
					base..ctor();
					_dataMap = new Dictionary<int, Buff>();
					_dataList = new List<Buff>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 2:
					if (num2 > 0)
					{
						num = 1;
						continue;
					}
					return;
				}
				num = 2;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 1;
			int num3 = default;
			int num2 = default;
			Buff buff = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (num3 >= _dataList.Count)
					{
						return;
					}
					num = 0;
					continue;
				case 4:
					num = ((num2 <= 0) ? 6 : 5);
					continue;
				case 6:
					num3 = 0;
					goto IL_0043;
				default:
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 7:
					_dataMap[((Buff)(buff)).Id] = buff;
					goto IL_007c;
				case 0:
				{
					Buff buff2 = _dataList[num3];
					_dataList[num3] = _dataMap[((Buff)(buff2)).Id];
					num3 = ExprUtility.Add((num3), (1));
					goto IL_0043;
				}
				case 5:
					buff = Buff.DeserializeBuff((ByteBuf)(_buf));
					if (!((TableBase<Buff>)(this)).AddItem((Buff)(buff)))
					{
						num = 7;
						continue;
					}
					goto IL_007c;
				case 2:
					{
						num2 = ExprUtility.Subtract((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
						break;
					}
					IL_007c:
					num = 2;
					continue;
					IL_0043:
					num = 3;
					continue;
				}
				num = 4;
			}
		}

		public override bool AddItem(Buff item)
		{
			int num = ((item != null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 1:
					num = ((!_dataMap.TryAdd(((Buff)(item)).Id, item)) ? 3 : 0);
					break;
				case 0:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(Buff item)
		{
			int num = ((item != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((!_dataList.Remove(item)) ? 1 : 2);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					_dataMap.Remove(((Buff)(item)).Id);
					return (byte)(1) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			List<Buff> list = default;
			Func<Buff, ValueDropdownItem> func = default;
			while (true)
			{
				List<Buff> list2;
				Func<Buff, ValueDropdownItem> func2;
				switch (num)
				{
				case 0:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (Buff x) => new ValueDropdownItem(((Buff)(x)).Id + " " + ((Buff)(x)).DisplayName(), ((Buff)(x)).Id));
					goto IL_0057;
				default:
					list2 = _dataList;
					func2 = <>c.<>9__8_0;
					if (func2 == null)
					{
						func = func2;
						list = list2;
						num = 0;
						break;
					}
					goto IL_0057;
				case 2:
					{
						return ((IEnumerable<Buff>)(list)).Select((Func<Buff, ValueDropdownItem>)(func));
					}
					IL_0057:
					func = func2;
					list = list2;
					num = 2;
					break;
				}
			}
		}

		public override IEnumerable GetDataList()
		{
			return _dataList;
		}

		public T GetOrDefaultAs<T>(int key) where T : Buff
		{
			if (!_dataMap.TryGetValue(key, out var value))
			{
				return null;
			}
			return (T)value;
		}

		public T GetAs<T>(int key) where T : Buff
		{
			return (T)_dataMap[key];
		}

		public Buff GetOrDefault(int key)
		{
			switch (0)
			{
			default:
			{
				if (!_dataMap.TryGetValue(key, out var value))
				{
					return null;
				}
				return value;
			}
			}
		}

		public Buff Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<Buff>.Enumerator enumerator = _dataList.GetEnumerator();
				try
				{
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 1;
								continue;
							}
							break;
						}
						((Buff)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
		}

		public void TranslateText(Func<string, string, string> translator)
		{
			switch (0)
			{
			default:
			{
				List<Buff>.Enumerator enumerator = _dataList.GetEnumerator();
				try
				{
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 1;
								continue;
							}
							break;
						}
						((Buff)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
		}
	}
}
