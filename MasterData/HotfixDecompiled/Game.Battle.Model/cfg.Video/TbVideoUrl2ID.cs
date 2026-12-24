namespace cfg.Video
{
	public class TbVideoUrl2ID : TableBase<CVideoIDInfo>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CVideoIDInfo, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CVideoIDInfo x)
			{
				return new ValueDropdownItem(((CVideoIDInfo)(x)).Url + " " + ((CVideoIDInfo)(x)).DisplayName(), ((CVideoIDInfo)(x)).Url);
			}
		}

		private readonly Dictionary<string, CVideoIDInfo> _dataMap;

		private readonly List<CVideoIDInfo> _dataList;

		public override string NameSpace => "Video";

		public Dictionary<string, CVideoIDInfo> DataMap => _dataMap;

		public List<CVideoIDInfo> DataList => _dataList;

		public CVideoIDInfo this[string key] => _dataMap[key];

		public TbVideoUrl2ID(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1503_default;
			__obf_state_1503_default:
				base..ctor();
				_dataMap = new Dictionary<string, CVideoIDInfo>();
				_dataList = new List<CVideoIDInfo>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_001a;
			__obf_state_1503_1:
				{
					CVideoIDInfo cVideoIDInfo = CVideoIDInfo.DeserializeCVideoIDInfo((ByteBuf)(_buf));
					_dataList.Add(cVideoIDInfo);
					_dataMap.Add(((CVideoIDInfo)(cVideoIDInfo)).Url, cVideoIDInfo);
					num2 -= 1;
					goto IL_001a;
				}
			__obf_state_1503_0:
				{
					if (num2 <= 0)
					{
						return;
					}
					goto __obf_state_1503_1;
				}
			IL_001a:
				goto __obf_state_1503_0;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num2 = default;
			CVideoIDInfo cVideoIDInfo = default;
			int num3 = default;
						goto __obf_state_1504_default;
			__obf_state_1504_3:
				((ByteBuf)(_buf)).ReaderIndex = (num2);
				((CVideoIDInfo)(_dataMap[((CVideoIDInfo)(cVideoIDInfo)).Url])).ReDeserialize((ByteBuf)(_buf));
				goto IL_0077;
			__obf_state_1504_default:
				num3 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_007f;
			__obf_state_1504_2:
				if (num3 <= 0)
				{
					return;
				}
				goto __obf_state_1504_4;
			__obf_state_1504_0:
				num3 -= 1;
				goto IL_007f;
			__obf_state_1504_4:
				{
					num2 = ((ByteBuf)(_buf)).ReaderIndex;
					cVideoIDInfo = CVideoIDInfo.DeserializeCVideoIDInfo((ByteBuf)(_buf));
					if (!((TableBase<CVideoIDInfo>)(this)).AddItem((CVideoIDInfo)(cVideoIDInfo)))
					{
						goto __obf_state_1504_3;
					}
					goto IL_0077;
				}
			IL_0077:
				goto __obf_state_1504_0;
			IL_007f:
				goto __obf_state_1504_2;


		}

		public override bool AddItem(CVideoIDInfo item)
		{
			int num = ((item == null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 0:
					num = (_dataMap.TryAdd(((CVideoIDInfo)(item)).Url, item) ? 3 : 2);
					break;
				case 3:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(CVideoIDInfo item)
		{
			int num = ((item != null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 2:
					num = (_dataList.Remove(item) ? 1 : 3);
					break;
				case 1:
					_dataMap.Remove(((CVideoIDInfo)(item)).Url);
					return (byte)(1) != 0;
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
					func2 = (<>c.<>9__8_0 = (CVideoIDInfo x) => new ValueDropdownItem(((CVideoIDInfo)(x)).Url + " " + ((CVideoIDInfo)(x)).DisplayName(), ((CVideoIDInfo)(x)).Url));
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

		public CVideoIDInfo GetOrDefault(string key)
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

		public CVideoIDInfo Get(string key)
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
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 1;
								continue;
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
