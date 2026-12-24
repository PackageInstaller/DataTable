namespace cfg.Danmaku
{
	public class TbDanmaku : TableBase<CDanmaku>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CDanmaku, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CDanmaku x)
			{
				return new ValueDropdownItem(((CDanmaku)(x)).ID + " " + ((CDanmaku)(x)).DisplayName(), ((CDanmaku)(x)).ID);
			}
		}

		private readonly Dictionary<int, CDanmaku> _dataMap;

		private readonly List<CDanmaku> _dataList;

		public override string NameSpace => "Danmaku";

		public Dictionary<int, CDanmaku> DataMap => _dataMap;

		public List<CDanmaku> DataList => _dataList;

		public CDanmaku this[int key] => _dataMap[key];

		public TbDanmaku(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1647_default;
			__obf_state_1647_default:
				base..ctor();
				_dataMap = new Dictionary<int, CDanmaku>();
				_dataList = new List<CDanmaku>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_001a;
			__obf_state_1647_1:
				{
					CDanmaku cDanmaku = CDanmaku.DeserializeCDanmaku((ByteBuf)(_buf));
					_dataList.Add(cDanmaku);
					_dataMap.Add(((CDanmaku)(cDanmaku)).ID, cDanmaku);
					num2 = ExprUtility.Subtract((num2), (1));
					goto IL_001a;
				}
			__obf_state_1647_0:
				{
					if (num2 <= 0)
					{
						return;
					}
					goto __obf_state_1647_1;
				}
			IL_001a:
				goto __obf_state_1647_0;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
			CDanmaku cDanmaku = default;
						goto __obf_state_1648_default;
			__obf_state_1648_default:
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0022;
			__obf_state_1648_3:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((CDanmaku)(_dataMap[((CDanmaku)(cDanmaku)).ID])).ReDeserialize((ByteBuf)(_buf));
				goto IL_007f;
			__obf_state_1648_1:
				num2 -= 1;
				goto IL_0022;
			__obf_state_1648_0:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				cDanmaku = CDanmaku.DeserializeCDanmaku((ByteBuf)(_buf));
				if (!((TableBase<CDanmaku>)(this)).AddItem((CDanmaku)(cDanmaku)))
				{
					goto __obf_state_1648_3;
				}
				goto IL_007f;
			__obf_state_1648_4:
				{
					if (num2 > 0)
					{
						goto __obf_state_1648_0;
					}
					return;
				}
			IL_0022:
				goto __obf_state_1648_4;
			IL_007f:
				goto __obf_state_1648_1;


		}

		public override bool AddItem(CDanmaku item)
		{
			int num = ((item == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 3:
					num = ((!_dataMap.TryAdd(((CDanmaku)(item)).ID, item)) ? 2 : 1);
					break;
				case 1:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CDanmaku item)
		{
			int num = ((item == null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((!_dataList.Remove(item)) ? 1 : 3);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					_dataMap.Remove(((CDanmaku)(item)).ID);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			Func<CDanmaku, ValueDropdownItem> func = default;
			List<CDanmaku> list = default;
			while (true)
			{
				List<CDanmaku> list2;
				Func<CDanmaku, ValueDropdownItem> func2;
				switch (num)
				{
				default:
					list2 = _dataList;
					func2 = <>c.<>9__8_0;
					if (func2 == null)
					{
						func = func2;
						list = list2;
						num = 2;
						break;
					}
					goto IL_0057;
				case 2:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CDanmaku x) => new ValueDropdownItem(((CDanmaku)(x)).ID + " " + ((CDanmaku)(x)).DisplayName(), ((CDanmaku)(x)).ID));
					goto IL_0057;
				case 0:
					{
						return ((IEnumerable<CDanmaku>)(list)).Select((Func<CDanmaku, ValueDropdownItem>)(func));
					}
					IL_0057:
					func = func2;
					list = list2;
					num = 0;
					break;
				}
			}
		}

		public override IEnumerable GetDataList()
		{
			return _dataList;
		}

		public CDanmaku GetOrDefault(int key)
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

		public CDanmaku Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CDanmaku>.Enumerator enumerator = _dataList.GetEnumerator();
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
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								return;
							}
							break;
						}
						((CDanmaku)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CDanmaku>.Enumerator enumerator = _dataList.GetEnumerator();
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
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								return;
							}
							break;
						}
						((CDanmaku)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
