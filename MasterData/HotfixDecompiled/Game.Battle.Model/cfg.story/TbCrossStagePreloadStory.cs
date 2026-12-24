namespace cfg.story
{
	public class TbCrossStagePreloadStory : TableBase<CrossStagePreloadStory>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CrossStagePreloadStory, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CrossStagePreloadStory x)
			{
				return new ValueDropdownItem(((CrossStagePreloadStory)(x)).PreloadTriggerId + " " + ((CrossStagePreloadStory)(x)).DisplayName(), ((CrossStagePreloadStory)(x)).PreloadTriggerId);
			}
		}

		private readonly Dictionary<int, CrossStagePreloadStory> _dataMap;

		private readonly List<CrossStagePreloadStory> _dataList;

		public override string NameSpace => "story";

		public Dictionary<int, CrossStagePreloadStory> DataMap => _dataMap;

		public List<CrossStagePreloadStory> DataList => _dataList;

		public CrossStagePreloadStory this[int key] => _dataMap[key];

		public TbCrossStagePreloadStory(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1803_default;
			__obf_state_1803_default:
				base..ctor();
				_dataMap = new Dictionary<int, CrossStagePreloadStory>();
				_dataList = new List<CrossStagePreloadStory>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_004c;
			__obf_state_1803_2:
				if (num2 > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_1803_0;
				}
				return;
			__obf_state_1803_0:
				{
					CrossStagePreloadStory crossStagePreloadStory = CrossStagePreloadStory.DeserializeCrossStagePreloadStory((ByteBuf)(_buf));
					_dataList.Add(crossStagePreloadStory);
					_dataMap.Add(((CrossStagePreloadStory)(crossStagePreloadStory)).PreloadTriggerId, crossStagePreloadStory);
					num2 -= 1;
					goto IL_004c;
				}
			IL_004c:
				goto __obf_state_1803_2;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 0;
			int num3 = default;
			int num2 = default;
			CrossStagePreloadStory crossStagePreloadStory = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (num3 <= 0)
					{
						return;
					}
					num = 4;
					continue;
				case 3:
					num3 -= 1;
					break;
				case 4:
					num2 = ((ByteBuf)(_buf)).ReaderIndex;
					crossStagePreloadStory = CrossStagePreloadStory.DeserializeCrossStagePreloadStory((ByteBuf)(_buf));
					if (!((TableBase<CrossStagePreloadStory>)(this)).AddItem((CrossStagePreloadStory)(crossStagePreloadStory)))
					{
						num = 1;
						continue;
					}
					goto IL_008e;
				default:
					num3 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 1:
					{
						((ByteBuf)(_buf)).ReaderIndex = (num2);
						((CrossStagePreloadStory)(_dataMap[((CrossStagePreloadStory)(crossStagePreloadStory)).PreloadTriggerId])).ReDeserialize((ByteBuf)(_buf));
						goto IL_008e;
					}
					IL_008e:
					num = 3;
					continue;
				}
				num = 2;
			}
		}

		public override bool AddItem(CrossStagePreloadStory item)
		{
			int num = ((item != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 1:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					num = (_dataMap.TryAdd(((CrossStagePreloadStory)(item)).PreloadTriggerId, item) ? 1 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CrossStagePreloadStory item)
		{
			int num = ((item == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 1:
					_dataMap.Remove(((CrossStagePreloadStory)(item)).PreloadTriggerId);
					return (byte)(1) != 0;
				case 3:
					num = (_dataList.Remove(item) ? 1 : 2);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			List<CrossStagePreloadStory> list = default;
			Func<CrossStagePreloadStory, ValueDropdownItem> func = default;
			while (true)
			{
				List<CrossStagePreloadStory> list2;
				Func<CrossStagePreloadStory, ValueDropdownItem> func2;
				switch (num)
				{
				case 1:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CrossStagePreloadStory x) => new ValueDropdownItem(((CrossStagePreloadStory)(x)).PreloadTriggerId + " " + ((CrossStagePreloadStory)(x)).DisplayName(), ((CrossStagePreloadStory)(x)).PreloadTriggerId));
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
				case 2:
					{
						return ((IEnumerable<CrossStagePreloadStory>)(list)).Select((Func<CrossStagePreloadStory, ValueDropdownItem>)(func));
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

		public CrossStagePreloadStory GetOrDefault(int key)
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

		public CrossStagePreloadStory Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CrossStagePreloadStory>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CrossStagePreloadStory)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CrossStagePreloadStory>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CrossStagePreloadStory)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
