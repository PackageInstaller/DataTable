namespace cfg.story
{
	public class TbDialogueModelOffset : TableBase<DialogueModelOffset>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<DialogueModelOffset, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(DialogueModelOffset x)
			{
				return new ValueDropdownItem(((DialogueModelOffset)(x)).ID + " " + ((DialogueModelOffset)(x)).DisplayName(), ((DialogueModelOffset)(x)).ID);
			}
		}

		private readonly Dictionary<int, DialogueModelOffset> _dataMap;

		private readonly List<DialogueModelOffset> _dataList;

		public override string NameSpace => "story";

		public Dictionary<int, DialogueModelOffset> DataMap => _dataMap;

		public List<DialogueModelOffset> DataList => _dataList;

		public DialogueModelOffset this[int key] => _dataMap[key];

		public TbDialogueModelOffset(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1804_default;
			__obf_state_1804_0:
				{
					DialogueModelOffset dialogueModelOffset = DialogueModelOffset.DeserializeDialogueModelOffset((ByteBuf)(_buf));
					_dataList.Add(dialogueModelOffset);
					_dataMap.Add(((DialogueModelOffset)(dialogueModelOffset)).ID, dialogueModelOffset);
					num2 -= 1;
					goto IL_001a;
				}
			__obf_state_1804_1:
				if (num2 > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_1804_0;
				}
				return;
			__obf_state_1804_default:
				{
					base..ctor();
					_dataMap = new Dictionary<int, DialogueModelOffset>();
					_dataList = new List<DialogueModelOffset>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_001a;
				}
			IL_001a:
				goto __obf_state_1804_1;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 0;
			int num3 = default;
			DialogueModelOffset dialogueModelOffset = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((DialogueModelOffset)(_dataMap[((DialogueModelOffset)(dialogueModelOffset)).ID])).ReDeserialize((ByteBuf)(_buf));
					goto IL_00c9;
				case 2:
					if (num2 <= 0)
					{
						return;
					}
					num = 4;
					continue;
				case 4:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					dialogueModelOffset = DialogueModelOffset.DeserializeDialogueModelOffset((ByteBuf)(_buf));
					if (!((TableBase<DialogueModelOffset>)(this)).AddItem((DialogueModelOffset)(dialogueModelOffset)))
					{
						num = 1;
						continue;
					}
					goto IL_00c9;
				case 3:
					num2 = ExprUtility.Subtract((num2), (1));
					break;
				default:
					{
						num2 = ((ByteBuf)(_buf)).ReadSize();
						break;
					}
					IL_00c9:
					num = 3;
					continue;
				}
				num = 2;
			}
		}

		public override bool AddItem(DialogueModelOffset item)
		{
			int num = ((item != null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 2:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 1:
					num = (_dataMap.TryAdd(((DialogueModelOffset)(item)).ID, item) ? 2 : 3);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(DialogueModelOffset item)
		{
			int num = ((item != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((!_dataList.Remove(item)) ? 1 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
					_dataMap.Remove(((DialogueModelOffset)(item)).ID);
					return (byte)(1) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			List<DialogueModelOffset> list = default;
			Func<DialogueModelOffset, ValueDropdownItem> func = default;
			while (true)
			{
				List<DialogueModelOffset> list2;
				Func<DialogueModelOffset, ValueDropdownItem> func2;
				switch (num)
				{
				case 1:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (DialogueModelOffset x) => new ValueDropdownItem(((DialogueModelOffset)(x)).ID + " " + ((DialogueModelOffset)(x)).DisplayName(), ((DialogueModelOffset)(x)).ID));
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
						return ((IEnumerable<DialogueModelOffset>)(list)).Select((Func<DialogueModelOffset, ValueDropdownItem>)(func));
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

		public DialogueModelOffset GetOrDefault(int key)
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

		public DialogueModelOffset Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<DialogueModelOffset>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((DialogueModelOffset)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<DialogueModelOffset>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((DialogueModelOffset)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
