namespace cfg.story
{
	public class TbStorySkip : TableBase<CStorySkip>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CStorySkip, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CStorySkip x)
			{
				return new ValueDropdownItem(((CStorySkip)(x)).StoryId + " " + ((CStorySkip)(x)).DisplayName(), ((CStorySkip)(x)).StoryId);
			}
		}

		private readonly Dictionary<int, CStorySkip> _dataMap;

		private readonly List<CStorySkip> _dataList;

		public override string NameSpace => "story";

		public Dictionary<int, CStorySkip> DataMap => _dataMap;

		public List<CStorySkip> DataList => _dataList;

		public CStorySkip this[int key] => _dataMap[key];

		public TbStorySkip(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1810_default;
			__obf_state_1810_0:
				{
					CStorySkip cStorySkip = CStorySkip.DeserializeCStorySkip((ByteBuf)(_buf));
					_dataList.Add(cStorySkip);
					_dataMap.Add(((CStorySkip)(cStorySkip)).StoryId, cStorySkip);
					num2 -= 1;
					goto IL_001a;
				}
			__obf_state_1810_1:
				if (num2 <= 0)
				{
					return;
				}
				goto __obf_state_1810_0;
			__obf_state_1810_default:
				{
					base..ctor();
					_dataMap = new Dictionary<int, CStorySkip>();
					_dataList = new List<CStorySkip>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_001a;
				}
			IL_001a:
				goto __obf_state_1810_1;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 0;
			int num3 = default;
			CStorySkip cStorySkip = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cStorySkip = CStorySkip.DeserializeCStorySkip((ByteBuf)(_buf));
					if (!((TableBase<CStorySkip>)(this)).AddItem((CStorySkip)(cStorySkip)))
					{
						num = 2;
						continue;
					}
					goto IL_00ce;
				default:
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 4:
					if (num2 > 0)
					{
						num = 3;
						continue;
					}
					return;
				case 2:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((CStorySkip)(_dataMap[((CStorySkip)(cStorySkip)).StoryId])).ReDeserialize((ByteBuf)(_buf));
					goto IL_00ce;
				case 1:
					{
						num2 = ExprUtility.Subtract((num2), (1));
						break;
					}
					IL_00ce:
					num = 1;
					continue;
				}
				num = 4;
			}
		}

		public override bool AddItem(CStorySkip item)
		{
			int num = ((item == null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 1:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((!_dataMap.TryAdd(((CStorySkip)(item)).StoryId, item)) ? 2 : 1);
					break;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CStorySkip item)
		{
			int num = ((item == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 1:
					_dataMap.Remove(((CStorySkip)(item)).StoryId);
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
			int num = 0;
			List<CStorySkip> list = default;
			Func<CStorySkip, ValueDropdownItem> func = default;
			while (true)
			{
				List<CStorySkip> list2;
				Func<CStorySkip, ValueDropdownItem> func2;
				switch (num)
				{
				case 2:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CStorySkip x) => new ValueDropdownItem(((CStorySkip)(x)).StoryId + " " + ((CStorySkip)(x)).DisplayName(), ((CStorySkip)(x)).StoryId));
					goto IL_0057;
				default:
					list2 = _dataList;
					func2 = <>c.<>9__8_0;
					if (func2 == null)
					{
						func = func2;
						list = list2;
						num = 2;
						break;
					}
					goto IL_0057;
				case 1:
					{
						return ((IEnumerable<CStorySkip>)(list)).Select((Func<CStorySkip, ValueDropdownItem>)(func));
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

		public CStorySkip GetOrDefault(int key)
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

		public CStorySkip Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CStorySkip>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CStorySkip)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CStorySkip>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CStorySkip)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
