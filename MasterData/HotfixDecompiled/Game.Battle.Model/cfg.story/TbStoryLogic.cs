namespace cfg.story
{
	public class TbStoryLogic : TableBase<CTbStoryLogic>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CTbStoryLogic, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CTbStoryLogic x)
			{
				return new ValueDropdownItem(((cfg.story.CTbStoryLogic)(x)).LogicID + " " + ((cfg.story.CTbStoryLogic)(x)).DisplayName(), ((cfg.story.CTbStoryLogic)(x)).LogicID);
			}
		}

		private readonly Dictionary<int, CTbStoryLogic> _dataMap;

		private readonly List<CTbStoryLogic> _dataList;

		public override string NameSpace => "story";

		public Dictionary<int, CTbStoryLogic> DataMap => _dataMap;

		public List<CTbStoryLogic> DataList => _dataList;

		public CTbStoryLogic this[int key] => _dataMap[key];

		public TbStoryLogic(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1809_default;
			__obf_state_1809_default:
				base..ctor();
				_dataMap = new Dictionary<int, CTbStoryLogic>();
				_dataList = new List<CTbStoryLogic>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_004c;
			__obf_state_1809_2:
				if (num2 <= ExprUtility.Multiply((-1691519837), (0)))
				{
					return;
				}
				goto __obf_state_1809_1;
			__obf_state_1809_1:
				{
					CTbStoryLogic cTbStoryLogic = cfg.story.CTbStoryLogic.DeserializeCTbStoryLogic((ByteBuf)(_buf));
					_dataList.Add(cTbStoryLogic);
					_dataMap.Add(((cfg.story.CTbStoryLogic)(cTbStoryLogic)).LogicID, cTbStoryLogic);
					num2 -= 1;
					goto IL_004c;
				}
			IL_004c:
				goto __obf_state_1809_2;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 3;
			int num3 = default;
			CTbStoryLogic cTbStoryLogic = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((cfg.story.CTbStoryLogic)(_dataMap[((cfg.story.CTbStoryLogic)(cTbStoryLogic)).LogicID])).ReDeserialize((ByteBuf)(_buf));
					goto IL_00b0;
				case 0:
					if (num2 <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 4;
					continue;
				case 4:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cTbStoryLogic = cfg.story.CTbStoryLogic.DeserializeCTbStoryLogic((ByteBuf)(_buf));
					if (!((TableBase<cfg.story.CTbStoryLogic>)(this)).AddItem((cfg.story.CTbStoryLogic)(cTbStoryLogic)))
					{
						num = 2;
						continue;
					}
					goto IL_00b0;
				default:
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 1:
					{
						num2 = ExprUtility.Subtract((num2), (1));
						break;
					}
					IL_00b0:
					num = 1;
					continue;
				}
				num = 0;
			}
		}

		public override bool AddItem(CTbStoryLogic item)
		{
			int num = ((item != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((!_dataMap.TryAdd(((cfg.story.CTbStoryLogic)(item)).LogicID, item)) ? 1 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CTbStoryLogic item)
		{
			int num = ((item == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					_dataMap.Remove(((cfg.story.CTbStoryLogic)(item)).LogicID);
					return (byte)(1) != 0;
				case 3:
					num = (_dataList.Remove(item) ? 1 : 2);
					break;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			List<CTbStoryLogic> list = default;
			Func<CTbStoryLogic, ValueDropdownItem> func = default;
			while (true)
			{
				List<CTbStoryLogic> list2;
				Func<CTbStoryLogic, ValueDropdownItem> func2;
				switch (num)
				{
				case 0:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CTbStoryLogic x) => new ValueDropdownItem(((cfg.story.CTbStoryLogic)(x)).LogicID + " " + ((cfg.story.CTbStoryLogic)(x)).DisplayName(), ((cfg.story.CTbStoryLogic)(x)).LogicID));
					goto IL_0057;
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
				case 1:
					{
						return ((IEnumerable<cfg.story.CTbStoryLogic>)(list)).Select((Func<cfg.story.CTbStoryLogic, ValueDropdownItem>)(func));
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

		public CTbStoryLogic GetOrDefault(int key)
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

		public CTbStoryLogic Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CTbStoryLogic>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.story.CTbStoryLogic)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CTbStoryLogic>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.story.CTbStoryLogic)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
