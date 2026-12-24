namespace cfg.character
{
	public class TbRelation : TableBase<CRelation>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CRelation, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CRelation x)
			{
				return new ValueDropdownItem(((CRelation)(x)).ConfigId + " " + ((CRelation)(x)).DisplayName(), ((CRelation)(x)).ConfigId);
			}
		}

		private readonly Dictionary<int, CRelation> _dataMap;

		private readonly List<CRelation> _dataList;

		public override string NameSpace => "character";

		public Dictionary<int, CRelation> DataMap => _dataMap;

		public List<CRelation> DataList => _dataList;

		public CRelation this[int key] => _dataMap[key];

		public TbRelation(ByteBuf _buf)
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
				default:
					base..ctor();
					_dataMap = new Dictionary<int, CRelation>();
					_dataList = new List<CRelation>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 0:
				{
					CRelation cRelation = CRelation.DeserializeCRelation((ByteBuf)(_buf));
					_dataList.Add(cRelation);
					_dataMap.Add(((CRelation)(cRelation)).ConfigId, cRelation);
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				}
				}
				num = 2;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			CRelation cRelation = default;
			int num2 = default;
						goto __obf_state_1921_default;
			__obf_state_1921_3:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				cRelation = CRelation.DeserializeCRelation((ByteBuf)(_buf));
				if (!((TableBase<CRelation>)(this)).AddItem((CRelation)(cRelation)))
				{
					goto __obf_state_1921_0;
				}
				goto IL_0076;
			__obf_state_1921_1:
				num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_0055;
			__obf_state_1921_default:
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0055;
			__obf_state_1921_0:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((CRelation)(_dataMap[((CRelation)(cRelation)).ConfigId])).ReDeserialize((ByteBuf)(_buf));
				goto IL_0076;
			__obf_state_1921_4:
				{
					if (num2 <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					goto __obf_state_1921_3;
				}
			IL_0076:
				goto __obf_state_1921_1;
			IL_0055:
				goto __obf_state_1921_4;


		}

		public override bool AddItem(CRelation item)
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
					num = ((!_dataMap.TryAdd(((CRelation)(item)).ConfigId, item)) ? 2 : 1);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(CRelation item)
		{
			int num = ((item == null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 3:
					_dataMap.Remove(((CRelation)(item)).ConfigId);
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					num = (_dataList.Remove(item) ? 3 : 1);
					break;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			Func<CRelation, ValueDropdownItem> func = default;
			List<CRelation> list = default;
			while (true)
			{
				List<CRelation> list2;
				Func<CRelation, ValueDropdownItem> func2;
				switch (num)
				{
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
				case 1:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CRelation x) => new ValueDropdownItem(((CRelation)(x)).ConfigId + " " + ((CRelation)(x)).DisplayName(), ((CRelation)(x)).ConfigId));
					goto IL_0057;
				case 2:
					{
						return ((IEnumerable<CRelation>)(list)).Select((Func<CRelation, ValueDropdownItem>)(func));
					}
					IL_0057:
					func = func2;
					list = list2;
					num = 2;
					break;
				}
			}
		}

		public override IEnumerable GetDataList()
		{
			return _dataList;
		}

		public CRelation GetOrDefault(int key)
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

		public CRelation Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CRelation>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CRelation)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CRelation>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CRelation)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
