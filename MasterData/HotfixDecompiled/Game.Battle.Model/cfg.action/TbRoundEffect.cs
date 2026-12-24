namespace cfg.action
{
	public class TbRoundEffect : TableBase<CRoundEffect>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CRoundEffect, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CRoundEffect x)
			{
				return new ValueDropdownItem(((CRoundEffect)(x)).ID + " " + ((CRoundEffect)(x)).DisplayName(), ((CRoundEffect)(x)).ID);
			}
		}

		private readonly Dictionary<int, CRoundEffect> _dataMap;

		private readonly List<CRoundEffect> _dataList;

		public override string NameSpace => "action";

		public Dictionary<int, CRoundEffect> DataMap => _dataMap;

		public List<CRoundEffect> DataList => _dataList;

		public CRoundEffect this[int key] => _dataMap[key];

		public TbRoundEffect(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1906_default;
			__obf_state_1906_default:
				base..ctor();
				_dataMap = new Dictionary<int, CRoundEffect>();
				_dataList = new List<CRoundEffect>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0044;
			__obf_state_1906_0:
				if (num2 > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_1906_2;
				}
				return;
			__obf_state_1906_2:
				{
					CRoundEffect cRoundEffect = CRoundEffect.DeserializeCRoundEffect((ByteBuf)(_buf));
					_dataList.Add(cRoundEffect);
					_dataMap.Add(((CRoundEffect)(cRoundEffect)).ID, cRoundEffect);
					num2 = ExprUtility.Subtract((num2), (1));
					goto IL_0044;
				}
			IL_0044:
				goto __obf_state_1906_0;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
			CRoundEffect cRoundEffect = default;
						goto __obf_state_1907_default;
			__obf_state_1907_2:
				if (num3 > 0)
				{
					goto __obf_state_1907_4;
				}
				return;
			__obf_state_1907_3:
				num3 -= 1;
				goto IL_004d;
			__obf_state_1907_1:
				((ByteBuf)(_buf)).ReaderIndex = (num2);
				((CRoundEffect)(_dataMap[((CRoundEffect)(cRoundEffect)).ID])).ReDeserialize((ByteBuf)(_buf));
				goto IL_009a;
			__obf_state_1907_default:
				num3 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_004d;
			__obf_state_1907_4:
				{
					num2 = ((ByteBuf)(_buf)).ReaderIndex;
					cRoundEffect = CRoundEffect.DeserializeCRoundEffect((ByteBuf)(_buf));
					if (!((TableBase<CRoundEffect>)(this)).AddItem((CRoundEffect)(cRoundEffect)))
					{
						goto __obf_state_1907_1;
					}
					goto IL_009a;
				}
			IL_009a:
				goto __obf_state_1907_3;
			IL_004d:
				goto __obf_state_1907_2;


		}

		public override bool AddItem(CRoundEffect item)
		{
			int num = ((item != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((!_dataMap.TryAdd(((CRoundEffect)(item)).ID, item)) ? 1 : 2);
					break;
				case 2:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CRoundEffect item)
		{
			int num = ((item == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 1:
					_dataMap.Remove(((CRoundEffect)(item)).ID);
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = (_dataList.Remove(item) ? 1 : 2);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			List<CRoundEffect> list = default;
			Func<CRoundEffect, ValueDropdownItem> func = default;
			while (true)
			{
				List<CRoundEffect> list2;
				Func<CRoundEffect, ValueDropdownItem> func2;
				switch (num)
				{
				case 1:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CRoundEffect x) => new ValueDropdownItem(((CRoundEffect)(x)).ID + " " + ((CRoundEffect)(x)).DisplayName(), ((CRoundEffect)(x)).ID));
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
						return ((IEnumerable<CRoundEffect>)(list)).Select((Func<CRoundEffect, ValueDropdownItem>)(func));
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

		public CRoundEffect GetOrDefault(int key)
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

		public CRoundEffect Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CRoundEffect>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CRoundEffect)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CRoundEffect>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CRoundEffect)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
