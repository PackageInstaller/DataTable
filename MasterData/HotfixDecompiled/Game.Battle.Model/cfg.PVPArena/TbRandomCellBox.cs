namespace cfg.PVPArena
{
	public class TbRandomCellBox : TableBase<CRandomCellBox>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CRandomCellBox, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CRandomCellBox x)
			{
				return new ValueDropdownItem(((cfg.PVPArena.CRandomCellBox)(x)).Id + " " + ((cfg.PVPArena.CRandomCellBox)(x)).DisplayName(), ((cfg.PVPArena.CRandomCellBox)(x)).Id);
			}
		}

		private readonly Dictionary<int, CRandomCellBox> _dataMap;

		private readonly List<CRandomCellBox> _dataList;

		public override string NameSpace => "PVPArena";

		public Dictionary<int, CRandomCellBox> DataMap => _dataMap;

		public List<CRandomCellBox> DataList => _dataList;

		public CRandomCellBox this[int key] => _dataMap[key];

		public TbRandomCellBox(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1560_default;
			__obf_state_1560_2:
				{
					CRandomCellBox cRandomCellBox = cfg.PVPArena.CRandomCellBox.DeserializeCRandomCellBox((ByteBuf)(_buf));
					_dataList.Add(cRandomCellBox);
					_dataMap.Add(((cfg.PVPArena.CRandomCellBox)(cRandomCellBox)).Id, cRandomCellBox);
					num2 -= 1;
					goto IL_001a;
				}
			__obf_state_1560_0:
				if (num2 > 0)
				{
					goto __obf_state_1560_2;
				}
				return;
			__obf_state_1560_default:
				{
					base..ctor();
					_dataMap = new Dictionary<int, CRandomCellBox>();
					_dataList = new List<CRandomCellBox>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_001a;
				}
			IL_001a:
				goto __obf_state_1560_0;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 0;
			int num3 = default;
			int num2 = default;
			CRandomCellBox cRandomCellBox = default;
			while (true)
			{
				switch (num)
				{
				default:
					num3 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0078;
				case 2:
					num2 = ((ByteBuf)(_buf)).ReaderIndex;
					cRandomCellBox = cfg.PVPArena.CRandomCellBox.DeserializeCRandomCellBox((ByteBuf)(_buf));
					if (!((TableBase<cfg.PVPArena.CRandomCellBox>)(this)).AddItem((cfg.PVPArena.CRandomCellBox)(cRandomCellBox)))
					{
						num = 4;
						continue;
					}
					break;
				case 3:
					num3 -= 1;
					goto IL_0078;
				case 1:
					if (num3 <= 0)
					{
						return;
					}
					num = 2;
					continue;
				case 4:
					{
						((ByteBuf)(_buf)).ReaderIndex = (num2);
						((cfg.PVPArena.CRandomCellBox)(_dataMap[((cfg.PVPArena.CRandomCellBox)(cRandomCellBox)).Id])).ReDeserialize((ByteBuf)(_buf));
						break;
					}
					IL_0078:
					num = 1;
					continue;
				}
				num = 3;
			}
		}

		public override bool AddItem(CRandomCellBox item)
		{
			int num = ((item == null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((!_dataMap.TryAdd(((cfg.PVPArena.CRandomCellBox)(item)).Id, item)) ? 2 : 1);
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

		public override bool RemoveItem(CRandomCellBox item)
		{
			int num = ((item == null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					_dataMap.Remove(((cfg.PVPArena.CRandomCellBox)(item)).Id);
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((!_dataList.Remove(item)) ? 1 : 0);
					break;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			Func<CRandomCellBox, ValueDropdownItem> func = default;
			List<CRandomCellBox> list = default;
			while (true)
			{
				List<CRandomCellBox> list2;
				Func<CRandomCellBox, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CRandomCellBox x) => new ValueDropdownItem(((cfg.PVPArena.CRandomCellBox)(x)).Id + " " + ((cfg.PVPArena.CRandomCellBox)(x)).DisplayName(), ((cfg.PVPArena.CRandomCellBox)(x)).Id));
					goto IL_0057;
				case 2:
					{
						return ((IEnumerable<cfg.PVPArena.CRandomCellBox>)(list)).Select((Func<cfg.PVPArena.CRandomCellBox, ValueDropdownItem>)(func));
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

		public CRandomCellBox GetOrDefault(int key)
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

		public CRandomCellBox Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CRandomCellBox>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.PVPArena.CRandomCellBox)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CRandomCellBox>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.PVPArena.CRandomCellBox)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
