namespace cfg.story
{
	public class TbBubbleDialogue : TableBase<BubbleDialogue>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<BubbleDialogue, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(BubbleDialogue x)
			{
				return new ValueDropdownItem(((BubbleDialogue)(x)).ID + " " + ((BubbleDialogue)(x)).DisplayName(), ((BubbleDialogue)(x)).ID);
			}
		}

		private readonly Dictionary<int, BubbleDialogue> _dataMap;

		private readonly List<BubbleDialogue> _dataList;

		public override string NameSpace => "story";

		public Dictionary<int, BubbleDialogue> DataMap => _dataMap;

		public List<BubbleDialogue> DataList => _dataList;

		public BubbleDialogue this[int key] => _dataMap[key];

		public TbBubbleDialogue(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1781_default;
			__obf_state_1781_0:
				if (num2 > 0)
				{
					goto __obf_state_1781_2;
				}
				return;
			__obf_state_1781_default:
				base..ctor();
				_dataMap = new Dictionary<int, BubbleDialogue>();
				_dataList = new List<BubbleDialogue>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_002a;
			__obf_state_1781_2:
				{
					BubbleDialogue bubbleDialogue = BubbleDialogue.DeserializeBubbleDialogue((ByteBuf)(_buf));
					_dataList.Add(bubbleDialogue);
					_dataMap.Add(((BubbleDialogue)(bubbleDialogue)).ID, bubbleDialogue);
					num2 = ExprUtility.Subtract((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_002a;
				}
			IL_002a:
				goto __obf_state_1781_0;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 4;
			int num3 = default;
			BubbleDialogue bubbleDialogue = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((BubbleDialogue)(_dataMap[((BubbleDialogue)(bubbleDialogue)).ID])).ReDeserialize((ByteBuf)(_buf));
					goto IL_009f;
				case 3:
					num2 -= 1;
					break;
				case 2:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					bubbleDialogue = BubbleDialogue.DeserializeBubbleDialogue((ByteBuf)(_buf));
					if (!((TableBase<BubbleDialogue>)(this)).AddItem((BubbleDialogue)(bubbleDialogue)))
					{
						num = 1;
						continue;
					}
					goto IL_009f;
				default:
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 0:
					{
						if (num2 <= 0)
						{
							return;
						}
						num = 2;
						continue;
					}
					IL_009f:
					num = 3;
					continue;
				}
				num = 0;
			}
		}

		public override bool AddItem(BubbleDialogue item)
		{
			int num = ((item != null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
					num = (_dataMap.TryAdd(((BubbleDialogue)(item)).ID, item) ? 0 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(BubbleDialogue item)
		{
			int num = ((item == null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					_dataMap.Remove(((BubbleDialogue)(item)).ID);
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
			int num = 2;
			Func<BubbleDialogue, ValueDropdownItem> func = default;
			List<BubbleDialogue> list = default;
			while (true)
			{
				List<BubbleDialogue> list2;
				Func<BubbleDialogue, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (BubbleDialogue x) => new ValueDropdownItem(((BubbleDialogue)(x)).ID + " " + ((BubbleDialogue)(x)).DisplayName(), ((BubbleDialogue)(x)).ID));
					goto IL_0057;
				case 0:
					{
						return ((IEnumerable<BubbleDialogue>)(list)).Select((Func<BubbleDialogue, ValueDropdownItem>)(func));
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

		public BubbleDialogue GetOrDefault(int key)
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

		public BubbleDialogue Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<BubbleDialogue>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((BubbleDialogue)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<BubbleDialogue>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((BubbleDialogue)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
