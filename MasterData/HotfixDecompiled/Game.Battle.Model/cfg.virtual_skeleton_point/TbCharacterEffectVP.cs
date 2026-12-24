namespace cfg.virtual_skeleton_point
{
	public class TbCharacterEffectVP : TableBase<CCharacterEffectVP>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CCharacterEffectVP, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CCharacterEffectVP x)
			{
				return new ValueDropdownItem(((CCharacterEffectVP)(x)).Id + " " + ((CCharacterEffectVP)(x)).DisplayName(), ((CCharacterEffectVP)(x)).Id);
			}
		}

		private readonly Dictionary<int, CCharacterEffectVP> _dataMap;

		private readonly List<CCharacterEffectVP> _dataList;

		public override string NameSpace => "virtual_skeleton_point";

		public Dictionary<int, CCharacterEffectVP> DataMap => _dataMap;

		public List<CCharacterEffectVP> DataList => _dataList;

		public CCharacterEffectVP this[int key] => _dataMap[key];

		public TbCharacterEffectVP(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1495_default;
			__obf_state_1495_1:
				{
					CCharacterEffectVP cCharacterEffectVP = CCharacterEffectVP.DeserializeCCharacterEffectVP((ByteBuf)(_buf));
					_dataList.Add(cCharacterEffectVP);
					_dataMap.Add(((CCharacterEffectVP)(cCharacterEffectVP)).Id, cCharacterEffectVP);
					num2 -= 1;
					goto IL_0061;
				}
			__obf_state_1495_0:
				if (num2 > 0)
				{
					goto __obf_state_1495_1;
				}
				return;
			__obf_state_1495_default:
				{
					base..ctor();
					_dataMap = new Dictionary<int, CCharacterEffectVP>();
					_dataList = new List<CCharacterEffectVP>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0061;
				}
			IL_0061:
				goto __obf_state_1495_0;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			CCharacterEffectVP cCharacterEffectVP = default;
			int num2 = default;
						goto __obf_state_1496_default;
			__obf_state_1496_3:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((CCharacterEffectVP)(_dataMap[((CCharacterEffectVP)(cCharacterEffectVP)).Id])).ReDeserialize((ByteBuf)(_buf));
				goto IL_0032;
			__obf_state_1496_default:
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_002a;
			__obf_state_1496_2:
				if (num2 > 0)
				{
					goto __obf_state_1496_0;
				}
				return;
			__obf_state_1496_0:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				cCharacterEffectVP = CCharacterEffectVP.DeserializeCCharacterEffectVP((ByteBuf)(_buf));
				if (!((TableBase<CCharacterEffectVP>)(this)).AddItem((CCharacterEffectVP)(cCharacterEffectVP)))
				{
					goto __obf_state_1496_3;
				}
				goto IL_0032;
			__obf_state_1496_1:
				{
					num2 = ExprUtility.Subtract((num2), (1));
					goto IL_002a;
				}
			IL_0032:
				goto __obf_state_1496_1;
			IL_002a:
				goto __obf_state_1496_2;


		}

		public override bool AddItem(CCharacterEffectVP item)
		{
			int num = ((item != null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = (_dataMap.TryAdd(((CCharacterEffectVP)(item)).Id, item) ? 1 : 3);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CCharacterEffectVP item)
		{
			int num = ((item != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 1:
					_dataMap.Remove(((CCharacterEffectVP)(item)).Id);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					num = ((!_dataList.Remove(item)) ? 2 : 1);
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
			Func<CCharacterEffectVP, ValueDropdownItem> func = default;
			List<CCharacterEffectVP> list = default;
			while (true)
			{
				List<CCharacterEffectVP> list2;
				Func<CCharacterEffectVP, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CCharacterEffectVP x) => new ValueDropdownItem(((CCharacterEffectVP)(x)).Id + " " + ((CCharacterEffectVP)(x)).DisplayName(), ((CCharacterEffectVP)(x)).Id));
					goto IL_0057;
				case 1:
					{
						return ((IEnumerable<CCharacterEffectVP>)(list)).Select((Func<CCharacterEffectVP, ValueDropdownItem>)(func));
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

		public CCharacterEffectVP GetOrDefault(int key)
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

		public CCharacterEffectVP Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CCharacterEffectVP>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CCharacterEffectVP)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CCharacterEffectVP>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CCharacterEffectVP)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
