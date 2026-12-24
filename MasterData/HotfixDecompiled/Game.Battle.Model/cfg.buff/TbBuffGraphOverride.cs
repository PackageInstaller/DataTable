namespace cfg.buff
{
	public class TbBuffGraphOverride : TableBase<CBuffGraphOverride>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CBuffGraphOverride, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CBuffGraphOverride x)
			{
				return new ValueDropdownItem(((CBuffGraphOverride)(x)).CharacterId + " " + ((CBuffGraphOverride)(x)).DisplayName(), ((CBuffGraphOverride)(x)).CharacterId);
			}
		}

		private readonly Dictionary<int, CBuffGraphOverride> _dataMap;

		private readonly List<CBuffGraphOverride> _dataList;

		public override string NameSpace => "buff";

		public Dictionary<int, CBuffGraphOverride> DataMap => _dataMap;

		public List<CBuffGraphOverride> DataList => _dataList;

		public CBuffGraphOverride this[int key] => _dataMap[key];

		public TbBuffGraphOverride(ByteBuf _buf)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					CBuffGraphOverride cBuffGraphOverride = CBuffGraphOverride.DeserializeCBuffGraphOverride((ByteBuf)(_buf));
					_dataList.Add(cBuffGraphOverride);
					_dataMap.Add(((CBuffGraphOverride)(cBuffGraphOverride)).CharacterId, cBuffGraphOverride);
					num2 = ExprUtility.Subtract((num2), (1));
					break;
				}
				case 0:
					if (num2 <= 0)
					{
						return;
					}
					num = 1;
					continue;
				default:
					base..ctor();
					_dataMap = new Dictionary<int, CBuffGraphOverride>();
					_dataList = new List<CBuffGraphOverride>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				}
				num = 0;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
			CBuffGraphOverride cBuffGraphOverride = default;
						goto __obf_state_1701_default;
			__obf_state_1701_2:
				if (num2 <= 0)
				{
					return;
				}
				goto __obf_state_1701_0;
			__obf_state_1701_0:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				cBuffGraphOverride = CBuffGraphOverride.DeserializeCBuffGraphOverride((ByteBuf)(_buf));
				if (!((TableBase<CBuffGraphOverride>)(this)).AddItem((CBuffGraphOverride)(cBuffGraphOverride)))
				{
					goto __obf_state_1701_3;
				}
				goto IL_002d;
			__obf_state_1701_4:
				num2 -= 1;
				goto IL_0048;
			__obf_state_1701_3:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((CBuffGraphOverride)(_dataMap[((CBuffGraphOverride)(cBuffGraphOverride)).CharacterId])).ReDeserialize((ByteBuf)(_buf));
				goto IL_002d;
			__obf_state_1701_default:
				{
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0048;
				}
			IL_0048:
				goto __obf_state_1701_2;
			IL_002d:
				goto __obf_state_1701_4;


		}

		public override bool AddItem(CBuffGraphOverride item)
		{
			int num = ((item == null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 2:
					num = (_dataMap.TryAdd(((CBuffGraphOverride)(item)).CharacterId, item) ? 3 : 0);
					break;
				case 3:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(CBuffGraphOverride item)
		{
			int num = ((item != null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				case 0:
					_dataMap.Remove(((CBuffGraphOverride)(item)).CharacterId);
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
			List<CBuffGraphOverride> list = default;
			Func<CBuffGraphOverride, ValueDropdownItem> func = default;
			while (true)
			{
				List<CBuffGraphOverride> list2;
				Func<CBuffGraphOverride, ValueDropdownItem> func2;
				switch (num)
				{
				case 0:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CBuffGraphOverride x) => new ValueDropdownItem(((CBuffGraphOverride)(x)).CharacterId + " " + ((CBuffGraphOverride)(x)).DisplayName(), ((CBuffGraphOverride)(x)).CharacterId));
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
						return ((IEnumerable<CBuffGraphOverride>)(list)).Select((Func<CBuffGraphOverride, ValueDropdownItem>)(func));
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

		public CBuffGraphOverride GetOrDefault(int key)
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

		public CBuffGraphOverride Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CBuffGraphOverride>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CBuffGraphOverride)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CBuffGraphOverride>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CBuffGraphOverride)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
