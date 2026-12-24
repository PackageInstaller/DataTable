namespace cfg.Board
{
	public class TbCharacterAttrShowConf : TableBase<CCharacterAttrShowConf>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CCharacterAttrShowConf, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CCharacterAttrShowConf x)
			{
				return new ValueDropdownItem(((CCharacterAttrShowConf)(x)).Idx + " " + ((CCharacterAttrShowConf)(x)).DisplayName(), ((CCharacterAttrShowConf)(x)).Idx);
			}
		}

		private readonly Dictionary<int, CCharacterAttrShowConf> _dataMap;

		private readonly List<CCharacterAttrShowConf> _dataList;

		public override string NameSpace => "Board";

		public Dictionary<int, CCharacterAttrShowConf> DataMap => _dataMap;

		public List<CCharacterAttrShowConf> DataList => _dataList;

		public CCharacterAttrShowConf this[int key] => _dataMap[key];

		public TbCharacterAttrShowConf(ByteBuf _buf)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					CCharacterAttrShowConf cCharacterAttrShowConf = CCharacterAttrShowConf.DeserializeCCharacterAttrShowConf((ByteBuf)(_buf));
					_dataList.Add(cCharacterAttrShowConf);
					_dataMap.Add(((CCharacterAttrShowConf)(cCharacterAttrShowConf)).Idx, cCharacterAttrShowConf);
					num2 -= 1;
					break;
				}
				case 2:
					if (num2 > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 0;
						continue;
					}
					return;
				default:
					base..ctor();
					_dataMap = new Dictionary<int, CCharacterAttrShowConf>();
					_dataList = new List<CCharacterAttrShowConf>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				}
				num = 2;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 4;
			int num3 = default;
			int num2 = default;
			CCharacterAttrShowConf cCharacterAttrShowConf = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num3 = ExprUtility.Subtract((num3), (1));
					goto IL_0022;
				case 2:
					if (num3 <= 0)
					{
						return;
					}
					num = 3;
					continue;
				case 0:
					((ByteBuf)(_buf)).ReaderIndex = (num2);
					((CCharacterAttrShowConf)(_dataMap[((CCharacterAttrShowConf)(cCharacterAttrShowConf)).Idx])).ReDeserialize((ByteBuf)(_buf));
					break;
				default:
					num3 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0022;
				case 3:
					{
						num2 = ((ByteBuf)(_buf)).ReaderIndex;
						cCharacterAttrShowConf = CCharacterAttrShowConf.DeserializeCCharacterAttrShowConf((ByteBuf)(_buf));
						if (!((TableBase<CCharacterAttrShowConf>)(this)).AddItem((CCharacterAttrShowConf)(cCharacterAttrShowConf)))
						{
							num = 0;
							continue;
						}
						break;
					}
					IL_0022:
					num = 2;
					continue;
				}
				num = 1;
			}
		}

		public override bool AddItem(CCharacterAttrShowConf item)
		{
			int num = ((item != null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 2:
					num = (_dataMap.TryAdd(((CCharacterAttrShowConf)(item)).Idx, item) ? 0 : 1);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CCharacterAttrShowConf item)
		{
			int num = ((item == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((!_dataList.Remove(item)) ? 1 : 2);
					break;
				case 2:
					_dataMap.Remove(((CCharacterAttrShowConf)(item)).Idx);
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			List<CCharacterAttrShowConf> list = default;
			Func<CCharacterAttrShowConf, ValueDropdownItem> func = default;
			while (true)
			{
				List<CCharacterAttrShowConf> list2;
				Func<CCharacterAttrShowConf, ValueDropdownItem> func2;
				switch (num)
				{
				case 2:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CCharacterAttrShowConf x) => new ValueDropdownItem(((CCharacterAttrShowConf)(x)).Idx + " " + ((CCharacterAttrShowConf)(x)).DisplayName(), ((CCharacterAttrShowConf)(x)).Idx));
					goto IL_0057;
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
				case 1:
					{
						return ((IEnumerable<CCharacterAttrShowConf>)(list)).Select((Func<CCharacterAttrShowConf, ValueDropdownItem>)(func));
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

		public CCharacterAttrShowConf GetOrDefault(int key)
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

		public CCharacterAttrShowConf Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CCharacterAttrShowConf>.Enumerator enumerator = _dataList.GetEnumerator();
				try
				{
					while (true)
					{
						int num = 1;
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
								return;
							}
							break;
						}
						((CCharacterAttrShowConf)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CCharacterAttrShowConf>.Enumerator enumerator = _dataList.GetEnumerator();
				try
				{
					while (true)
					{
						int num = 1;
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
								return;
							}
							break;
						}
						((CCharacterAttrShowConf)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
