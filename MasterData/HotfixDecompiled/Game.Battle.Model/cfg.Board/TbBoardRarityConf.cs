namespace cfg.Board
{
	public class TbBoardRarityConf : TableBase<CBoardRarityConf>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CBoardRarityConf, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CBoardRarityConf x)
			{
				return new ValueDropdownItem(((CBoardRarityConf)(x)).Rarity.ToString() + " " + ((CBoardRarityConf)(x)).DisplayName(), ((CBoardRarityConf)(x)).Rarity);
			}
		}

		private readonly Dictionary<EBoardRarityType, CBoardRarityConf> _dataMap;

		private readonly List<CBoardRarityConf> _dataList;

		public override string NameSpace => "Board";

		public Dictionary<EBoardRarityType, CBoardRarityConf> DataMap => _dataMap;

		public List<CBoardRarityConf> DataList => _dataList;

		public CBoardRarityConf this[EBoardRarityType key] => _dataMap[key];

		public TbBoardRarityConf(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1955_default;
			__obf_state_1955_default:
				base..ctor();
				_dataMap = new Dictionary<EBoardRarityType, CBoardRarityConf>();
				_dataList = new List<CBoardRarityConf>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0054;
			__obf_state_1955_1:
				if (num2 > 0)
				{
					goto __obf_state_1955_0;
				}
				return;
			__obf_state_1955_0:
				{
					CBoardRarityConf cBoardRarityConf = CBoardRarityConf.DeserializeCBoardRarityConf((ByteBuf)(_buf));
					_dataList.Add(cBoardRarityConf);
					_dataMap.Add(((CBoardRarityConf)(cBoardRarityConf)).Rarity, cBoardRarityConf);
					num2 -= 1;
					goto IL_0054;
				}
			IL_0054:
				goto __obf_state_1955_1;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
			CBoardRarityConf cBoardRarityConf = default;
						goto __obf_state_1956_default;
			__obf_state_1956_default:
				num3 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_00d7;
			__obf_state_1956_1:
				if (num3 <= 0)
				{
					return;
				}
				goto __obf_state_1956_4;
			__obf_state_1956_4:
				num2 = ((ByteBuf)(_buf)).ReaderIndex;
				cBoardRarityConf = CBoardRarityConf.DeserializeCBoardRarityConf((ByteBuf)(_buf));
				if (!((TableBase<CBoardRarityConf>)(this)).AddItem((CBoardRarityConf)(cBoardRarityConf)))
				{
					goto __obf_state_1956_2;
				}
				goto IL_00cc;
			__obf_state_1956_3:
				num3 = ExprUtility.Subtract((num3), (1));
				goto IL_00d7;
			__obf_state_1956_2:
				{
					((ByteBuf)(_buf)).ReaderIndex = (num2);
					((CBoardRarityConf)(_dataMap[((CBoardRarityConf)(cBoardRarityConf)).Rarity])).ReDeserialize((ByteBuf)(_buf));
					goto IL_00cc;
				}
			IL_00cc:
				goto __obf_state_1956_3;
			IL_00d7:
				goto __obf_state_1956_1;


		}

		public override bool AddItem(CBoardRarityConf item)
		{
			int num = ((item != null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 1:
					num = ((!_dataMap.TryAdd(((CBoardRarityConf)(item)).Rarity, item)) ? 3 : 0);
					break;
				case 0:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CBoardRarityConf item)
		{
			int num = ((item != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((!_dataList.Remove(item)) ? 2 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					_dataMap.Remove(((CBoardRarityConf)(item)).Rarity);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			Func<CBoardRarityConf, ValueDropdownItem> func = default;
			List<CBoardRarityConf> list = default;
			while (true)
			{
				List<CBoardRarityConf> list2;
				Func<CBoardRarityConf, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CBoardRarityConf x) => new ValueDropdownItem(((CBoardRarityConf)(x)).Rarity.ToString() + " " + ((CBoardRarityConf)(x)).DisplayName(), ((CBoardRarityConf)(x)).Rarity));
					goto IL_0057;
				case 1:
					{
						return ((IEnumerable<CBoardRarityConf>)(list)).Select((Func<CBoardRarityConf, ValueDropdownItem>)(func));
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

		public CBoardRarityConf GetOrDefault(EBoardRarityType key)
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

		public CBoardRarityConf Get(EBoardRarityType key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CBoardRarityConf>.Enumerator enumerator = _dataList.GetEnumerator();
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
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 0;
								continue;
							}
							break;
						}
						((CBoardRarityConf)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CBoardRarityConf>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CBoardRarityConf)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
