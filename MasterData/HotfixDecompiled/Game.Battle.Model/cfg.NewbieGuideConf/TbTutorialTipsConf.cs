namespace cfg.NewbieGuideConf
{
	public class TbTutorialTipsConf : TableBase<CTutorialTipsConf>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CTutorialTipsConf, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CTutorialTipsConf x)
			{
				return new ValueDropdownItem(((CTutorialTipsConf)(x)).TipsID + " " + ((CTutorialTipsConf)(x)).DisplayName(), ((CTutorialTipsConf)(x)).TipsID);
			}
		}

		private readonly Dictionary<int, CTutorialTipsConf> _dataMap;

		private readonly List<CTutorialTipsConf> _dataList;

		public override string NameSpace => "NewbieGuideConf";

		public Dictionary<int, CTutorialTipsConf> DataMap => _dataMap;

		public List<CTutorialTipsConf> DataList => _dataList;

		public CTutorialTipsConf this[int key] => _dataMap[key];

		public TbTutorialTipsConf(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1604_default;
			__obf_state_1604_default:
				base..ctor();
				_dataMap = new Dictionary<int, CTutorialTipsConf>();
				_dataList = new List<CTutorialTipsConf>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_001a;
			__obf_state_1604_1:
				if (num2 > 0)
				{
					goto __obf_state_1604_2;
				}
				return;
			__obf_state_1604_2:
				{
					CTutorialTipsConf cTutorialTipsConf = CTutorialTipsConf.DeserializeCTutorialTipsConf((ByteBuf)(_buf));
					_dataList.Add(cTutorialTipsConf);
					_dataMap.Add(((CTutorialTipsConf)(cTutorialTipsConf)).TipsID, cTutorialTipsConf);
					num2 = ExprUtility.Subtract((num2), (1));
					goto IL_001a;
				}
			IL_001a:
				goto __obf_state_1604_1;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
			CTutorialTipsConf cTutorialTipsConf = default;
						goto __obf_state_1605_default;
			__obf_state_1605_4:
				num2 -= 1;
				goto IL_008f;
			__obf_state_1605_3:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((CTutorialTipsConf)(_dataMap[((CTutorialTipsConf)(cTutorialTipsConf)).TipsID])).ReDeserialize((ByteBuf)(_buf));
				goto IL_003a;
			__obf_state_1605_default:
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_008f;
			__obf_state_1605_0:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				cTutorialTipsConf = CTutorialTipsConf.DeserializeCTutorialTipsConf((ByteBuf)(_buf));
				if (!((TableBase<CTutorialTipsConf>)(this)).AddItem((CTutorialTipsConf)(cTutorialTipsConf)))
				{
					goto __obf_state_1605_3;
				}
				goto IL_003a;
			__obf_state_1605_1:
				{
					if (num2 > 0)
					{
						goto __obf_state_1605_0;
					}
					return;
				}
			IL_008f:
				goto __obf_state_1605_1;
			IL_003a:
				goto __obf_state_1605_4;


		}

		public override bool AddItem(CTutorialTipsConf item)
		{
			int num = ((item == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 1:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 3:
					num = (_dataMap.TryAdd(((CTutorialTipsConf)(item)).TipsID, item) ? 1 : 2);
					break;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CTutorialTipsConf item)
		{
			int num = ((item != null) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					_dataMap.Remove(((CTutorialTipsConf)(item)).TipsID);
					return (byte)(1) != 0;
				case 0:
					num = (_dataList.Remove(item) ? 3 : 1);
					break;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			Func<CTutorialTipsConf, ValueDropdownItem> func = default;
			List<CTutorialTipsConf> list = default;
			while (true)
			{
				List<CTutorialTipsConf> list2;
				Func<CTutorialTipsConf, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CTutorialTipsConf x) => new ValueDropdownItem(((CTutorialTipsConf)(x)).TipsID + " " + ((CTutorialTipsConf)(x)).DisplayName(), ((CTutorialTipsConf)(x)).TipsID));
					goto IL_0057;
				case 0:
					{
						return ((IEnumerable<CTutorialTipsConf>)(list)).Select((Func<CTutorialTipsConf, ValueDropdownItem>)(func));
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

		public CTutorialTipsConf GetOrDefault(int key)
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

		public CTutorialTipsConf Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CTutorialTipsConf>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CTutorialTipsConf)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CTutorialTipsConf>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CTutorialTipsConf)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
