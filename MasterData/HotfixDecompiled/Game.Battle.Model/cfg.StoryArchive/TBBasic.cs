namespace cfg.StoryArchive
{
	public class TBBasic : TableBase<CBasic>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CBasic, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CBasic x)
			{
				return new ValueDropdownItem(((cfg.StoryArchive.CBasic)(x)).StoryID + " " + ((cfg.StoryArchive.CBasic)(x)).DisplayName(), ((cfg.StoryArchive.CBasic)(x)).StoryID);
			}
		}

		private readonly Dictionary<int, CBasic> _dataMap;

		private readonly List<CBasic> _dataList;

		public override string NameSpace => "StoryArchive";

		public Dictionary<int, CBasic> DataMap => _dataMap;

		public List<CBasic> DataList => _dataList;

		public CBasic this[int key] => _dataMap[key];

		public TBBasic(ByteBuf _buf)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (num2 > 0)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
				{
					CBasic cBasic = cfg.StoryArchive.CBasic.DeserializeCBasic((ByteBuf)(_buf));
					_dataList.Add(cBasic);
					_dataMap.Add(((cfg.StoryArchive.CBasic)(cBasic)).StoryID, cBasic);
					num2 = ExprUtility.Subtract((num2), (1));
					break;
				}
				default:
					base..ctor();
					_dataMap = new Dictionary<int, CBasic>();
					_dataList = new List<CBasic>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				}
				num = 1;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 4;
			int num3 = default;
			int num2 = default;
			CBasic cBasic = default;
			while (true)
			{
				switch (num)
				{
				default:
					num3 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 3:
					num3 -= 1;
					break;
				case 2:
					if (num3 <= 0)
					{
						return;
					}
					num = 1;
					continue;
				case 1:
					num2 = ((ByteBuf)(_buf)).ReaderIndex;
					cBasic = cfg.StoryArchive.CBasic.DeserializeCBasic((ByteBuf)(_buf));
					if (!((TableBase<cfg.StoryArchive.CBasic>)(this)).AddItem((cfg.StoryArchive.CBasic)(cBasic)))
					{
						num = 0;
						continue;
					}
					goto IL_0061;
				case 0:
					{
						((ByteBuf)(_buf)).ReaderIndex = (num2);
						((cfg.StoryArchive.CBasic)(_dataMap[((cfg.StoryArchive.CBasic)(cBasic)).StoryID])).ReDeserialize((ByteBuf)(_buf));
						goto IL_0061;
					}
					IL_0061:
					num = 3;
					continue;
				}
				num = 2;
			}
		}

		public override bool AddItem(CBasic item)
		{
			int num = ((item != null) ? 3 : 2);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 0:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 3:
					num = (_dataMap.TryAdd(((cfg.StoryArchive.CBasic)(item)).StoryID, item) ? 0 : 1);
					break;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CBasic item)
		{
			int num = ((item != null) ? 2 : 1);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = (_dataList.Remove(item) ? 3 : 0);
					break;
				case 3:
					_dataMap.Remove(((cfg.StoryArchive.CBasic)(item)).StoryID);
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			List<CBasic> list = default;
			Func<CBasic, ValueDropdownItem> func = default;
			while (true)
			{
				List<CBasic> list2;
				Func<CBasic, ValueDropdownItem> func2;
				switch (num)
				{
				case 2:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CBasic x) => new ValueDropdownItem(((cfg.StoryArchive.CBasic)(x)).StoryID + " " + ((cfg.StoryArchive.CBasic)(x)).DisplayName(), ((cfg.StoryArchive.CBasic)(x)).StoryID));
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
						return ((IEnumerable<cfg.StoryArchive.CBasic>)(list)).Select((Func<cfg.StoryArchive.CBasic, ValueDropdownItem>)(func));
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

		public CBasic GetOrDefault(int key)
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

		public CBasic Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CBasic>.Enumerator enumerator = _dataList.GetEnumerator();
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
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 0;
								continue;
							}
							break;
						}
						((cfg.StoryArchive.CBasic)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CBasic>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.StoryArchive.CBasic)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
