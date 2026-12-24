namespace cfg.character_postprocess_anim
{
	public class TbColl : TableBase<CCollTable>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CCollTable, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CCollTable x)
			{
				return new ValueDropdownItem(((CCollTable)(x)).ID + " " + ((CCollTable)(x)).DisplayName(), ((CCollTable)(x)).ID);
			}
		}

		private readonly Dictionary<int, CCollTable> _dataMap;

		private readonly List<CCollTable> _dataList;

		public override string NameSpace => "character_postprocess_anim";

		public Dictionary<int, CCollTable> DataMap => _dataMap;

		public List<CCollTable> DataList => _dataList;

		public CCollTable this[int key] => _dataMap[key];

		public TbColl(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1679_default;
			__obf_state_1679_default:
				base..ctor();
				_dataMap = new Dictionary<int, CCollTable>();
				_dataList = new List<CCollTable>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_004c;
			__obf_state_1679_0:
				{
					CCollTable cCollTable = CCollTable.DeserializeCCollTable((ByteBuf)(_buf));
					_dataList.Add(cCollTable);
					_dataMap.Add(((CCollTable)(cCollTable)).ID, cCollTable);
					num2 = ExprUtility.Subtract((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_004c;
				}
			__obf_state_1679_2:
				{
					if (num2 > 0)
					{
						goto __obf_state_1679_0;
					}
					return;
				}
			IL_004c:
				goto __obf_state_1679_2;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 0;
			int num3 = default;
			CCollTable cCollTable = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((CCollTable)(_dataMap[((CCollTable)(cCollTable)).ID])).ReDeserialize((ByteBuf)(_buf));
					goto IL_0054;
				case 3:
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				case 4:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cCollTable = CCollTable.DeserializeCCollTable((ByteBuf)(_buf));
					if (!((TableBase<CCollTable>)(this)).AddItem((CCollTable)(cCollTable)))
					{
						num = 2;
						continue;
					}
					goto IL_0054;
				default:
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 1:
					{
						if (num2 <= 0)
						{
							return;
						}
						num = 4;
						continue;
					}
					IL_0054:
					num = 3;
					continue;
				}
				num = 1;
			}
		}

		public override bool AddItem(CCollTable item)
		{
			int num = ((item != null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 2:
					num = ((!_dataMap.TryAdd(((CCollTable)(item)).ID, item)) ? 3 : 1);
					break;
				case 1:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CCollTable item)
		{
			int num = ((item == null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((!_dataList.Remove(item)) ? 1 : 2);
					break;
				case 2:
					_dataMap.Remove(((CCollTable)(item)).ID);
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
			int num = 2;
			List<CCollTable> list = default;
			Func<CCollTable, ValueDropdownItem> func = default;
			while (true)
			{
				List<CCollTable> list2;
				Func<CCollTable, ValueDropdownItem> func2;
				switch (num)
				{
				case 1:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CCollTable x) => new ValueDropdownItem(((CCollTable)(x)).ID + " " + ((CCollTable)(x)).DisplayName(), ((CCollTable)(x)).ID));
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
						return ((IEnumerable<CCollTable>)(list)).Select((Func<CCollTable, ValueDropdownItem>)(func));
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

		public CCollTable GetOrDefault(int key)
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

		public CCollTable Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CCollTable>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CCollTable)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CCollTable>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CCollTable)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
