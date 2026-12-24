namespace cfg.GloryMemory
{
	public class TbGloryMemoryStory : TableBase<CGloryMemoryStory>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CGloryMemoryStory, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CGloryMemoryStory x)
			{
				return new ValueDropdownItem(((cfg.GloryMemory.CGloryMemoryStory)(x)).ChapterID + " " + ((cfg.GloryMemory.CGloryMemoryStory)(x)).DisplayName(), ((cfg.GloryMemory.CGloryMemoryStory)(x)).ChapterID);
			}
		}

		private readonly Dictionary<int, CGloryMemoryStory> _dataMap;

		private readonly List<CGloryMemoryStory> _dataList;

		public override string NameSpace => "GloryMemory";

		public Dictionary<int, CGloryMemoryStory> DataMap => _dataMap;

		public List<CGloryMemoryStory> DataList => _dataList;

		public CGloryMemoryStory this[int key] => _dataMap[key];

		public TbGloryMemoryStory(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1630_default;
			__obf_state_1630_default:
				base..ctor();
				_dataMap = new Dictionary<int, CGloryMemoryStory>();
				_dataList = new List<CGloryMemoryStory>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0054;
			__obf_state_1630_2:
				if (num2 > 0)
				{
					goto __obf_state_1630_0;
				}
				return;
			__obf_state_1630_0:
				{
					CGloryMemoryStory cGloryMemoryStory = cfg.GloryMemory.CGloryMemoryStory.DeserializeCGloryMemoryStory((ByteBuf)(_buf));
					_dataList.Add(cGloryMemoryStory);
					_dataMap.Add(((cfg.GloryMemory.CGloryMemoryStory)(cGloryMemoryStory)).ChapterID, cGloryMemoryStory);
					num2 -= 1;
					goto IL_0054;
				}
			IL_0054:
				goto __obf_state_1630_2;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
			CGloryMemoryStory cGloryMemoryStory = default;
						goto __obf_state_1631_default;
			__obf_state_1631_default:
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_00c6;
			__obf_state_1631_4:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((cfg.GloryMemory.CGloryMemoryStory)(_dataMap[((cfg.GloryMemory.CGloryMemoryStory)(cGloryMemoryStory)).ChapterID])).ReDeserialize((ByteBuf)(_buf));
				goto IL_00d1;
			__obf_state_1631_3:
				num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_00c6;
			__obf_state_1631_1:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				cGloryMemoryStory = cfg.GloryMemory.CGloryMemoryStory.DeserializeCGloryMemoryStory((ByteBuf)(_buf));
				if (!((TableBase<cfg.GloryMemory.CGloryMemoryStory>)(this)).AddItem((cfg.GloryMemory.CGloryMemoryStory)(cGloryMemoryStory)))
				{
					goto __obf_state_1631_4;
				}
				goto IL_00d1;
			__obf_state_1631_0:
				{
					if (num2 > 0)
					{
						goto __obf_state_1631_1;
					}
					return;
				}
			IL_00c6:
				goto __obf_state_1631_0;
			IL_00d1:
				goto __obf_state_1631_3;


		}

		public override bool AddItem(CGloryMemoryStory item)
		{
			int num = ((item == null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 1:
					_dataList.Add(item);
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((!_dataMap.TryAdd(((cfg.GloryMemory.CGloryMemoryStory)(item)).ChapterID, item)) ? 2 : 1);
					break;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CGloryMemoryStory item)
		{
			int num = ((item != null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 2:
					_dataMap.Remove(((cfg.GloryMemory.CGloryMemoryStory)(item)).ChapterID);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = (_dataList.Remove(item) ? 2 : 1);
					break;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			Func<CGloryMemoryStory, ValueDropdownItem> func = default;
			List<CGloryMemoryStory> list = default;
			while (true)
			{
				List<CGloryMemoryStory> list2;
				Func<CGloryMemoryStory, ValueDropdownItem> func2;
				switch (num)
				{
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
				case 2:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CGloryMemoryStory x) => new ValueDropdownItem(((cfg.GloryMemory.CGloryMemoryStory)(x)).ChapterID + " " + ((cfg.GloryMemory.CGloryMemoryStory)(x)).DisplayName(), ((cfg.GloryMemory.CGloryMemoryStory)(x)).ChapterID));
					goto IL_0057;
				case 1:
					{
						return ((IEnumerable<cfg.GloryMemory.CGloryMemoryStory>)(list)).Select((Func<cfg.GloryMemory.CGloryMemoryStory, ValueDropdownItem>)(func));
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

		public CGloryMemoryStory GetOrDefault(int key)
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

		public CGloryMemoryStory Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CGloryMemoryStory>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.GloryMemory.CGloryMemoryStory)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CGloryMemoryStory>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.GloryMemory.CGloryMemoryStory)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
