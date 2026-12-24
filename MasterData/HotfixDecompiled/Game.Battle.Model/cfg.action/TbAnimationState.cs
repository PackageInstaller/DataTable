namespace cfg.action
{
	public class TbAnimationState : TableBase<CAnimationState>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CAnimationState, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CAnimationState x)
			{
				return new ValueDropdownItem(((CAnimationState)(x)).Id + " " + ((CAnimationState)(x)).DisplayName(), ((CAnimationState)(x)).Id);
			}
		}

		private readonly Dictionary<int, CAnimationState> _dataMap;

		private readonly List<CAnimationState> _dataList;

		public override string NameSpace => "action";

		public Dictionary<int, CAnimationState> DataMap => _dataMap;

		public List<CAnimationState> DataList => _dataList;

		public CAnimationState this[int key] => _dataMap[key];

		public TbAnimationState(ByteBuf _buf)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (num2 <= 0)
					{
						return;
					}
					num = 0;
					continue;
				case 0:
				{
					CAnimationState cAnimationState = CAnimationState.DeserializeCAnimationState((ByteBuf)(_buf));
					_dataList.Add(cAnimationState);
					_dataMap.Add(((CAnimationState)(cAnimationState)).Id, cAnimationState);
					num2 -= 1;
					break;
				}
				default:
					base..ctor();
					_dataMap = new Dictionary<int, CAnimationState>();
					_dataList = new List<CAnimationState>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				}
				num = 2;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
			CAnimationState cAnimationState = default;
						goto __obf_state_1892_default;
			__obf_state_1892_default:
				num3 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_005b;
			__obf_state_1892_3:
				num3 -= 1;
				goto IL_005b;
			__obf_state_1892_0:
				if (num3 <= 0)
				{
					return;
				}
				goto __obf_state_1892_1;
			__obf_state_1892_2:
				((ByteBuf)(_buf)).ReaderIndex = (num2);
				((CAnimationState)(_dataMap[((CAnimationState)(cAnimationState)).Id])).ReDeserialize((ByteBuf)(_buf));
				goto IL_0040;
			__obf_state_1892_1:
				{
					num2 = ((ByteBuf)(_buf)).ReaderIndex;
					cAnimationState = CAnimationState.DeserializeCAnimationState((ByteBuf)(_buf));
					if (!((TableBase<CAnimationState>)(this)).AddItem((CAnimationState)(cAnimationState)))
					{
						goto __obf_state_1892_2;
					}
					goto IL_0040;
				}
			IL_0040:
				goto __obf_state_1892_3;
			IL_005b:
				goto __obf_state_1892_0;


		}

		public override bool AddItem(CAnimationState item)
		{
			int num = ((item == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((!_dataMap.TryAdd(((CAnimationState)(item)).Id, item)) ? 2 : 1);
					break;
				case 1:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(CAnimationState item)
		{
			int num = ((item == null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 0:
					num = (_dataList.Remove(item) ? 3 : 2);
					break;
				case 3:
					_dataMap.Remove(((CAnimationState)(item)).Id);
					return (byte)(1) != 0;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			List<CAnimationState> list = default;
			Func<CAnimationState, ValueDropdownItem> func = default;
			while (true)
			{
				List<CAnimationState> list2;
				Func<CAnimationState, ValueDropdownItem> func2;
				switch (num)
				{
				case 1:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CAnimationState x) => new ValueDropdownItem(((CAnimationState)(x)).Id + " " + ((CAnimationState)(x)).DisplayName(), ((CAnimationState)(x)).Id));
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
						return ((IEnumerable<CAnimationState>)(list)).Select((Func<CAnimationState, ValueDropdownItem>)(func));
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

		public CAnimationState GetOrDefault(int key)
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

		public CAnimationState Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CAnimationState>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CAnimationState)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CAnimationState>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CAnimationState)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
