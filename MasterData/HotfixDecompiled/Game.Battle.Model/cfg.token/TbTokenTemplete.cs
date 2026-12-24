namespace cfg.token
{
	public class TbTokenTemplete : TableBase<CTokenTemplete>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CTokenTemplete, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CTokenTemplete x)
			{
				return new ValueDropdownItem(((cfg.token.CTokenTemplete)(x)).Id + " " + ((cfg.token.CTokenTemplete)(x)).DisplayName(), ((cfg.token.CTokenTemplete)(x)).Id);
			}
		}

		private readonly Dictionary<int, CTokenTemplete> _dataMap;

		private readonly List<CTokenTemplete> _dataList;

		public override string NameSpace => "token";

		public Dictionary<int, CTokenTemplete> DataMap => _dataMap;

		public List<CTokenTemplete> DataList => _dataList;

		public CTokenTemplete this[int key] => _dataMap[key];

		public TbTokenTemplete(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1756_default;
			__obf_state_1756_default:
				base..ctor();
				_dataMap = new Dictionary<int, CTokenTemplete>();
				_dataList = new List<CTokenTemplete>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0094;
			__obf_state_1756_1:
				{
					CTokenTemplete cTokenTemplete = cfg.token.CTokenTemplete.DeserializeCTokenTemplete((ByteBuf)(_buf));
					_dataList.Add(cTokenTemplete);
					_dataMap.Add(((cfg.token.CTokenTemplete)(cTokenTemplete)).Id, cTokenTemplete);
					num2 = ExprUtility.Subtract((num2), (1));
					goto IL_0094;
				}
			__obf_state_1756_0:
				{
					if (num2 > ExprUtility.Multiply((-1691519837), (0)))
					{
						goto __obf_state_1756_1;
					}
					return;
				}
			IL_0094:
				goto __obf_state_1756_0;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 1;
			int num2 = default;
			int num3 = default;
			CTokenTemplete cTokenTemplete = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 -= 1;
					break;
				case 4:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((cfg.token.CTokenTemplete)(_dataMap[((cfg.token.CTokenTemplete)(cTokenTemplete)).Id])).ReDeserialize((ByteBuf)(_buf));
					goto IL_006c;
				case 3:
					if (num2 <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 0;
					continue;
				case 0:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cTokenTemplete = cfg.token.CTokenTemplete.DeserializeCTokenTemplete((ByteBuf)(_buf));
					if (!((TableBase<cfg.token.CTokenTemplete>)(this)).AddItem((cfg.token.CTokenTemplete)(cTokenTemplete)))
					{
						num = 4;
						continue;
					}
					goto IL_006c;
				default:
					{
						num2 = ((ByteBuf)(_buf)).ReadSize();
						break;
					}
					IL_006c:
					num = 2;
					continue;
				}
				num = 3;
			}
		}

		public override bool AddItem(CTokenTemplete item)
		{
			int num = ((item != null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((!_dataMap.TryAdd(((cfg.token.CTokenTemplete)(item)).Id, item)) ? 3 : 0);
					break;
				case 0:
					_dataList.Add(item);
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CTokenTemplete item)
		{
			int num = ((item != null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					_dataMap.Remove(((cfg.token.CTokenTemplete)(item)).Id);
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 2:
					num = (_dataList.Remove(item) ? 0 : 1);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			List<CTokenTemplete> list = default;
			Func<CTokenTemplete, ValueDropdownItem> func = default;
			while (true)
			{
				List<CTokenTemplete> list2;
				Func<CTokenTemplete, ValueDropdownItem> func2;
				switch (num)
				{
				case 0:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CTokenTemplete x) => new ValueDropdownItem(((cfg.token.CTokenTemplete)(x)).Id + " " + ((cfg.token.CTokenTemplete)(x)).DisplayName(), ((cfg.token.CTokenTemplete)(x)).Id));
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
						return ((IEnumerable<cfg.token.CTokenTemplete>)(list)).Select((Func<cfg.token.CTokenTemplete, ValueDropdownItem>)(func));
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

		public CTokenTemplete GetOrDefault(int key)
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

		public CTokenTemplete Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CTokenTemplete>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.token.CTokenTemplete)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CTokenTemplete>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.token.CTokenTemplete)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
