namespace cfg.music
{
	public class TbMusic : TableBase<CMusic>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CMusic, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CMusic x)
			{
				return new ValueDropdownItem(((CMusic)(x)).Id + " " + ((CMusic)(x)).DisplayName(), ((CMusic)(x)).Id);
			}
		}

		private readonly Dictionary<int, CMusic> _dataMap;

		private readonly List<CMusic> _dataList;

		public override string NameSpace => "music";

		public Dictionary<int, CMusic> DataMap => _dataMap;

		public List<CMusic> DataList => _dataList;

		public CMusic this[int key] => _dataMap[key];

		public TbMusic(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (num2 <= 0)
					{
						return;
					}
					num = 2;
					continue;
				default:
					base..ctor();
					_dataMap = new Dictionary<int, CMusic>();
					_dataList = new List<CMusic>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 2:
				{
					CMusic cMusic = CMusic.DeserializeCMusic((ByteBuf)(_buf));
					_dataList.Add(cMusic);
					_dataMap.Add(((CMusic)(cMusic)).Id, cMusic);
					num2 = ExprUtility.Subtract((num2), (1));
					break;
				}
				}
				num = 1;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			CMusic cMusic = default;
			int num2 = default;
						goto __obf_state_1613_default;
			__obf_state_1613_3:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((CMusic)(_dataMap[((CMusic)(cMusic)).Id])).ReDeserialize((ByteBuf)(_buf));
				goto IL_0064;
			__obf_state_1613_1:
				if (num2 <= 0)
				{
					return;
				}
				goto __obf_state_1613_2;
			__obf_state_1613_0:
				num2 -= 1;
				goto IL_007c;
			__obf_state_1613_2:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				cMusic = CMusic.DeserializeCMusic((ByteBuf)(_buf));
				if (!((TableBase<CMusic>)(this)).AddItem((CMusic)(cMusic)))
				{
					goto __obf_state_1613_3;
				}
				goto IL_0064;
			__obf_state_1613_default:
				{
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_007c;
				}
			IL_007c:
				goto __obf_state_1613_1;
			IL_0064:
				goto __obf_state_1613_0;


		}

		public override bool AddItem(CMusic item)
		{
			int num = ((item == null) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				case 1:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 2:
					num = ((!_dataMap.TryAdd(((CMusic)(item)).Id, item)) ? 3 : 1);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CMusic item)
		{
			int num = ((item != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 1:
					_dataMap.Remove(((CMusic)(item)).Id);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					num = (_dataList.Remove(item) ? 1 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			Func<CMusic, ValueDropdownItem> func = default;
			List<CMusic> list = default;
			while (true)
			{
				List<CMusic> list2;
				Func<CMusic, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CMusic x) => new ValueDropdownItem(((CMusic)(x)).Id + " " + ((CMusic)(x)).DisplayName(), ((CMusic)(x)).Id));
					goto IL_0057;
				case 1:
					{
						return ((IEnumerable<CMusic>)(list)).Select((Func<CMusic, ValueDropdownItem>)(func));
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

		public CMusic GetOrDefault(int key)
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

		public CMusic Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CMusic>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CMusic)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CMusic>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CMusic)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
