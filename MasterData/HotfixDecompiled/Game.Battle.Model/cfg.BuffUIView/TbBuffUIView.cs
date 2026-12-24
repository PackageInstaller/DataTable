namespace cfg.BuffUIView
{
	public class TbBuffUIView : TableBase<CBuffUIView>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CBuffUIView, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CBuffUIView x)
			{
				return new ValueDropdownItem(((CBuffUIView)(x)).Type.ToString() + " " + ((CBuffUIView)(x)).DisplayName(), ((CBuffUIView)(x)).Type);
			}
		}

		private readonly Dictionary<EBuffUIViewType, CBuffUIView> _dataMap;

		private readonly List<CBuffUIView> _dataList;

		public override string NameSpace => "BuffUIView";

		public Dictionary<EBuffUIViewType, CBuffUIView> DataMap => _dataMap;

		public List<CBuffUIView> DataList => _dataList;

		public CBuffUIView this[EBuffUIViewType key] => _dataMap[key];

		public TbBuffUIView(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1694_default;
			__obf_state_1694_default:
				base..ctor();
				_dataMap = new Dictionary<EBuffUIViewType, CBuffUIView>();
				_dataList = new List<CBuffUIView>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_001a;
			__obf_state_1694_2:
				{
					CBuffUIView cBuffUIView = CBuffUIView.DeserializeCBuffUIView((ByteBuf)(_buf));
					_dataList.Add(cBuffUIView);
					_dataMap.Add(((CBuffUIView)(cBuffUIView)).Type, cBuffUIView);
					num2 = ExprUtility.Subtract((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_001a;
				}
			__obf_state_1694_1:
				{
					if (num2 <= 0)
					{
						return;
					}
					goto __obf_state_1694_2;
				}
			IL_001a:
				goto __obf_state_1694_1;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
			CBuffUIView cBuffUIView = default;
						goto __obf_state_1695_default;
			__obf_state_1695_2:
				num3 -= ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_0022;
			__obf_state_1695_1:
				if (num3 > 0)
				{
					goto __obf_state_1695_0;
				}
				return;
			__obf_state_1695_default:
				num3 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0022;
			__obf_state_1695_0:
				num2 = ((ByteBuf)(_buf)).ReaderIndex;
				cBuffUIView = CBuffUIView.DeserializeCBuffUIView((ByteBuf)(_buf));
				if (!((TableBase<CBuffUIView>)(this)).AddItem((CBuffUIView)(cBuffUIView)))
				{
					goto __obf_state_1695_4;
				}
				goto IL_004b;
			__obf_state_1695_4:
				{
					((ByteBuf)(_buf)).ReaderIndex = (num2);
					((CBuffUIView)(_dataMap[((CBuffUIView)(cBuffUIView)).Type])).ReDeserialize((ByteBuf)(_buf));
					goto IL_004b;
				}
			IL_004b:
				goto __obf_state_1695_2;
			IL_0022:
				goto __obf_state_1695_1;


		}

		public override bool AddItem(CBuffUIView item)
		{
			int num = ((item != null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 2:
					num = ((!_dataMap.TryAdd(((CBuffUIView)(item)).Type, item)) ? 1 : 0);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CBuffUIView item)
		{
			int num = ((item == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 1:
					_dataMap.Remove(((CBuffUIView)(item)).Type);
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((!_dataList.Remove(item)) ? 2 : 1);
					break;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			Func<CBuffUIView, ValueDropdownItem> func = default;
			List<CBuffUIView> list = default;
			while (true)
			{
				List<CBuffUIView> list2;
				Func<CBuffUIView, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CBuffUIView x) => new ValueDropdownItem(((CBuffUIView)(x)).Type.ToString() + " " + ((CBuffUIView)(x)).DisplayName(), ((CBuffUIView)(x)).Type));
					goto IL_0057;
				case 1:
					{
						return ((IEnumerable<CBuffUIView>)(list)).Select((Func<CBuffUIView, ValueDropdownItem>)(func));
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

		public CBuffUIView GetOrDefault(EBuffUIViewType key)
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

		public CBuffUIView Get(EBuffUIViewType key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CBuffUIView>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CBuffUIView)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CBuffUIView>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CBuffUIView)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
