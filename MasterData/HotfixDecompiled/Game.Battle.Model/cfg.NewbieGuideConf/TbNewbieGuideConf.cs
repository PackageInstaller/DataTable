namespace cfg.NewbieGuideConf
{
	public class TbNewbieGuideConf : TableBase<CNewbieGuideConf>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CNewbieGuideConf, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CNewbieGuideConf x)
			{
				return new ValueDropdownItem(((cfg.NewbieGuideConf.CNewbieGuideConf)(x)).GuideId + " " + ((cfg.NewbieGuideConf.CNewbieGuideConf)(x)).DisplayName(), ((cfg.NewbieGuideConf.CNewbieGuideConf)(x)).GuideId);
			}
		}

		private readonly Dictionary<int, CNewbieGuideConf> _dataMap;

		private readonly List<CNewbieGuideConf> _dataList;

		public override string NameSpace => "NewbieGuideConf";

		public Dictionary<int, CNewbieGuideConf> DataMap => _dataMap;

		public List<CNewbieGuideConf> DataList => _dataList;

		public CNewbieGuideConf this[int key] => _dataMap[key];

		public TbNewbieGuideConf(ByteBuf _buf)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					CNewbieGuideConf cNewbieGuideConf = cfg.NewbieGuideConf.CNewbieGuideConf.DeserializeCNewbieGuideConf((ByteBuf)(_buf));
					_dataList.Add(cNewbieGuideConf);
					_dataMap.Add(((cfg.NewbieGuideConf.CNewbieGuideConf)(cNewbieGuideConf)).GuideId, cNewbieGuideConf);
					num2 -= 1;
					break;
				}
				default:
					base..ctor();
					_dataMap = new Dictionary<int, CNewbieGuideConf>();
					_dataList = new List<CNewbieGuideConf>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 0:
					if (num2 > 0)
					{
						num = 1;
						continue;
					}
					return;
				}
				num = 0;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 3;
			int num2 = default;
			int num3 = default;
			CNewbieGuideConf cNewbieGuideConf = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (num2 <= 0)
					{
						return;
					}
					num = 0;
					continue;
				case 0:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cNewbieGuideConf = cfg.NewbieGuideConf.CNewbieGuideConf.DeserializeCNewbieGuideConf((ByteBuf)(_buf));
					if (!((TableBase<cfg.NewbieGuideConf.CNewbieGuideConf>)(this)).AddItem((cfg.NewbieGuideConf.CNewbieGuideConf)(cNewbieGuideConf)))
					{
						num = 1;
						continue;
					}
					goto IL_0025;
				case 1:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((cfg.NewbieGuideConf.CNewbieGuideConf)(_dataMap[((cfg.NewbieGuideConf.CNewbieGuideConf)(cNewbieGuideConf)).GuideId])).ReDeserialize((ByteBuf)(_buf));
					goto IL_0025;
				default:
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 2:
					{
						num2 = ExprUtility.Subtract((num2), (1));
						break;
					}
					IL_0025:
					num = 2;
					continue;
				}
				num = 4;
			}
		}

		public override bool AddItem(CNewbieGuideConf item)
		{
			int num = ((item == null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 3:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = (_dataMap.TryAdd(((cfg.NewbieGuideConf.CNewbieGuideConf)(item)).GuideId, item) ? 3 : 1);
					break;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CNewbieGuideConf item)
		{
			int num = ((item != null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 1:
					_dataMap.Remove(((cfg.NewbieGuideConf.CNewbieGuideConf)(item)).GuideId);
					return (byte)(1) != 0;
				case 2:
					num = ((!_dataList.Remove(item)) ? 3 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			Func<CNewbieGuideConf, ValueDropdownItem> func = default;
			List<CNewbieGuideConf> list = default;
			while (true)
			{
				List<CNewbieGuideConf> list2;
				Func<CNewbieGuideConf, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CNewbieGuideConf x) => new ValueDropdownItem(((cfg.NewbieGuideConf.CNewbieGuideConf)(x)).GuideId + " " + ((cfg.NewbieGuideConf.CNewbieGuideConf)(x)).DisplayName(), ((cfg.NewbieGuideConf.CNewbieGuideConf)(x)).GuideId));
					goto IL_0057;
				case 0:
					{
						return ((IEnumerable<cfg.NewbieGuideConf.CNewbieGuideConf>)(list)).Select((Func<cfg.NewbieGuideConf.CNewbieGuideConf, ValueDropdownItem>)(func));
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

		public CNewbieGuideConf GetOrDefault(int key)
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

		public CNewbieGuideConf Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CNewbieGuideConf>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.NewbieGuideConf.CNewbieGuideConf)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CNewbieGuideConf>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.NewbieGuideConf.CNewbieGuideConf)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
