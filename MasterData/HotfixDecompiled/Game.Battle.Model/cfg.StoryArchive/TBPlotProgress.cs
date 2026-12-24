namespace cfg.StoryArchive
{
	public class TBPlotProgress : TableBase<CPlotProgress>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CPlotProgress, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CPlotProgress x)
			{
				return new ValueDropdownItem(((cfg.StoryArchive.CPlotProgress)(x)).ID + " " + ((cfg.StoryArchive.CPlotProgress)(x)).DisplayName(), ((cfg.StoryArchive.CPlotProgress)(x)).ID);
			}
		}

		private readonly Dictionary<int, CPlotProgress> _dataMap;

		private readonly List<CPlotProgress> _dataList;

		public override string NameSpace => "StoryArchive";

		public Dictionary<int, CPlotProgress> DataMap => _dataMap;

		public List<CPlotProgress> DataList => _dataList;

		public CPlotProgress this[int key] => _dataMap[key];

		public TBPlotProgress(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1538_default;
			__obf_state_1538_0:
				{
					CPlotProgress cPlotProgress = cfg.StoryArchive.CPlotProgress.DeserializeCPlotProgress((ByteBuf)(_buf));
					_dataList.Add(cPlotProgress);
					_dataMap.Add(((cfg.StoryArchive.CPlotProgress)(cPlotProgress)).ID, cPlotProgress);
					num2 -= 1;
					goto IL_0061;
				}
			__obf_state_1538_default:
				base..ctor();
				_dataMap = new Dictionary<int, CPlotProgress>();
				_dataList = new List<CPlotProgress>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0061;
			__obf_state_1538_2:
				{
					if (num2 > 0)
					{
						goto __obf_state_1538_0;
					}
					return;
				}
			IL_0061:
				goto __obf_state_1538_2;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			CPlotProgress cPlotProgress = default;
			int num2 = default;
						goto __obf_state_1539_default;
			__obf_state_1539_4:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				cPlotProgress = cfg.StoryArchive.CPlotProgress.DeserializeCPlotProgress((ByteBuf)(_buf));
				if (!((TableBase<cfg.StoryArchive.CPlotProgress>)(this)).AddItem((cfg.StoryArchive.CPlotProgress)(cPlotProgress)))
				{
					goto __obf_state_1539_2;
				}
				goto IL_005a;
			__obf_state_1539_1:
				num2 -= 1;
				goto IL_00a7;
			__obf_state_1539_default:
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_00a7;
			__obf_state_1539_2:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((cfg.StoryArchive.CPlotProgress)(_dataMap[((cfg.StoryArchive.CPlotProgress)(cPlotProgress)).ID])).ReDeserialize((ByteBuf)(_buf));
				goto IL_005a;
			__obf_state_1539_3:
				{
					if (num2 > 0)
					{
						goto __obf_state_1539_4;
					}
					return;
				}
			IL_005a:
				goto __obf_state_1539_1;
			IL_00a7:
				goto __obf_state_1539_3;


		}

		public override bool AddItem(CPlotProgress item)
		{
			int num = ((item == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((!_dataMap.TryAdd(((cfg.StoryArchive.CPlotProgress)(item)).ID, item)) ? 1 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CPlotProgress item)
		{
			int num = ((item == null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = (_dataList.Remove(item) ? 3 : 1);
					break;
				case 3:
					_dataMap.Remove(((cfg.StoryArchive.CPlotProgress)(item)).ID);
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
			Func<CPlotProgress, ValueDropdownItem> func = default;
			List<CPlotProgress> list = default;
			while (true)
			{
				List<CPlotProgress> list2;
				Func<CPlotProgress, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CPlotProgress x) => new ValueDropdownItem(((cfg.StoryArchive.CPlotProgress)(x)).ID + " " + ((cfg.StoryArchive.CPlotProgress)(x)).DisplayName(), ((cfg.StoryArchive.CPlotProgress)(x)).ID));
					goto IL_0057;
				case 1:
					{
						return ((IEnumerable<cfg.StoryArchive.CPlotProgress>)(list)).Select((Func<cfg.StoryArchive.CPlotProgress, ValueDropdownItem>)(func));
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

		public CPlotProgress GetOrDefault(int key)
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

		public CPlotProgress Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CPlotProgress>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.StoryArchive.CPlotProgress)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CPlotProgress>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.StoryArchive.CPlotProgress)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
