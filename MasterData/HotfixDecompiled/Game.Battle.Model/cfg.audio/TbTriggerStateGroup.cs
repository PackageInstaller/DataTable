namespace cfg.audio
{
	public class TbTriggerStateGroup : TableBase<CTriggerStateGroup>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CTriggerStateGroup, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CTriggerStateGroup x)
			{
				return new ValueDropdownItem(((CTriggerStateGroup)(x)).EventName + " " + ((CTriggerStateGroup)(x)).DisplayName(), ((CTriggerStateGroup)(x)).EventName);
			}
		}

		private readonly Dictionary<string, CTriggerStateGroup> _dataMap;

		private readonly List<CTriggerStateGroup> _dataList;

		public override string NameSpace => "audio";

		public Dictionary<string, CTriggerStateGroup> DataMap => _dataMap;

		public List<CTriggerStateGroup> DataList => _dataList;

		public CTriggerStateGroup this[string key] => _dataMap[key];

		public TbTriggerStateGroup(ByteBuf _buf)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					CTriggerStateGroup cTriggerStateGroup = CTriggerStateGroup.DeserializeCTriggerStateGroup((ByteBuf)(_buf));
					_dataList.Add(cTriggerStateGroup);
					_dataMap.Add(((CTriggerStateGroup)(cTriggerStateGroup)).EventName, cTriggerStateGroup);
					num2 = ExprUtility.Subtract((num2), (1));
					break;
				}
				default:
					base..ctor();
					_dataMap = new Dictionary<string, CTriggerStateGroup>();
					_dataList = new List<CTriggerStateGroup>();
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
			int num = 2;
			int num3 = default;
			int num2 = default;
			CTriggerStateGroup cTriggerStateGroup = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (num3 <= 0)
					{
						return;
					}
					num = 4;
					continue;
				case 1:
					num3 -= 1;
					break;
				default:
					num3 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 4:
					num2 = ((ByteBuf)(_buf)).ReaderIndex;
					cTriggerStateGroup = CTriggerStateGroup.DeserializeCTriggerStateGroup((ByteBuf)(_buf));
					if (!((TableBase<CTriggerStateGroup>)(this)).AddItem((CTriggerStateGroup)(cTriggerStateGroup)))
					{
						num = 3;
						continue;
					}
					goto IL_0035;
				case 3:
					{
						((ByteBuf)(_buf)).ReaderIndex = (num2);
						((CTriggerStateGroup)(_dataMap[((CTriggerStateGroup)(cTriggerStateGroup)).EventName])).ReDeserialize((ByteBuf)(_buf));
						goto IL_0035;
					}
					IL_0035:
					num = 1;
					continue;
				}
				num = 0;
			}
		}

		public override bool AddItem(CTriggerStateGroup item)
		{
			int num = ((item != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 2:
					_dataList.Add(item);
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((!_dataMap.TryAdd(((CTriggerStateGroup)(item)).EventName, item)) ? 1 : 2);
					break;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CTriggerStateGroup item)
		{
			int num = ((item == null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					_dataMap.Remove(((CTriggerStateGroup)(item)).EventName);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((!_dataList.Remove(item)) ? 1 : 0);
					break;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			Func<CTriggerStateGroup, ValueDropdownItem> func = default;
			List<CTriggerStateGroup> list = default;
			while (true)
			{
				List<CTriggerStateGroup> list2;
				Func<CTriggerStateGroup, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CTriggerStateGroup x) => new ValueDropdownItem(((CTriggerStateGroup)(x)).EventName + " " + ((CTriggerStateGroup)(x)).DisplayName(), ((CTriggerStateGroup)(x)).EventName));
					goto IL_0057;
				case 0:
					{
						return ((IEnumerable<CTriggerStateGroup>)(list)).Select((Func<CTriggerStateGroup, ValueDropdownItem>)(func));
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

		public CTriggerStateGroup GetOrDefault(string key)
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

		public CTriggerStateGroup Get(string key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CTriggerStateGroup>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CTriggerStateGroup)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CTriggerStateGroup>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CTriggerStateGroup)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
