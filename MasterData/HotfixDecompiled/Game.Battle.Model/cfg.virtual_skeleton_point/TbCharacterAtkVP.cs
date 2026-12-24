namespace cfg.virtual_skeleton_point
{
	public class TbCharacterAtkVP : TableBase<CCharacterAtkVP>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CCharacterAtkVP, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CCharacterAtkVP x)
			{
				return new ValueDropdownItem(((CCharacterAtkVP)(x)).Id + " " + ((CCharacterAtkVP)(x)).DisplayName(), ((CCharacterAtkVP)(x)).Id);
			}
		}

		private readonly Dictionary<int, CCharacterAtkVP> _dataMap;

		private readonly List<CCharacterAtkVP> _dataList;

		public override string NameSpace => "virtual_skeleton_point";

		public Dictionary<int, CCharacterAtkVP> DataMap => _dataMap;

		public List<CCharacterAtkVP> DataList => _dataList;

		public CCharacterAtkVP this[int key] => _dataMap[key];

		public TbCharacterAtkVP(ByteBuf _buf)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (num2 <= 0)
					{
						return;
					}
					num = 2;
					continue;
				case 2:
				{
					CCharacterAtkVP cCharacterAtkVP = CCharacterAtkVP.DeserializeCCharacterAtkVP((ByteBuf)(_buf));
					_dataList.Add(cCharacterAtkVP);
					_dataMap.Add(((CCharacterAtkVP)(cCharacterAtkVP)).Id, cCharacterAtkVP);
					num2 = ExprUtility.Subtract((num2), (1));
					break;
				}
				default:
					base..ctor();
					_dataMap = new Dictionary<int, CCharacterAtkVP>();
					_dataList = new List<CCharacterAtkVP>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				}
				num = 0;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
			CCharacterAtkVP cCharacterAtkVP = default;
						goto __obf_state_1494_default;
			__obf_state_1494_default:
				num3 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0040;
			__obf_state_1494_1:
				num2 = ((ByteBuf)(_buf)).ReaderIndex;
				cCharacterAtkVP = CCharacterAtkVP.DeserializeCCharacterAtkVP((ByteBuf)(_buf));
				if (!((TableBase<CCharacterAtkVP>)(this)).AddItem((CCharacterAtkVP)(cCharacterAtkVP)))
				{
					goto __obf_state_1494_0;
				}
				goto IL_0038;
			__obf_state_1494_4:
				num3 -= 1;
				goto IL_0040;
			__obf_state_1494_3:
				if (num3 <= 0)
				{
					return;
				}
				goto __obf_state_1494_1;
			__obf_state_1494_0:
				{
					((ByteBuf)(_buf)).ReaderIndex = (num2);
					((CCharacterAtkVP)(_dataMap[((CCharacterAtkVP)(cCharacterAtkVP)).Id])).ReDeserialize((ByteBuf)(_buf));
					goto IL_0038;
				}
			IL_0040:
				goto __obf_state_1494_3;
			IL_0038:
				goto __obf_state_1494_4;


		}

		public override bool AddItem(CCharacterAtkVP item)
		{
			int num = ((item != null) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = (_dataMap.TryAdd(((CCharacterAtkVP)(item)).Id, item) ? 3 : 1);
					break;
				case 3:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CCharacterAtkVP item)
		{
			int num = ((item != null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				case 0:
					_dataMap.Remove(((CCharacterAtkVP)(item)).Id);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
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
			int num = 0;
			Func<CCharacterAtkVP, ValueDropdownItem> func = default;
			List<CCharacterAtkVP> list = default;
			while (true)
			{
				List<CCharacterAtkVP> list2;
				Func<CCharacterAtkVP, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CCharacterAtkVP x) => new ValueDropdownItem(((CCharacterAtkVP)(x)).Id + " " + ((CCharacterAtkVP)(x)).DisplayName(), ((CCharacterAtkVP)(x)).Id));
					goto IL_0057;
				case 1:
					{
						return ((IEnumerable<CCharacterAtkVP>)(list)).Select((Func<CCharacterAtkVP, ValueDropdownItem>)(func));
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

		public CCharacterAtkVP GetOrDefault(int key)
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

		public CCharacterAtkVP Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CCharacterAtkVP>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CCharacterAtkVP)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CCharacterAtkVP>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CCharacterAtkVP)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
