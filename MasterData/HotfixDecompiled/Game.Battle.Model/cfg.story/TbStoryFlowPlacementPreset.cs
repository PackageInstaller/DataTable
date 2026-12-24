namespace cfg.story
{
	public class TbStoryFlowPlacementPreset : TableBase<StoryFlowPlacementPreset>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<StoryFlowPlacementPreset, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(StoryFlowPlacementPreset x)
			{
				return new ValueDropdownItem(((StoryFlowPlacementPreset)(x)).ID + " " + ((StoryFlowPlacementPreset)(x)).DisplayName(), ((StoryFlowPlacementPreset)(x)).ID);
			}
		}

		private readonly Dictionary<int, StoryFlowPlacementPreset> _dataMap;

		private readonly List<StoryFlowPlacementPreset> _dataList;

		public override string NameSpace => "story";

		public Dictionary<int, StoryFlowPlacementPreset> DataMap => _dataMap;

		public List<StoryFlowPlacementPreset> DataList => _dataList;

		public StoryFlowPlacementPreset this[int key] => _dataMap[key];

		public TbStoryFlowPlacementPreset(ByteBuf _buf)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (num2 <= 0)
					{
						return;
					}
					num = 1;
					continue;
				default:
					base..ctor();
					_dataMap = new Dictionary<int, StoryFlowPlacementPreset>();
					_dataList = new List<StoryFlowPlacementPreset>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 1:
				{
					StoryFlowPlacementPreset storyFlowPlacementPreset = StoryFlowPlacementPreset.DeserializeStoryFlowPlacementPreset((ByteBuf)(_buf));
					_dataList.Add(storyFlowPlacementPreset);
					_dataMap.Add(((StoryFlowPlacementPreset)(storyFlowPlacementPreset)).ID, storyFlowPlacementPreset);
					num2 -= 1;
					break;
				}
				}
				num = 0;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
			StoryFlowPlacementPreset storyFlowPlacementPreset = default;
						goto __obf_state_1808_default;
			__obf_state_1808_1:
				num2 -= 1;
				goto IL_008b;
			__obf_state_1808_default:
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_008b;
			__obf_state_1808_2:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				storyFlowPlacementPreset = StoryFlowPlacementPreset.DeserializeStoryFlowPlacementPreset((ByteBuf)(_buf));
				if (!((TableBase<StoryFlowPlacementPreset>)(this)).AddItem((StoryFlowPlacementPreset)(storyFlowPlacementPreset)))
				{
					goto __obf_state_1808_0;
				}
				goto IL_0078;
			__obf_state_1808_0:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((StoryFlowPlacementPreset)(_dataMap[((StoryFlowPlacementPreset)(storyFlowPlacementPreset)).ID])).ReDeserialize((ByteBuf)(_buf));
				goto IL_0078;
			__obf_state_1808_3:
				{
					if (num2 > ExprUtility.Multiply((-1691519837), (0)))
					{
						goto __obf_state_1808_2;
					}
					return;
				}
			IL_008b:
				goto __obf_state_1808_3;
			IL_0078:
				goto __obf_state_1808_1;


		}

		public override bool AddItem(StoryFlowPlacementPreset item)
		{
			int num = ((item != null) ? 2 : 1);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 2:
					num = (_dataMap.TryAdd(((StoryFlowPlacementPreset)(item)).ID, item) ? 3 : 0);
					break;
				case 0:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(StoryFlowPlacementPreset item)
		{
			int num = ((item != null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 1:
					_dataMap.Remove(((StoryFlowPlacementPreset)(item)).ID);
					return (byte)(1) != 0;
				case 2:
					num = (_dataList.Remove(item) ? 1 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			Func<StoryFlowPlacementPreset, ValueDropdownItem> func = default;
			List<StoryFlowPlacementPreset> list = default;
			while (true)
			{
				List<StoryFlowPlacementPreset> list2;
				Func<StoryFlowPlacementPreset, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (StoryFlowPlacementPreset x) => new ValueDropdownItem(((StoryFlowPlacementPreset)(x)).ID + " " + ((StoryFlowPlacementPreset)(x)).DisplayName(), ((StoryFlowPlacementPreset)(x)).ID));
					goto IL_0057;
				case 2:
					{
						return ((IEnumerable<StoryFlowPlacementPreset>)(list)).Select((Func<StoryFlowPlacementPreset, ValueDropdownItem>)(func));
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

		public StoryFlowPlacementPreset GetOrDefault(int key)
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

		public StoryFlowPlacementPreset Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<StoryFlowPlacementPreset>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((StoryFlowPlacementPreset)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<StoryFlowPlacementPreset>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((StoryFlowPlacementPreset)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
