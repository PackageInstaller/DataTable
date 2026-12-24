namespace cfg.TaskConf
{
	public class TbTaskDataTest : TableBase<CTaskData>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CTaskData, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CTaskData x)
			{
				return new ValueDropdownItem(((cfg.TaskConf.CTaskData)(x)).Id + " " + ((cfg.TaskConf.CTaskData)(x)).DisplayName(), ((cfg.TaskConf.CTaskData)(x)).Id);
			}
		}

		private readonly Dictionary<int, CTaskData> _dataMap;

		private readonly List<CTaskData> _dataList;

		public override string NameSpace => "TaskConf";

		public Dictionary<int, CTaskData> DataMap => _dataMap;

		public List<CTaskData> DataList => _dataList;

		public CTaskData this[int key] => _dataMap[key];

		public TbTaskDataTest(ByteBuf _buf)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					CTaskData cTaskData = cfg.TaskConf.CTaskData.DeserializeCTaskData((ByteBuf)(_buf));
					_dataList.Add(cTaskData);
					_dataMap.Add(((cfg.TaskConf.CTaskData)(cTaskData)).Id, cTaskData);
					num2 -= 1;
					break;
				}
				default:
					base..ctor();
					_dataMap = new Dictionary<int, CTaskData>();
					_dataList = new List<CTaskData>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 0:
					if (num2 <= 0)
					{
						return;
					}
					num = 1;
					continue;
				}
				num = 0;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 3;
			int num2 = default;
			int num3 = default;
			CTaskData cTaskData = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (num2 <= 0)
					{
						return;
					}
					num = 4;
					continue;
				case 1:
					num2 = ExprUtility.Subtract((num2), (1));
					break;
				case 4:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cTaskData = cfg.TaskConf.CTaskData.DeserializeCTaskData((ByteBuf)(_buf));
					if (!((TableBase<cfg.TaskConf.CTaskData>)(this)).AddItem((cfg.TaskConf.CTaskData)(cTaskData)))
					{
						num = 0;
						continue;
					}
					goto IL_0025;
				case 0:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((cfg.TaskConf.CTaskData)(_dataMap[((cfg.TaskConf.CTaskData)(cTaskData)).Id])).ReDeserialize((ByteBuf)(_buf));
					goto IL_0025;
				default:
					{
						num2 = ((ByteBuf)(_buf)).ReadSize();
						break;
					}
					IL_0025:
					num = 1;
					continue;
				}
				num = 2;
			}
		}

		public override bool AddItem(CTaskData item)
		{
			int num = ((item != null) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = (_dataMap.TryAdd(((cfg.TaskConf.CTaskData)(item)).Id, item) ? 3 : 1);
					break;
				case 3:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CTaskData item)
		{
			int num = ((item == null) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				case 1:
					_dataMap.Remove(((cfg.TaskConf.CTaskData)(item)).Id);
					return (byte)(1) != 0;
				case 2:
					num = (_dataList.Remove(item) ? 1 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			Func<CTaskData, ValueDropdownItem> func = default;
			List<CTaskData> list = default;
			while (true)
			{
				List<CTaskData> list2;
				Func<CTaskData, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CTaskData x) => new ValueDropdownItem(((cfg.TaskConf.CTaskData)(x)).Id + " " + ((cfg.TaskConf.CTaskData)(x)).DisplayName(), ((cfg.TaskConf.CTaskData)(x)).Id));
					goto IL_0057;
				case 1:
					{
						return ((IEnumerable<cfg.TaskConf.CTaskData>)(list)).Select((Func<cfg.TaskConf.CTaskData, ValueDropdownItem>)(func));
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

		public CTaskData GetOrDefault(int key)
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

		public CTaskData Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CTaskData>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.TaskConf.CTaskData)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CTaskData>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.TaskConf.CTaskData)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
