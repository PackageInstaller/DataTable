namespace cfg.DirUrl
{
	public class TbDirUrlInfo : TableBase<CDirUrlInfo>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CDirUrlInfo, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CDirUrlInfo x)
			{
				return new ValueDropdownItem(((CDirUrlInfo)(x)).ID + " " + ((CDirUrlInfo)(x)).DisplayName(), ((CDirUrlInfo)(x)).ID);
			}
		}

		private readonly Dictionary<int, CDirUrlInfo> _dataMap;

		private readonly List<CDirUrlInfo> _dataList;

		public override string NameSpace => "DirUrl";

		public Dictionary<int, CDirUrlInfo> DataMap => _dataMap;

		public List<CDirUrlInfo> DataList => _dataList;

		public CDirUrlInfo this[int key] => _dataMap[key];

		public TbDirUrlInfo(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1643_default;
			__obf_state_1643_2:
				{
					CDirUrlInfo cDirUrlInfo = CDirUrlInfo.DeserializeCDirUrlInfo((ByteBuf)(_buf));
					_dataList.Add(cDirUrlInfo);
					_dataMap.Add(((CDirUrlInfo)(cDirUrlInfo)).ID, cDirUrlInfo);
					num2 -= 1;
					goto IL_009b;
				}
			__obf_state_1643_default:
				base..ctor();
				_dataMap = new Dictionary<int, CDirUrlInfo>();
				_dataList = new List<CDirUrlInfo>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_009b;
			__obf_state_1643_1:
				{
					if (num2 <= 0)
					{
						return;
					}
					goto __obf_state_1643_2;
				}
			IL_009b:
				goto __obf_state_1643_1;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			CDirUrlInfo cDirUrlInfo = default;
			int num2 = default;
						goto __obf_state_1644_default;
			__obf_state_1644_2:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				cDirUrlInfo = CDirUrlInfo.DeserializeCDirUrlInfo((ByteBuf)(_buf));
				if (!((TableBase<CDirUrlInfo>)(this)).AddItem((CDirUrlInfo)(cDirUrlInfo)))
				{
					goto __obf_state_1644_0;
				}
				goto IL_0060;
			__obf_state_1644_default:
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0058;
			__obf_state_1644_1:
				if (num2 > 0)
				{
					goto __obf_state_1644_2;
				}
				return;
			__obf_state_1644_0:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((CDirUrlInfo)(_dataMap[((CDirUrlInfo)(cDirUrlInfo)).ID])).ReDeserialize((ByteBuf)(_buf));
				goto IL_0060;
			__obf_state_1644_4:
				{
					num2 = ExprUtility.Subtract((num2), (1));
					goto IL_0058;
				}
			IL_0060:
				goto __obf_state_1644_4;
			IL_0058:
				goto __obf_state_1644_1;


		}

		public override bool AddItem(CDirUrlInfo item)
		{
			int num = ((item == null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((!_dataMap.TryAdd(((CDirUrlInfo)(item)).ID, item)) ? 1 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CDirUrlInfo item)
		{
			int num = ((item != null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = (_dataList.Remove(item) ? 2 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
					_dataMap.Remove(((CDirUrlInfo)(item)).ID);
					return (byte)(1) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			Func<CDirUrlInfo, ValueDropdownItem> func = default;
			List<CDirUrlInfo> list = default;
			while (true)
			{
				List<CDirUrlInfo> list2;
				Func<CDirUrlInfo, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CDirUrlInfo x) => new ValueDropdownItem(((CDirUrlInfo)(x)).ID + " " + ((CDirUrlInfo)(x)).DisplayName(), ((CDirUrlInfo)(x)).ID));
					goto IL_0057;
				case 0:
					{
						return ((IEnumerable<CDirUrlInfo>)(list)).Select((Func<CDirUrlInfo, ValueDropdownItem>)(func));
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

		public CDirUrlInfo GetOrDefault(int key)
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

		public CDirUrlInfo Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CDirUrlInfo>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CDirUrlInfo)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CDirUrlInfo>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CDirUrlInfo)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
