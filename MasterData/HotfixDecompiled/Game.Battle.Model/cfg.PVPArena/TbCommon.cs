namespace cfg.PVPArena
{
	public class TbCommon : TableBase<CCommon>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CCommon, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CCommon x)
			{
				return new ValueDropdownItem(((cfg.PVPArena.CCommon)(x)).MaxWinCnt + " " + ((cfg.PVPArena.CCommon)(x)).DisplayName(), ((cfg.PVPArena.CCommon)(x)).MaxWinCnt);
			}
		}

		private readonly Dictionary<int, CCommon> _dataMap;

		private readonly List<CCommon> _dataList;

		public override string NameSpace => "PVPArena";

		public Dictionary<int, CCommon> DataMap => _dataMap;

		public List<CCommon> DataList => _dataList;

		public CCommon this[int key] => _dataMap[key];

		public TbCommon(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (num2 <= 0)
					{
						return;
					}
					num = 1;
					continue;
				default:
					base..ctor();
					_dataMap = new Dictionary<int, CCommon>();
					_dataList = new List<CCommon>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 1:
				{
					CCommon cCommon = cfg.PVPArena.CCommon.DeserializeCCommon((ByteBuf)(_buf));
					_dataList.Add(cCommon);
					_dataMap.Add(((cfg.PVPArena.CCommon)(cCommon)).MaxWinCnt, cCommon);
					num2 -= 1;
					break;
				}
				}
				num = 2;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 4;
			int num2 = default;
			CCommon cCommon = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((ByteBuf)(_buf)).ReaderIndex = (num2);
					((cfg.PVPArena.CCommon)(_dataMap[((cfg.PVPArena.CCommon)(cCommon)).MaxWinCnt])).ReDeserialize((ByteBuf)(_buf));
					break;
				case 2:
					num3 = ExprUtility.Subtract((num3), (1));
					goto IL_006a;
				case 3:
					if (num3 > 0)
					{
						num = 0;
						continue;
					}
					return;
				default:
					num3 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_006a;
				case 0:
					{
						num2 = ((ByteBuf)(_buf)).ReaderIndex;
						cCommon = cfg.PVPArena.CCommon.DeserializeCCommon((ByteBuf)(_buf));
						if (!((TableBase<cfg.PVPArena.CCommon>)(this)).AddItem((cfg.PVPArena.CCommon)(cCommon)))
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_006a:
					num = 3;
					continue;
				}
				num = 2;
			}
		}

		public override bool AddItem(CCommon item)
		{
			int num = ((item == null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = (_dataMap.TryAdd(((cfg.PVPArena.CCommon)(item)).MaxWinCnt, item) ? 3 : 0);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(CCommon item)
		{
			int num = ((item != null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 2:
					num = ((!_dataList.Remove(item)) ? 3 : 1);
					break;
				case 1:
					_dataMap.Remove(((cfg.PVPArena.CCommon)(item)).MaxWinCnt);
					return (byte)(1) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			Func<CCommon, ValueDropdownItem> func = default;
			List<CCommon> list = default;
			while (true)
			{
				List<CCommon> list2;
				Func<CCommon, ValueDropdownItem> func2;
				switch (num)
				{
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
				case 0:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CCommon x) => new ValueDropdownItem(((cfg.PVPArena.CCommon)(x)).MaxWinCnt + " " + ((cfg.PVPArena.CCommon)(x)).DisplayName(), ((cfg.PVPArena.CCommon)(x)).MaxWinCnt));
					goto IL_0057;
				case 2:
					{
						return ((IEnumerable<cfg.PVPArena.CCommon>)(list)).Select((Func<cfg.PVPArena.CCommon, ValueDropdownItem>)(func));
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

		public CCommon GetOrDefault(int key)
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

		public CCommon Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CCommon>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.PVPArena.CCommon)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CCommon>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.PVPArena.CCommon)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
