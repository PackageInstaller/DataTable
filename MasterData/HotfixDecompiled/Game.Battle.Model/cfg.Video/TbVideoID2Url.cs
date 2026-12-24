namespace cfg.Video
{
	public class TbVideoID2Url : TableBase<CVideoIDInfo>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CVideoIDInfo, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CVideoIDInfo x)
			{
				return new ValueDropdownItem(((CVideoIDInfo)(x)).ID + " " + ((CVideoIDInfo)(x)).DisplayName(), ((CVideoIDInfo)(x)).ID);
			}
		}

		private readonly Dictionary<int, CVideoIDInfo> _dataMap;

		private readonly List<CVideoIDInfo> _dataList;

		public override string NameSpace => "Video";

		public Dictionary<int, CVideoIDInfo> DataMap => _dataMap;

		public List<CVideoIDInfo> DataList => _dataList;

		public CVideoIDInfo this[int key] => _dataMap[key];

		public TbVideoID2Url(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1501_default;
			__obf_state_1501_1:
				{
					CVideoIDInfo cVideoIDInfo = CVideoIDInfo.DeserializeCVideoIDInfo((ByteBuf)(_buf));
					_dataList.Add(cVideoIDInfo);
					_dataMap.Add(((CVideoIDInfo)(cVideoIDInfo)).ID, cVideoIDInfo);
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0072;
				}
			__obf_state_1501_0:
				if (num2 <= 0)
				{
					return;
				}
				goto __obf_state_1501_1;
			__obf_state_1501_default:
				{
					base..ctor();
					_dataMap = new Dictionary<int, CVideoIDInfo>();
					_dataList = new List<CVideoIDInfo>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0072;
				}
			IL_0072:
				goto __obf_state_1501_0;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
			CVideoIDInfo cVideoIDInfo = default;
						goto __obf_state_1502_default;
			__obf_state_1502_0:
				num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_003e;
			__obf_state_1502_3:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((CVideoIDInfo)(_dataMap[((CVideoIDInfo)(cVideoIDInfo)).ID])).ReDeserialize((ByteBuf)(_buf));
				goto IL_004e;
			__obf_state_1502_2:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				cVideoIDInfo = CVideoIDInfo.DeserializeCVideoIDInfo((ByteBuf)(_buf));
				if (!((TableBase<CVideoIDInfo>)(this)).AddItem((CVideoIDInfo)(cVideoIDInfo)))
				{
					goto __obf_state_1502_3;
				}
				goto IL_004e;
			__obf_state_1502_default:
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_003e;
			__obf_state_1502_1:
				{
					if (num2 > 0)
					{
						goto __obf_state_1502_2;
					}
					return;
				}
			IL_003e:
				goto __obf_state_1502_1;
			IL_004e:
				goto __obf_state_1502_0;


		}

		public override bool AddItem(CVideoIDInfo item)
		{
			int num = ((item != null) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = (_dataMap.TryAdd(((CVideoIDInfo)(item)).ID, item) ? 3 : 1);
					break;
				case 3:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(CVideoIDInfo item)
		{
			int num = ((item != null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				case 0:
					_dataMap.Remove(((CVideoIDInfo)(item)).ID);
					return (byte)(1) != 0;
				case 1:
					num = ((!_dataList.Remove(item)) ? 3 : 0);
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
			List<CVideoIDInfo> list = default;
			Func<CVideoIDInfo, ValueDropdownItem> func = default;
			while (true)
			{
				List<CVideoIDInfo> list2;
				Func<CVideoIDInfo, ValueDropdownItem> func2;
				switch (num)
				{
				case 0:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CVideoIDInfo x) => new ValueDropdownItem(((CVideoIDInfo)(x)).ID + " " + ((CVideoIDInfo)(x)).DisplayName(), ((CVideoIDInfo)(x)).ID));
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
						return ((IEnumerable<CVideoIDInfo>)(list)).Select((Func<CVideoIDInfo, ValueDropdownItem>)(func));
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

		public CVideoIDInfo GetOrDefault(int key)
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

		public CVideoIDInfo Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CVideoIDInfo>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CVideoIDInfo)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CVideoIDInfo>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CVideoIDInfo)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
