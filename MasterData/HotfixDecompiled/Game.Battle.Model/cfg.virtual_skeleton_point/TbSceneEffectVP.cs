namespace cfg.virtual_skeleton_point
{
	public class TbSceneEffectVP : TableBase<CSceneEffectVP>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CSceneEffectVP, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CSceneEffectVP x)
			{
				return new ValueDropdownItem(((CSceneEffectVP)(x)).Id + " " + ((CSceneEffectVP)(x)).DisplayName(), ((CSceneEffectVP)(x)).Id);
			}
		}

		private readonly Dictionary<int, CSceneEffectVP> _dataMap;

		private readonly List<CSceneEffectVP> _dataList;

		public override string NameSpace => "virtual_skeleton_point";

		public Dictionary<int, CSceneEffectVP> DataMap => _dataMap;

		public List<CSceneEffectVP> DataList => _dataList;

		public CSceneEffectVP this[int key] => _dataMap[key];

		public TbSceneEffectVP(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1497_default;
			__obf_state_1497_2:
				if (num2 > 0)
				{
					goto __obf_state_1497_0;
				}
				return;
			__obf_state_1497_default:
				base..ctor();
				_dataMap = new Dictionary<int, CSceneEffectVP>();
				_dataList = new List<CSceneEffectVP>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0022;
			__obf_state_1497_0:
				{
					CSceneEffectVP cSceneEffectVP = CSceneEffectVP.DeserializeCSceneEffectVP((ByteBuf)(_buf));
					_dataList.Add(cSceneEffectVP);
					_dataMap.Add(((CSceneEffectVP)(cSceneEffectVP)).Id, cSceneEffectVP);
					num2 = ExprUtility.Subtract((num2), (1));
					goto IL_0022;
				}
			IL_0022:
				goto __obf_state_1497_2;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			CSceneEffectVP cSceneEffectVP = default;
			int num2 = default;
						goto __obf_state_1498_default;
			__obf_state_1498_3:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				cSceneEffectVP = CSceneEffectVP.DeserializeCSceneEffectVP((ByteBuf)(_buf));
				if (!((TableBase<CSceneEffectVP>)(this)).AddItem((CSceneEffectVP)(cSceneEffectVP)))
				{
					goto __obf_state_1498_1;
				}
				goto IL_002a;
			__obf_state_1498_1:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((CSceneEffectVP)(_dataMap[((CSceneEffectVP)(cSceneEffectVP)).Id])).ReDeserialize((ByteBuf)(_buf));
				goto IL_002a;
			__obf_state_1498_default:
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0022;
			__obf_state_1498_2:
				num2 -= 1;
				goto IL_0022;
			__obf_state_1498_0:
				{
					if (num2 <= 0)
					{
						return;
					}
					goto __obf_state_1498_3;
				}
			IL_002a:
				goto __obf_state_1498_2;
			IL_0022:
				goto __obf_state_1498_0;


		}

		public override bool AddItem(CSceneEffectVP item)
		{
			int num = ((item != null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 1:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					num = ((!_dataMap.TryAdd(((CSceneEffectVP)(item)).Id, item)) ? 2 : 1);
					break;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CSceneEffectVP item)
		{
			int num = ((item != null) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = (_dataList.Remove(item) ? 3 : 1);
					break;
				case 3:
					_dataMap.Remove(((CSceneEffectVP)(item)).Id);
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			Func<CSceneEffectVP, ValueDropdownItem> func = default;
			List<CSceneEffectVP> list = default;
			while (true)
			{
				List<CSceneEffectVP> list2;
				Func<CSceneEffectVP, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CSceneEffectVP x) => new ValueDropdownItem(((CSceneEffectVP)(x)).Id + " " + ((CSceneEffectVP)(x)).DisplayName(), ((CSceneEffectVP)(x)).Id));
					goto IL_0057;
				case 1:
					{
						return ((IEnumerable<CSceneEffectVP>)(list)).Select((Func<CSceneEffectVP, ValueDropdownItem>)(func));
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

		public CSceneEffectVP GetOrDefault(int key)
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

		public CSceneEffectVP Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CSceneEffectVP>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CSceneEffectVP)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CSceneEffectVP>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CSceneEffectVP)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
