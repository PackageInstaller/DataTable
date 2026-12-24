namespace cfg.scene
{
	public class TbStoryScene : TableBase<StoryScene>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<StoryScene, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(StoryScene x)
			{
				return new ValueDropdownItem(((CBasesScene)(x)).Id + " " + ((StoryScene)(x)).DisplayName(), ((CBasesScene)(x)).Id);
			}
		}

		private readonly Dictionary<int, StoryScene> _dataMap;

		private readonly List<StoryScene> _dataList;

		public override string NameSpace => "scene";

		public Dictionary<int, StoryScene> DataMap => _dataMap;

		public List<StoryScene> DataList => _dataList;

		public StoryScene this[int key] => _dataMap[key];

		public TbStoryScene(ByteBuf _buf)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					StoryScene storyScene = StoryScene.DeserializeStoryScene((ByteBuf)(_buf));
					_dataList.Add(storyScene);
					_dataMap.Add(((CBasesScene)(storyScene)).Id, storyScene);
					num2 -= 1;
					break;
				}
				case 2:
					if (num2 > 0)
					{
						num = 0;
						continue;
					}
					return;
				default:
					base..ctor();
					_dataMap = new Dictionary<int, StoryScene>();
					_dataList = new List<StoryScene>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				}
				num = 2;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 0;
			int num3 = default;
			StoryScene storyScene = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					storyScene = StoryScene.DeserializeStoryScene((ByteBuf)(_buf));
					if (!((TableBase<StoryScene>)(this)).AddItem((StoryScene)(storyScene)))
					{
						num = 1;
						continue;
					}
					break;
				case 2:
					num2 -= 1;
					goto IL_0094;
				case 1:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((StoryScene)(_dataMap[((CBasesScene)(storyScene)).Id])).ReDeserialize((ByteBuf)(_buf));
					break;
				default:
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0094;
				case 4:
					{
						if (num2 > 0)
						{
							num = 3;
							continue;
						}
						return;
					}
					IL_0094:
					num = 4;
					continue;
				}
				num = 2;
			}
		}

		public override bool AddItem(StoryScene item)
		{
			int num = ((item == null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 3:
					_dataList.Add(item);
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = (_dataMap.TryAdd(((CBasesScene)(item)).Id, item) ? 3 : 1);
					break;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(StoryScene item)
		{
			int num = ((item == null) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((!_dataList.Remove(item)) ? 3 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					_dataMap.Remove(((CBasesScene)(item)).Id);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			List<StoryScene> list = default;
			Func<StoryScene, ValueDropdownItem> func = default;
			while (true)
			{
				List<StoryScene> list2;
				Func<StoryScene, ValueDropdownItem> func2;
				switch (num)
				{
				case 1:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (StoryScene x) => new ValueDropdownItem(((CBasesScene)(x)).Id + " " + ((StoryScene)(x)).DisplayName(), ((CBasesScene)(x)).Id));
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
						return ((IEnumerable<StoryScene>)(list)).Select((Func<StoryScene, ValueDropdownItem>)(func));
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

		public StoryScene GetOrDefault(int key)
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

		public StoryScene Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<StoryScene>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CBasesScene)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<StoryScene>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CBasesScene)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
