namespace cfg.Assist
{
	public class TbAssistItemExp : TableBase<CAssistItemExp>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CAssistItemExp, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CAssistItemExp x)
			{
				return new ValueDropdownItem(((cfg.Assist.CAssistItemExp)(x)).ItemId + " " + ((cfg.Assist.CAssistItemExp)(x)).DisplayName(), ((cfg.Assist.CAssistItemExp)(x)).ItemId);
			}
		}

		private readonly Dictionary<int, CAssistItemExp> _dataMap;

		private readonly List<CAssistItemExp> _dataList;

		public override string NameSpace => "Assist";

		public Dictionary<int, CAssistItemExp> DataMap => _dataMap;

		public List<CAssistItemExp> DataList => _dataList;

		public CAssistItemExp this[int key] => _dataMap[key];

		public TbAssistItemExp(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1744_default;
			__obf_state_1744_default:
				base..ctor();
				_dataMap = new Dictionary<int, CAssistItemExp>();
				_dataList = new List<CAssistItemExp>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_001a;
			__obf_state_1744_1:
				if (num2 > 0)
				{
					goto __obf_state_1744_2;
				}
				return;
			__obf_state_1744_2:
				{
					CAssistItemExp cAssistItemExp = cfg.Assist.CAssistItemExp.DeserializeCAssistItemExp((ByteBuf)(_buf));
					_dataList.Add(cAssistItemExp);
					_dataMap.Add(((cfg.Assist.CAssistItemExp)(cAssistItemExp)).ItemId, cAssistItemExp);
					num2 -= 1;
					goto IL_001a;
				}
			IL_001a:
				goto __obf_state_1744_1;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 4;
			int num3 = default;
			CAssistItemExp cAssistItemExp = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cAssistItemExp = cfg.Assist.CAssistItemExp.DeserializeCAssistItemExp((ByteBuf)(_buf));
					if (!((TableBase<cfg.Assist.CAssistItemExp>)(this)).AddItem((cfg.Assist.CAssistItemExp)(cAssistItemExp)))
					{
						num = 3;
						continue;
					}
					goto IL_005d;
				case 2:
					if (num2 <= 0)
					{
						return;
					}
					num = 0;
					continue;
				case 3:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((cfg.Assist.CAssistItemExp)(_dataMap[((cfg.Assist.CAssistItemExp)(cAssistItemExp)).ItemId])).ReDeserialize((ByteBuf)(_buf));
					goto IL_005d;
				case 1:
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				default:
					{
						num2 = ((ByteBuf)(_buf)).ReadSize();
						break;
					}
					IL_005d:
					num = 1;
					continue;
				}
				num = 2;
			}
		}

		public override bool AddItem(CAssistItemExp item)
		{
			int num = ((item != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 2:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 0:
					num = ((!_dataMap.TryAdd(((cfg.Assist.CAssistItemExp)(item)).ItemId, item)) ? 1 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CAssistItemExp item)
		{
			int num = ((item == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = (_dataList.Remove(item) ? 2 : 1);
					break;
				case 2:
					_dataMap.Remove(((cfg.Assist.CAssistItemExp)(item)).ItemId);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			Func<CAssistItemExp, ValueDropdownItem> func = default;
			List<CAssistItemExp> list = default;
			while (true)
			{
				List<CAssistItemExp> list2;
				Func<CAssistItemExp, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CAssistItemExp x) => new ValueDropdownItem(((cfg.Assist.CAssistItemExp)(x)).ItemId + " " + ((cfg.Assist.CAssistItemExp)(x)).DisplayName(), ((cfg.Assist.CAssistItemExp)(x)).ItemId));
					goto IL_0057;
				case 1:
					{
						return ((IEnumerable<cfg.Assist.CAssistItemExp>)(list)).Select((Func<cfg.Assist.CAssistItemExp, ValueDropdownItem>)(func));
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

		public CAssistItemExp GetOrDefault(int key)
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

		public CAssistItemExp Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CAssistItemExp>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.Assist.CAssistItemExp)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CAssistItemExp>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.Assist.CAssistItemExp)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
