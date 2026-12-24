namespace cfg.ip_character
{
	public class TbCharacterDetail : TableBase<CCharacterDetail>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CCharacterDetail, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CCharacterDetail x)
			{
				return new ValueDropdownItem(((cfg.ip_character.CCharacterDetail)(x)).ID.ToString() + " " + ((cfg.ip_character.CCharacterDetail)(x)).DisplayName(), ((cfg.ip_character.CCharacterDetail)(x)).ID);
			}
		}

		private readonly Dictionary<IPCharacterEnum, CCharacterDetail> _dataMap;

		private readonly List<CCharacterDetail> _dataList;

		public override string NameSpace => "ip_character";

		public Dictionary<IPCharacterEnum, CCharacterDetail> DataMap => _dataMap;

		public List<CCharacterDetail> DataList => _dataList;

		public CCharacterDetail this[IPCharacterEnum key] => _dataMap[key];

		public TbCharacterDetail(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1762_default;
			__obf_state_1762_2:
				{
					CCharacterDetail cCharacterDetail = cfg.ip_character.CCharacterDetail.DeserializeCCharacterDetail((ByteBuf)(_buf));
					_dataList.Add(cCharacterDetail);
					_dataMap.Add(((cfg.ip_character.CCharacterDetail)(cCharacterDetail)).ID, cCharacterDetail);
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0022;
				}
			__obf_state_1762_default:
				base..ctor();
				_dataMap = new Dictionary<IPCharacterEnum, CCharacterDetail>();
				_dataList = new List<CCharacterDetail>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0022;
			__obf_state_1762_0:
				{
					if (num2 > 0)
					{
						goto __obf_state_1762_2;
					}
					return;
				}
			IL_0022:
				goto __obf_state_1762_0;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			CCharacterDetail cCharacterDetail = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 = ((ByteBuf)(_buf)).ReaderIndex;
					cCharacterDetail = cfg.ip_character.CCharacterDetail.DeserializeCCharacterDetail((ByteBuf)(_buf));
					if (!((TableBase<cfg.ip_character.CCharacterDetail>)(this)).AddItem((cfg.ip_character.CCharacterDetail)(cCharacterDetail)))
					{
						num = 4;
						continue;
					}
					goto IL_00a6;
				case 2:
					num3 = ExprUtility.Subtract((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
					break;
				default:
					num3 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 1:
					if (num3 > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 3;
						continue;
					}
					return;
				case 4:
					{
						((ByteBuf)(_buf)).ReaderIndex = (num2);
						((cfg.ip_character.CCharacterDetail)(_dataMap[((cfg.ip_character.CCharacterDetail)(cCharacterDetail)).ID])).ReDeserialize((ByteBuf)(_buf));
						goto IL_00a6;
					}
					IL_00a6:
					num = 2;
					continue;
				}
				num = 1;
			}
		}

		public override bool AddItem(CCharacterDetail item)
		{
			int num = ((item == null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = (_dataMap.TryAdd(((cfg.ip_character.CCharacterDetail)(item)).ID, item) ? 3 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CCharacterDetail item)
		{
			int num = ((item != null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 1:
					_dataMap.Remove(((cfg.ip_character.CCharacterDetail)(item)).ID);
					return (byte)(1) != 0;
				case 2:
					num = (_dataList.Remove(item) ? 1 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			Func<CCharacterDetail, ValueDropdownItem> func = default;
			List<CCharacterDetail> list = default;
			while (true)
			{
				List<CCharacterDetail> list2;
				Func<CCharacterDetail, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CCharacterDetail x) => new ValueDropdownItem(((cfg.ip_character.CCharacterDetail)(x)).ID.ToString() + " " + ((cfg.ip_character.CCharacterDetail)(x)).DisplayName(), ((cfg.ip_character.CCharacterDetail)(x)).ID));
					goto IL_0057;
				case 1:
					{
						return ((IEnumerable<cfg.ip_character.CCharacterDetail>)(list)).Select((Func<cfg.ip_character.CCharacterDetail, ValueDropdownItem>)(func));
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

		public CCharacterDetail GetOrDefault(IPCharacterEnum key)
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

		public CCharacterDetail Get(IPCharacterEnum key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CCharacterDetail>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.ip_character.CCharacterDetail)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CCharacterDetail>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.ip_character.CCharacterDetail)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
