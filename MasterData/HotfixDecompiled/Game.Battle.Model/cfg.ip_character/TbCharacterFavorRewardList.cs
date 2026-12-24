namespace cfg.ip_character
{
	public class TbCharacterFavorRewardList : TableBase<CFavorLevelReward>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CFavorLevelReward, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CFavorLevelReward x)
			{
				return new ValueDropdownItem(((cfg.ip_character.CFavorLevelReward)(x)).ID + " " + ((cfg.ip_character.CFavorLevelReward)(x)).DisplayName(), ((cfg.ip_character.CFavorLevelReward)(x)).ID);
			}
		}

		private readonly Dictionary<int, CFavorLevelReward> _dataMap;

		private readonly List<CFavorLevelReward> _dataList;

		public override string NameSpace => "ip_character";

		public Dictionary<int, CFavorLevelReward> DataMap => _dataMap;

		public List<CFavorLevelReward> DataList => _dataList;

		public CFavorLevelReward this[int key] => _dataMap[key];

		public TbCharacterFavorRewardList(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1764_default;
			__obf_state_1764_2:
				if (num2 > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_1764_0;
				}
				return;
			__obf_state_1764_0:
				{
					CFavorLevelReward cFavorLevelReward = cfg.ip_character.CFavorLevelReward.DeserializeCFavorLevelReward((ByteBuf)(_buf));
					_dataList.Add(cFavorLevelReward);
					_dataMap.Add(((cfg.ip_character.CFavorLevelReward)(cFavorLevelReward)).ID, cFavorLevelReward);
					num2 -= 1;
					goto IL_002a;
				}
			__obf_state_1764_default:
				{
					base..ctor();
					_dataMap = new Dictionary<int, CFavorLevelReward>();
					_dataList = new List<CFavorLevelReward>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_002a;
				}
			IL_002a:
				goto __obf_state_1764_2;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 4;
			int num3 = default;
			CFavorLevelReward cFavorLevelReward = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cFavorLevelReward = cfg.ip_character.CFavorLevelReward.DeserializeCFavorLevelReward((ByteBuf)(_buf));
					if (!((TableBase<cfg.ip_character.CFavorLevelReward>)(this)).AddItem((cfg.ip_character.CFavorLevelReward)(cFavorLevelReward)))
					{
						num = 2;
						continue;
					}
					goto IL_00da;
				case 2:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((cfg.ip_character.CFavorLevelReward)(_dataMap[((cfg.ip_character.CFavorLevelReward)(cFavorLevelReward)).ID])).ReDeserialize((ByteBuf)(_buf));
					goto IL_00da;
				case 1:
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				default:
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 0:
					{
						if (num2 > ExprUtility.Multiply((-1691519837), (0)))
						{
							num = 3;
							continue;
						}
						return;
					}
					IL_00da:
					num = 1;
					continue;
				}
				num = 0;
			}
		}

		public override bool AddItem(CFavorLevelReward item)
		{
			int num = ((item == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 1:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 3:
					num = ((!_dataMap.TryAdd(((cfg.ip_character.CFavorLevelReward)(item)).ID, item)) ? 2 : 1);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(CFavorLevelReward item)
		{
			int num = ((item == null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = (_dataList.Remove(item) ? 3 : 2);
					break;
				case 3:
					_dataMap.Remove(((cfg.ip_character.CFavorLevelReward)(item)).ID);
					return (byte)(1) != 0;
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
			List<CFavorLevelReward> list = default;
			Func<CFavorLevelReward, ValueDropdownItem> func = default;
			while (true)
			{
				List<CFavorLevelReward> list2;
				Func<CFavorLevelReward, ValueDropdownItem> func2;
				switch (num)
				{
				case 1:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CFavorLevelReward x) => new ValueDropdownItem(((cfg.ip_character.CFavorLevelReward)(x)).ID + " " + ((cfg.ip_character.CFavorLevelReward)(x)).DisplayName(), ((cfg.ip_character.CFavorLevelReward)(x)).ID));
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
				case 0:
					{
						return ((IEnumerable<cfg.ip_character.CFavorLevelReward>)(list)).Select((Func<cfg.ip_character.CFavorLevelReward, ValueDropdownItem>)(func));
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

		public CFavorLevelReward GetOrDefault(int key)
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

		public CFavorLevelReward Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CFavorLevelReward>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.ip_character.CFavorLevelReward)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CFavorLevelReward>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.ip_character.CFavorLevelReward)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
