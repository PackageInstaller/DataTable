namespace cfg.story
{
	public class TbDialogue : TableBase<DialogueText>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<DialogueText, ValueDropdownItem> <>9__6_0;

			internal ValueDropdownItem <RefTbDropDown>b__6_0(DialogueText x)
			{
				return new ValueDropdownItem((((DialogueText)(x)).GroupID, ((DialogueText)(x)).Speaker).ToString() + " " + ((DialogueText)(x)).DisplayName(), (((DialogueText)(x)).GroupID, ((DialogueText)(x)).Speaker));
			}
		}

		private readonly List<DialogueText> _dataList;

		private Dictionary<(int, cfg.ip_character.IPCharacterEnum), DialogueText> _dataMapUnion;

		public override string NameSpace => "story";

		public List<DialogueText> DataList => _dataList;

		public TbDialogue(ByteBuf _buf)
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((num2 <= ExprUtility.Multiply((-1691519837), (0))) ? 2 : 1);
					break;
				default:
					base..ctor();
					_dataList = new List<DialogueText>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0029;
				case 1:
				{
					DialogueText item = DialogueText.DeserializeDialogueText((ByteBuf)(_buf));
					_dataList.Add(item);
					num2 -= 1;
					goto IL_0029;
				}
				case 2:
					{
						_dataMapUnion = new Dictionary<(int, cfg.ip_character.IPCharacterEnum), DialogueText>();
						List<DialogueText>.Enumerator enumerator = _dataList.GetEnumerator();
						try
						{
							while (true)
							{
								num = 0;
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
								DialogueText current = enumerator.Current;
								_dataMapUnion.Add((((DialogueText)(current)).GroupID, ((DialogueText)(current)).Speaker), current);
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
					IL_0029:
					num = 0;
					break;
				}
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 4;
			int num3 = default;
			int num2 = default;
			DialogueText dialogueText = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num3 -= 1;
					break;
				default:
					num3 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 0:
					if (num3 > 0)
					{
						num = 3;
						continue;
					}
					return;
				case 1:
					((ByteBuf)(_buf)).ReaderIndex = (num2);
					((DialogueText)(_dataMapUnion[(((DialogueText)(dialogueText)).GroupID, ((DialogueText)(dialogueText)).Speaker)])).ReDeserialize((ByteBuf)(_buf));
					goto IL_003d;
				case 3:
					{
						num2 = ((ByteBuf)(_buf)).ReaderIndex;
						dialogueText = DialogueText.DeserializeDialogueText((ByteBuf)(_buf));
						if (!((TableBase<DialogueText>)(this)).AddItem((DialogueText)(dialogueText)))
						{
							num = 1;
							continue;
						}
						goto IL_003d;
					}
					IL_003d:
					num = 2;
					continue;
				}
				num = 0;
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			Func<DialogueText, ValueDropdownItem> func = default;
			List<DialogueText> list = default;
			while (true)
			{
				List<DialogueText> list2;
				Func<DialogueText, ValueDropdownItem> func2;
				switch (num)
				{
				default:
					list2 = _dataList;
					func2 = <>c.<>9__6_0;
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
					func2 = (<>c.<>9__6_0 = (DialogueText x) => new ValueDropdownItem((((DialogueText)(x)).GroupID, ((DialogueText)(x)).Speaker).ToString() + " " + ((DialogueText)(x)).DisplayName(), (((DialogueText)(x)).GroupID, ((DialogueText)(x)).Speaker)));
					goto IL_0057;
				case 2:
					{
						return ((IEnumerable<DialogueText>)(list)).Select((Func<DialogueText, ValueDropdownItem>)(func));
					}
					IL_0057:
					func = func2;
					list = list2;
					num = 2;
					break;
				}
			}
		}

		public override bool AddItem(DialogueText item)
		{
			int num = ((item != null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 2:
					num = ((!_dataMapUnion.TryAdd((((DialogueText)(item)).GroupID, ((DialogueText)(item)).Speaker), item)) ? 3 : 1);
					break;
				case 1:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(DialogueText item)
		{
			int num = ((item == null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 1:
					_dataMapUnion.Remove((((DialogueText)(item)).GroupID, ((DialogueText)(item)).Speaker));
					return (byte)(1) != 0;
				case 0:
					num = ((!_dataList.Remove(item)) ? 2 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable GetDataList()
		{
			return _dataList;
		}

		public DialogueText Get(int GroupID, cfg.ip_character.IPCharacterEnum Speaker)
		{
			switch (0)
			{
			default:
			{
				if (!_dataMapUnion.TryGetValue((GroupID, Speaker), out var value))
				{
					return null;
				}
				return value;
			}
			}
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<DialogueText>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((DialogueText)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<DialogueText>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((DialogueText)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
