namespace cfg.News
{
	public class TbNews : TableBase<CNews>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CNews, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CNews x)
			{
				return new ValueDropdownItem(((CNews)(x)).ID + " " + ((CNews)(x)).DisplayName(), ((CNews)(x)).ID);
			}
		}

		private readonly Dictionary<int, CNews> _dataMap;

		private readonly List<CNews> _dataList;

		public override string NameSpace => "News";

		public Dictionary<int, CNews> DataMap => _dataMap;

		public List<CNews> DataList => _dataList;

		public CNews this[int key] => _dataMap[key];

		public TbNews(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1595_default;
			__obf_state_1595_1:
				{
					CNews cNews = CNews.DeserializeCNews((ByteBuf)(_buf));
					_dataList.Add(cNews);
					_dataMap.Add(((CNews)(cNews)).ID, cNews);
					num2 -= 1;
					goto IL_0022;
				}
			__obf_state_1595_2:
				if (num2 > 0)
				{
					goto __obf_state_1595_1;
				}
				return;
			__obf_state_1595_default:
				{
					base..ctor();
					_dataMap = new Dictionary<int, CNews>();
					_dataList = new List<CNews>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0022;
				}
			IL_0022:
				goto __obf_state_1595_2;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 1;
			int num3 = default;
			int num2 = default;
			CNews cNews = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num3 -= 1;
					break;
				default:
					num3 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 2:
					if (num3 > 0)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					num2 = ((ByteBuf)(_buf)).ReaderIndex;
					cNews = CNews.DeserializeCNews((ByteBuf)(_buf));
					if (!((TableBase<CNews>)(this)).AddItem((CNews)(cNews)))
					{
						num = 3;
						continue;
					}
					goto IL_0060;
				case 3:
					{
						((ByteBuf)(_buf)).ReaderIndex = (num2);
						((CNews)(_dataMap[((CNews)(cNews)).ID])).ReDeserialize((ByteBuf)(_buf));
						goto IL_0060;
					}
					IL_0060:
					num = 4;
					continue;
				}
				num = 2;
			}
		}

		public override bool AddItem(CNews item)
		{
			int num = ((item != null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((!_dataMap.TryAdd(((CNews)(item)).ID, item)) ? 1 : 0);
					break;
				case 0:
					_dataList.Add(item);
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CNews item)
		{
			int num = ((item == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 3:
					num = ((!_dataList.Remove(item)) ? 1 : 2);
					break;
				case 2:
					_dataMap.Remove(((CNews)(item)).ID);
					return (byte)(1) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			List<CNews> list = default;
			Func<CNews, ValueDropdownItem> func = default;
			while (true)
			{
				List<CNews> list2;
				Func<CNews, ValueDropdownItem> func2;
				switch (num)
				{
				case 0:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CNews x) => new ValueDropdownItem(((CNews)(x)).ID + " " + ((CNews)(x)).DisplayName(), ((CNews)(x)).ID));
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
				case 1:
					{
						return ((IEnumerable<CNews>)(list)).Select((Func<CNews, ValueDropdownItem>)(func));
					}
					IL_0057:
					func = func2;
					list = list2;
					num = 1;
					break;
				}
			}
		}

		public override IEnumerable GetDataList()
		{
			return _dataList;
		}

		public CNews GetOrDefault(int key)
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

		public CNews Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CNews>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CNews)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CNews>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CNews)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
