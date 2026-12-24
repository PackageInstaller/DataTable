namespace cfg.audio
{
	public class TbVideoSignalTrigger : TableBase<CVideoSignalTrigger>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CVideoSignalTrigger, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CVideoSignalTrigger x)
			{
				return new ValueDropdownItem(((CVideoSignalTrigger)(x)).VideoURL + " " + ((CVideoSignalTrigger)(x)).DisplayName(), ((CVideoSignalTrigger)(x)).VideoURL);
			}
		}

		private readonly Dictionary<string, CVideoSignalTrigger> _dataMap;

		private readonly List<CVideoSignalTrigger> _dataList;

		public override string NameSpace => "audio";

		public Dictionary<string, CVideoSignalTrigger> DataMap => _dataMap;

		public List<CVideoSignalTrigger> DataList => _dataList;

		public CVideoSignalTrigger this[string key] => _dataMap[key];

		public TbVideoSignalTrigger(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1733_default;
			__obf_state_1733_0:
				{
					CVideoSignalTrigger cVideoSignalTrigger = CVideoSignalTrigger.DeserializeCVideoSignalTrigger((ByteBuf)(_buf));
					_dataList.Add(cVideoSignalTrigger);
					_dataMap.Add(((CVideoSignalTrigger)(cVideoSignalTrigger)).VideoURL, cVideoSignalTrigger);
					num2 -= 1;
					goto IL_0093;
				}
			__obf_state_1733_default:
				base..ctor();
				_dataMap = new Dictionary<string, CVideoSignalTrigger>();
				_dataList = new List<CVideoSignalTrigger>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0093;
			__obf_state_1733_2:
				{
					if (num2 > 0)
					{
						goto __obf_state_1733_0;
					}
					return;
				}
			IL_0093:
				goto __obf_state_1733_2;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			CVideoSignalTrigger cVideoSignalTrigger = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 = ((ByteBuf)(_buf)).ReaderIndex;
					cVideoSignalTrigger = CVideoSignalTrigger.DeserializeCVideoSignalTrigger((ByteBuf)(_buf));
					if (!((TableBase<CVideoSignalTrigger>)(this)).AddItem((CVideoSignalTrigger)(cVideoSignalTrigger)))
					{
						num = 1;
						continue;
					}
					break;
				case 4:
					if (num3 <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 3;
					continue;
				case 2:
					num3 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0071;
				default:
					num3 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0071;
				case 1:
					{
						((ByteBuf)(_buf)).ReaderIndex = (num2);
						((CVideoSignalTrigger)(_dataMap[((CVideoSignalTrigger)(cVideoSignalTrigger)).VideoURL])).ReDeserialize((ByteBuf)(_buf));
						break;
					}
					IL_0071:
					num = 4;
					continue;
				}
				num = 2;
			}
		}

		public override bool AddItem(CVideoSignalTrigger item)
		{
			int num = ((item != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = (_dataMap.TryAdd(((CVideoSignalTrigger)(item)).VideoURL, item) ? 2 : 1);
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

		public override bool RemoveItem(CVideoSignalTrigger item)
		{
			int num = ((item == null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					_dataMap.Remove(((CVideoSignalTrigger)(item)).VideoURL);
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					num = (_dataList.Remove(item) ? 0 : 1);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			List<CVideoSignalTrigger> list = default;
			Func<CVideoSignalTrigger, ValueDropdownItem> func = default;
			while (true)
			{
				List<CVideoSignalTrigger> list2;
				Func<CVideoSignalTrigger, ValueDropdownItem> func2;
				switch (num)
				{
				case 1:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CVideoSignalTrigger x) => new ValueDropdownItem(((CVideoSignalTrigger)(x)).VideoURL + " " + ((CVideoSignalTrigger)(x)).DisplayName(), ((CVideoSignalTrigger)(x)).VideoURL));
					goto IL_0057;
				default:
					list2 = _dataList;
					func2 = <>c.<>9__8_0;
					if (func2 == null)
					{
						func = func2;
						list = list2;
						num = 1;
						break;
					}
					goto IL_0057;
				case 2:
					{
						return ((IEnumerable<CVideoSignalTrigger>)(list)).Select((Func<CVideoSignalTrigger, ValueDropdownItem>)(func));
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

		public CVideoSignalTrigger GetOrDefault(string key)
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

		public CVideoSignalTrigger Get(string key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CVideoSignalTrigger>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CVideoSignalTrigger)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CVideoSignalTrigger>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CVideoSignalTrigger)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
