namespace cfg.story
{
	public class TbCEditorHangingBoneName : TableBase<CEditorHangingBoneName>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CEditorHangingBoneName, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CEditorHangingBoneName x)
			{
				return new ValueDropdownItem(((CEditorHangingBoneName)(x)).HangingName + " " + ((CEditorHangingBoneName)(x)).DisplayName(), ((CEditorHangingBoneName)(x)).HangingName);
			}
		}

		private readonly Dictionary<string, CEditorHangingBoneName> _dataMap;

		private readonly List<CEditorHangingBoneName> _dataList;

		public override string NameSpace => "story";

		public Dictionary<string, CEditorHangingBoneName> DataMap => _dataMap;

		public List<CEditorHangingBoneName> DataList => _dataList;

		public CEditorHangingBoneName this[string key] => _dataMap[key];

		public TbCEditorHangingBoneName(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					CEditorHangingBoneName cEditorHangingBoneName = CEditorHangingBoneName.DeserializeCEditorHangingBoneName((ByteBuf)(_buf));
					_dataList.Add(cEditorHangingBoneName);
					_dataMap.Add(((CEditorHangingBoneName)(cEditorHangingBoneName)).HangingName, cEditorHangingBoneName);
					num2 = ExprUtility.Subtract((num2), (1));
					break;
				}
				default:
					base..ctor();
					_dataMap = new Dictionary<string, CEditorHangingBoneName>();
					_dataList = new List<CEditorHangingBoneName>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 1:
					if (num2 > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 2;
						continue;
					}
					return;
				}
				num = 1;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
			CEditorHangingBoneName cEditorHangingBoneName = default;
						goto __obf_state_1794_default;
			__obf_state_1794_default:
				num3 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0022;
			__obf_state_1794_4:
				num3 -= ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_0022;
			__obf_state_1794_3:
				((ByteBuf)(_buf)).ReaderIndex = (num2);
				((CEditorHangingBoneName)(_dataMap[((CEditorHangingBoneName)(cEditorHangingBoneName)).HangingName])).ReDeserialize((ByteBuf)(_buf));
				goto IL_0088;
			__obf_state_1794_1:
				if (num3 > 0)
				{
					goto __obf_state_1794_0;
				}
				return;
			__obf_state_1794_0:
				{
					num2 = ((ByteBuf)(_buf)).ReaderIndex;
					cEditorHangingBoneName = CEditorHangingBoneName.DeserializeCEditorHangingBoneName((ByteBuf)(_buf));
					if (!((TableBase<CEditorHangingBoneName>)(this)).AddItem((CEditorHangingBoneName)(cEditorHangingBoneName)))
					{
						goto __obf_state_1794_3;
					}
					goto IL_0088;
				}
			IL_0022:
				goto __obf_state_1794_1;
			IL_0088:
				goto __obf_state_1794_4;


		}

		public override bool AddItem(CEditorHangingBoneName item)
		{
			int num = ((item == null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((!_dataMap.TryAdd(((CEditorHangingBoneName)(item)).HangingName, item)) ? 1 : 2);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CEditorHangingBoneName item)
		{
			int num = ((item != null) ? 3 : 2);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 0:
					_dataMap.Remove(((CEditorHangingBoneName)(item)).HangingName);
					return (byte)(1) != 0;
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
			Func<CEditorHangingBoneName, ValueDropdownItem> func = default;
			List<CEditorHangingBoneName> list = default;
			while (true)
			{
				List<CEditorHangingBoneName> list2;
				Func<CEditorHangingBoneName, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CEditorHangingBoneName x) => new ValueDropdownItem(((CEditorHangingBoneName)(x)).HangingName + " " + ((CEditorHangingBoneName)(x)).DisplayName(), ((CEditorHangingBoneName)(x)).HangingName));
					goto IL_0057;
				case 2:
					{
						return ((IEnumerable<CEditorHangingBoneName>)(list)).Select((Func<CEditorHangingBoneName, ValueDropdownItem>)(func));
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

		public CEditorHangingBoneName GetOrDefault(string key)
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

		public CEditorHangingBoneName Get(string key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CEditorHangingBoneName>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CEditorHangingBoneName)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CEditorHangingBoneName>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CEditorHangingBoneName)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
