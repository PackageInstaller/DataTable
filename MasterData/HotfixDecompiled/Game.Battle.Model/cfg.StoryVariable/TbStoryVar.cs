namespace cfg.StoryVariable
{
	public class TbStoryVar : TableBase<CStoryVar>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CStoryVar, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CStoryVar x)
			{
				return new ValueDropdownItem(((cfg.StoryVariable.CStoryVar)(x)).ChangeID + " " + ((cfg.StoryVariable.CStoryVar)(x)).DisplayName(), ((cfg.StoryVariable.CStoryVar)(x)).ChangeID);
			}
		}

		private readonly Dictionary<int, CStoryVar> _dataMap;

		private readonly List<CStoryVar> _dataList;

		public override string NameSpace => "StoryVariable";

		public Dictionary<int, CStoryVar> DataMap => _dataMap;

		public List<CStoryVar> DataList => _dataList;

		public CStoryVar this[int key] => _dataMap[key];

		public TbStoryVar(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1527_default;
			__obf_state_1527_default:
				base..ctor();
				_dataMap = new Dictionary<int, CStoryVar>();
				_dataList = new List<CStoryVar>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_004c;
			__obf_state_1527_2:
				if (num2 > 0)
				{
					goto __obf_state_1527_0;
				}
				return;
			__obf_state_1527_0:
				{
					CStoryVar cStoryVar = cfg.StoryVariable.CStoryVar.DeserializeCStoryVar((ByteBuf)(_buf));
					_dataList.Add(cStoryVar);
					_dataMap.Add(((cfg.StoryVariable.CStoryVar)(cStoryVar)).ChangeID, cStoryVar);
					num2 -= 1;
					goto IL_004c;
				}
			IL_004c:
				goto __obf_state_1527_2;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
			CStoryVar cStoryVar = default;
						goto __obf_state_1528_default;
			__obf_state_1528_default:
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_007a;
			__obf_state_1528_3:
				if (num2 <= 0)
				{
					return;
				}
				goto __obf_state_1528_2;
			__obf_state_1528_1:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((cfg.StoryVariable.CStoryVar)(_dataMap[((cfg.StoryVariable.CStoryVar)(cStoryVar)).ChangeID])).ReDeserialize((ByteBuf)(_buf));
				goto IL_00b5;
			__obf_state_1528_2:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				cStoryVar = cfg.StoryVariable.CStoryVar.DeserializeCStoryVar((ByteBuf)(_buf));
				if (!((TableBase<cfg.StoryVariable.CStoryVar>)(this)).AddItem((cfg.StoryVariable.CStoryVar)(cStoryVar)))
				{
					goto __obf_state_1528_1;
				}
				goto IL_00b5;
			__obf_state_1528_4:
				{
					num2 = ExprUtility.Subtract((num2), (1));
					goto IL_007a;
				}
			IL_00b5:
				goto __obf_state_1528_4;
			IL_007a:
				goto __obf_state_1528_3;


		}

		public override bool AddItem(CStoryVar item)
		{
			int num = ((item == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = (_dataMap.TryAdd(((cfg.StoryVariable.CStoryVar)(item)).ChangeID, item) ? 1 : 2);
					break;
				case 1:
					_dataList.Add(item);
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CStoryVar item)
		{
			int num = ((item == null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((!_dataList.Remove(item)) ? 2 : 3);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					_dataMap.Remove(((cfg.StoryVariable.CStoryVar)(item)).ChangeID);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			Func<CStoryVar, ValueDropdownItem> func = default;
			List<CStoryVar> list = default;
			while (true)
			{
				List<CStoryVar> list2;
				Func<CStoryVar, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CStoryVar x) => new ValueDropdownItem(((cfg.StoryVariable.CStoryVar)(x)).ChangeID + " " + ((cfg.StoryVariable.CStoryVar)(x)).DisplayName(), ((cfg.StoryVariable.CStoryVar)(x)).ChangeID));
					goto IL_0057;
				case 1:
					{
						return ((IEnumerable<cfg.StoryVariable.CStoryVar>)(list)).Select((Func<cfg.StoryVariable.CStoryVar, ValueDropdownItem>)(func));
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

		public CStoryVar GetOrDefault(int key)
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

		public CStoryVar Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CStoryVar>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.StoryVariable.CStoryVar)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CStoryVar>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.StoryVariable.CStoryVar)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
