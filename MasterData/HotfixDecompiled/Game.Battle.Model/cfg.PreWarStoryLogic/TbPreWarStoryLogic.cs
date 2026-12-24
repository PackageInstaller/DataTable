namespace cfg.PreWarStoryLogic
{
	public class TbPreWarStoryLogic : TableBase<CPreWarStoryLogic>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CPreWarStoryLogic, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CPreWarStoryLogic x)
			{
				return new ValueDropdownItem(((CPreWarStoryLogic)(x)).DungeonID + " " + ((CPreWarStoryLogic)(x)).DisplayName(), ((CPreWarStoryLogic)(x)).DungeonID);
			}
		}

		private readonly Dictionary<int, CPreWarStoryLogic> _dataMap;

		private readonly List<CPreWarStoryLogic> _dataList;

		public override string NameSpace => "PreWarStoryLogic";

		public Dictionary<int, CPreWarStoryLogic> DataMap => _dataMap;

		public List<CPreWarStoryLogic> DataList => _dataList;

		public CPreWarStoryLogic this[int key] => _dataMap[key];

		public TbPreWarStoryLogic(ByteBuf _buf)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					CPreWarStoryLogic cPreWarStoryLogic = CPreWarStoryLogic.DeserializeCPreWarStoryLogic((ByteBuf)(_buf));
					_dataList.Add(cPreWarStoryLogic);
					_dataMap.Add(((CPreWarStoryLogic)(cPreWarStoryLogic)).DungeonID, cPreWarStoryLogic);
					num2 -= 1;
					break;
				}
				case 0:
					if (num2 <= 0)
					{
						return;
					}
					num = 1;
					continue;
				default:
					base..ctor();
					_dataMap = new Dictionary<int, CPreWarStoryLogic>();
					_dataList = new List<CPreWarStoryLogic>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				}
				num = 0;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			CPreWarStoryLogic cPreWarStoryLogic = default;
			int num2 = default;
						goto __obf_state_1577_default;
			__obf_state_1577_0:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				cPreWarStoryLogic = CPreWarStoryLogic.DeserializeCPreWarStoryLogic((ByteBuf)(_buf));
				if (!((TableBase<CPreWarStoryLogic>)(this)).AddItem((CPreWarStoryLogic)(cPreWarStoryLogic)))
				{
					goto __obf_state_1577_4;
				}
				goto IL_006e;
			__obf_state_1577_1:
				if (num2 <= ExprUtility.Multiply((-1691519837), (0)))
				{
					return;
				}
				goto __obf_state_1577_0;
			__obf_state_1577_2:
				num2 -= 1;
				goto IL_0086;
			__obf_state_1577_4:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((CPreWarStoryLogic)(_dataMap[((CPreWarStoryLogic)(cPreWarStoryLogic)).DungeonID])).ReDeserialize((ByteBuf)(_buf));
				goto IL_006e;
			__obf_state_1577_default:
				{
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0086;
				}
			IL_0086:
				goto __obf_state_1577_1;
			IL_006e:
				goto __obf_state_1577_2;


		}

		public override bool AddItem(CPreWarStoryLogic item)
		{
			int num = ((item == null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 3:
					num = (_dataMap.TryAdd(((CPreWarStoryLogic)(item)).DungeonID, item) ? 0 : 1);
					break;
				case 0:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(CPreWarStoryLogic item)
		{
			int num = ((item == null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = (_dataList.Remove(item) ? 3 : 0);
					break;
				case 3:
					_dataMap.Remove(((CPreWarStoryLogic)(item)).DungeonID);
					return (byte)(1) != 0;
				case 0:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			Func<CPreWarStoryLogic, ValueDropdownItem> func = default;
			List<CPreWarStoryLogic> list = default;
			while (true)
			{
				List<CPreWarStoryLogic> list2;
				Func<CPreWarStoryLogic, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CPreWarStoryLogic x) => new ValueDropdownItem(((CPreWarStoryLogic)(x)).DungeonID + " " + ((CPreWarStoryLogic)(x)).DisplayName(), ((CPreWarStoryLogic)(x)).DungeonID));
					goto IL_0057;
				case 2:
					{
						return ((IEnumerable<CPreWarStoryLogic>)(list)).Select((Func<CPreWarStoryLogic, ValueDropdownItem>)(func));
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

		public CPreWarStoryLogic GetOrDefault(int key)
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

		public CPreWarStoryLogic Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CPreWarStoryLogic>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CPreWarStoryLogic)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CPreWarStoryLogic>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CPreWarStoryLogic)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
