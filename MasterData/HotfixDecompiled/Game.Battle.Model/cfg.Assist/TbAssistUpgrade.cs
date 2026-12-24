namespace cfg.Assist
{
	public class TbAssistUpgrade : TableBase<CAssistUpgrade>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CAssistUpgrade, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CAssistUpgrade x)
			{
				return new ValueDropdownItem(((cfg.Assist.CAssistUpgrade)(x)).CardId + " " + ((cfg.Assist.CAssistUpgrade)(x)).DisplayName(), ((cfg.Assist.CAssistUpgrade)(x)).CardId);
			}
		}

		private readonly Dictionary<int, CAssistUpgrade> _dataMap;

		private readonly List<CAssistUpgrade> _dataList;

		public override string NameSpace => "Assist";

		public Dictionary<int, CAssistUpgrade> DataMap => _dataMap;

		public List<CAssistUpgrade> DataList => _dataList;

		public CAssistUpgrade this[int key] => _dataMap[key];

		public TbAssistUpgrade(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1745_default;
			__obf_state_1745_default:
				base..ctor();
				_dataMap = new Dictionary<int, CAssistUpgrade>();
				_dataList = new List<CAssistUpgrade>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_001a;
			__obf_state_1745_0:
				if (num2 <= 0)
				{
					return;
				}
				goto __obf_state_1745_1;
			__obf_state_1745_1:
				{
					CAssistUpgrade cAssistUpgrade = cfg.Assist.CAssistUpgrade.DeserializeCAssistUpgrade((ByteBuf)(_buf));
					_dataList.Add(cAssistUpgrade);
					_dataMap.Add(((cfg.Assist.CAssistUpgrade)(cAssistUpgrade)).CardId, cAssistUpgrade);
					num2 -= 1;
					goto IL_001a;
				}
			IL_001a:
				goto __obf_state_1745_0;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			CAssistUpgrade cAssistUpgrade = default;
			int num2 = default;
						goto __obf_state_1746_default;
			__obf_state_1746_0:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				cAssistUpgrade = cfg.Assist.CAssistUpgrade.DeserializeCAssistUpgrade((ByteBuf)(_buf));
				if (!((TableBase<cfg.Assist.CAssistUpgrade>)(this)).AddItem((cfg.Assist.CAssistUpgrade)(cAssistUpgrade)))
				{
					goto __obf_state_1746_4;
				}
				goto IL_0087;
			__obf_state_1746_default:
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0092;
			__obf_state_1746_4:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((cfg.Assist.CAssistUpgrade)(_dataMap[((cfg.Assist.CAssistUpgrade)(cAssistUpgrade)).CardId])).ReDeserialize((ByteBuf)(_buf));
				goto IL_0087;
			__obf_state_1746_1:
				num2 -= 1;
				goto IL_0092;
			__obf_state_1746_3:
				{
					if (num2 > 0)
					{
						goto __obf_state_1746_0;
					}
					return;
				}
			IL_0087:
				goto __obf_state_1746_1;
			IL_0092:
				goto __obf_state_1746_3;


		}

		public override bool AddItem(CAssistUpgrade item)
		{
			int num = ((item != null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((!_dataMap.TryAdd(((cfg.Assist.CAssistUpgrade)(item)).CardId, item)) ? 3 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(CAssistUpgrade item)
		{
			int num = ((item == null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 1:
					_dataMap.Remove(((cfg.Assist.CAssistUpgrade)(item)).CardId);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					num = ((!_dataList.Remove(item)) ? 2 : 1);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			List<CAssistUpgrade> list = default;
			Func<CAssistUpgrade, ValueDropdownItem> func = default;
			while (true)
			{
				List<CAssistUpgrade> list2;
				Func<CAssistUpgrade, ValueDropdownItem> func2;
				switch (num)
				{
				case 0:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CAssistUpgrade x) => new ValueDropdownItem(((cfg.Assist.CAssistUpgrade)(x)).CardId + " " + ((cfg.Assist.CAssistUpgrade)(x)).DisplayName(), ((cfg.Assist.CAssistUpgrade)(x)).CardId));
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
						return ((IEnumerable<cfg.Assist.CAssistUpgrade>)(list)).Select((Func<cfg.Assist.CAssistUpgrade, ValueDropdownItem>)(func));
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

		public CAssistUpgrade GetOrDefault(int key)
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

		public CAssistUpgrade Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CAssistUpgrade>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.Assist.CAssistUpgrade)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CAssistUpgrade>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.Assist.CAssistUpgrade)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
