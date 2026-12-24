namespace cfg.story
{
	public class TbOptionRandomPool : TableBase<RandomOptionData>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<RandomOptionData, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(RandomOptionData x)
			{
				return new ValueDropdownItem(((cfg.story.RandomOptionData)(x)).Id + " " + ((cfg.story.RandomOptionData)(x)).DisplayName(), ((cfg.story.RandomOptionData)(x)).Id);
			}
		}

		private readonly Dictionary<int, RandomOptionData> _dataMap;

		private readonly List<RandomOptionData> _dataList;

		public override string NameSpace => "story";

		public Dictionary<int, RandomOptionData> DataMap => _dataMap;

		public List<RandomOptionData> DataList => _dataList;

		public RandomOptionData this[int key] => _dataMap[key];

		public TbOptionRandomPool(ByteBuf _buf)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (num2 <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 2;
					continue;
				case 2:
				{
					RandomOptionData randomOptionData = cfg.story.RandomOptionData.DeserializeRandomOptionData((ByteBuf)(_buf));
					_dataList.Add(randomOptionData);
					_dataMap.Add(((cfg.story.RandomOptionData)(randomOptionData)).Id, randomOptionData);
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				}
				default:
					base..ctor();
					_dataMap = new Dictionary<int, RandomOptionData>();
					_dataList = new List<RandomOptionData>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				}
				num = 0;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
			RandomOptionData randomOptionData = default;
						goto __obf_state_1807_default;
			__obf_state_1807_3:
				num2 = ExprUtility.Subtract((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
				goto IL_0044;
			__obf_state_1807_1:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				randomOptionData = cfg.story.RandomOptionData.DeserializeRandomOptionData((ByteBuf)(_buf));
				if (!((TableBase<cfg.story.RandomOptionData>)(this)).AddItem((cfg.story.RandomOptionData)(randomOptionData)))
				{
					goto __obf_state_1807_4;
				}
				goto IL_00c1;
			__obf_state_1807_default:
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0044;
			__obf_state_1807_4:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((cfg.story.RandomOptionData)(_dataMap[((cfg.story.RandomOptionData)(randomOptionData)).Id])).ReDeserialize((ByteBuf)(_buf));
				goto IL_00c1;
			__obf_state_1807_2:
				{
					if (num2 <= 0)
					{
						return;
					}
					goto __obf_state_1807_1;
				}
			IL_0044:
				goto __obf_state_1807_2;
			IL_00c1:
				goto __obf_state_1807_3;


		}

		public override bool AddItem(RandomOptionData item)
		{
			int num = ((item != null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 2:
					num = ((!_dataMap.TryAdd(((cfg.story.RandomOptionData)(item)).Id, item)) ? 3 : 1);
					break;
				case 1:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(RandomOptionData item)
		{
			int num = ((item == null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 2:
					_dataMap.Remove(((cfg.story.RandomOptionData)(item)).Id);
					return (byte)(1) != 0;
				case 0:
					num = ((!_dataList.Remove(item)) ? 1 : 2);
					break;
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
			List<RandomOptionData> list = default;
			Func<RandomOptionData, ValueDropdownItem> func = default;
			while (true)
			{
				List<RandomOptionData> list2;
				Func<RandomOptionData, ValueDropdownItem> func2;
				switch (num)
				{
				case 1:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (RandomOptionData x) => new ValueDropdownItem(((cfg.story.RandomOptionData)(x)).Id + " " + ((cfg.story.RandomOptionData)(x)).DisplayName(), ((cfg.story.RandomOptionData)(x)).Id));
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
						return ((IEnumerable<cfg.story.RandomOptionData>)(list)).Select((Func<cfg.story.RandomOptionData, ValueDropdownItem>)(func));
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

		public RandomOptionData GetOrDefault(int key)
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

		public RandomOptionData Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<RandomOptionData>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.story.RandomOptionData)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<RandomOptionData>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.story.RandomOptionData)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
