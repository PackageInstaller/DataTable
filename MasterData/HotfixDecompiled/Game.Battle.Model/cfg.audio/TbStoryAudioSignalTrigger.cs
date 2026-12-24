namespace cfg.audio
{
	public class TbStoryAudioSignalTrigger : TableBase<CStoryAudioSignalTrigger>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CStoryAudioSignalTrigger, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CStoryAudioSignalTrigger x)
			{
				return new ValueDropdownItem(((CStoryAudioSignalTrigger)(x)).StoryID + " " + ((CStoryAudioSignalTrigger)(x)).DisplayName(), ((CStoryAudioSignalTrigger)(x)).StoryID);
			}
		}

		private readonly Dictionary<int, CStoryAudioSignalTrigger> _dataMap;

		private readonly List<CStoryAudioSignalTrigger> _dataList;

		public override string NameSpace => "audio";

		public Dictionary<int, CStoryAudioSignalTrigger> DataMap => _dataMap;

		public List<CStoryAudioSignalTrigger> DataList => _dataList;

		public CStoryAudioSignalTrigger this[int key] => _dataMap[key];

		public TbStoryAudioSignalTrigger(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1728_default;
			__obf_state_1728_0:
				{
					CStoryAudioSignalTrigger cStoryAudioSignalTrigger = CStoryAudioSignalTrigger.DeserializeCStoryAudioSignalTrigger((ByteBuf)(_buf));
					_dataList.Add(cStoryAudioSignalTrigger);
					_dataMap.Add(((CStoryAudioSignalTrigger)(cStoryAudioSignalTrigger)).StoryID, cStoryAudioSignalTrigger);
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0072;
				}
			__obf_state_1728_default:
				base..ctor();
				_dataMap = new Dictionary<int, CStoryAudioSignalTrigger>();
				_dataList = new List<CStoryAudioSignalTrigger>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0072;
			__obf_state_1728_1:
				{
					if (num2 > 0)
					{
						goto __obf_state_1728_0;
					}
					return;
				}
			IL_0072:
				goto __obf_state_1728_1;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			CStoryAudioSignalTrigger cStoryAudioSignalTrigger = default;
			int num2 = default;
						goto __obf_state_1729_default;
			__obf_state_1729_3:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				cStoryAudioSignalTrigger = CStoryAudioSignalTrigger.DeserializeCStoryAudioSignalTrigger((ByteBuf)(_buf));
				if (!((TableBase<CStoryAudioSignalTrigger>)(this)).AddItem((CStoryAudioSignalTrigger)(cStoryAudioSignalTrigger)))
				{
					goto __obf_state_1729_4;
				}
				goto IL_0069;
			__obf_state_1729_1:
				num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_00a0;
			__obf_state_1729_4:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((CStoryAudioSignalTrigger)(_dataMap[((CStoryAudioSignalTrigger)(cStoryAudioSignalTrigger)).StoryID])).ReDeserialize((ByteBuf)(_buf));
				goto IL_0069;
			__obf_state_1729_default:
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_00a0;
			__obf_state_1729_0:
				{
					if (num2 <= 0)
					{
						return;
					}
					goto __obf_state_1729_3;
				}
			IL_0069:
				goto __obf_state_1729_1;
			IL_00a0:
				goto __obf_state_1729_0;


		}

		public override bool AddItem(CStoryAudioSignalTrigger item)
		{
			int num = ((item == null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = (_dataMap.TryAdd(((CStoryAudioSignalTrigger)(item)).StoryID, item) ? 3 : 0);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(CStoryAudioSignalTrigger item)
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
					_dataMap.Remove(((CStoryAudioSignalTrigger)(item)).StoryID);
					return (byte)(1) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			List<CStoryAudioSignalTrigger> list = default;
			Func<CStoryAudioSignalTrigger, ValueDropdownItem> func = default;
			while (true)
			{
				List<CStoryAudioSignalTrigger> list2;
				Func<CStoryAudioSignalTrigger, ValueDropdownItem> func2;
				switch (num)
				{
				case 1:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CStoryAudioSignalTrigger x) => new ValueDropdownItem(((CStoryAudioSignalTrigger)(x)).StoryID + " " + ((CStoryAudioSignalTrigger)(x)).DisplayName(), ((CStoryAudioSignalTrigger)(x)).StoryID));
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
						return ((IEnumerable<CStoryAudioSignalTrigger>)(list)).Select((Func<CStoryAudioSignalTrigger, ValueDropdownItem>)(func));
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

		public CStoryAudioSignalTrigger GetOrDefault(int key)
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

		public CStoryAudioSignalTrigger Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CStoryAudioSignalTrigger>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CStoryAudioSignalTrigger)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CStoryAudioSignalTrigger>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CStoryAudioSignalTrigger)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
