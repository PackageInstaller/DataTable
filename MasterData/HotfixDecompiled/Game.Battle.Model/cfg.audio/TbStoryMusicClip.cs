namespace cfg.audio
{
	public class TbStoryMusicClip : TableBase<CStoryMusicClip>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CStoryMusicClip, ValueDropdownItem> <>9__6_0;

			internal ValueDropdownItem <RefTbDropDown>b__6_0(CStoryMusicClip x)
			{
				return new ValueDropdownItem((((CStoryMusicClip)(x)).StoryID, ((CStoryMusicClip)(x)).DialogueNode).ToString() + " " + ((CStoryMusicClip)(x)).DisplayName(), (((CStoryMusicClip)(x)).StoryID, ((CStoryMusicClip)(x)).DialogueNode));
			}
		}

		private readonly List<CStoryMusicClip> _dataList;

		private Dictionary<(int, string), CStoryMusicClip> _dataMapUnion;

		public override string NameSpace => "audio";

		public List<CStoryMusicClip> DataList => _dataList;

		public TbStoryMusicClip(ByteBuf _buf)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					CStoryMusicClip item = CStoryMusicClip.DeserializeCStoryMusicClip((ByteBuf)(_buf));
					_dataList.Add(item);
					num2 -= 1;
					goto IL_0089;
				}
				default:
					base..ctor();
					_dataList = new List<CStoryMusicClip>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0089;
				case 1:
					num = ((num2 > 0) ? 0 : 3);
					break;
				case 3:
					{
						_dataMapUnion = new Dictionary<(int, string), CStoryMusicClip>();
						List<CStoryMusicClip>.Enumerator enumerator = _dataList.GetEnumerator();
						try
						{
							while (true)
							{
								num = 1;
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
								CStoryMusicClip current = enumerator.Current;
								_dataMapUnion.Add((((CStoryMusicClip)(current)).StoryID, ((CStoryMusicClip)(current)).DialogueNode), current);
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
					IL_0089:
					num = 1;
					break;
				}
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			CStoryMusicClip cStoryMusicClip = default;
			int num2 = default;
						goto __obf_state_1730_default;
			__obf_state_1730_0:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				cStoryMusicClip = CStoryMusicClip.DeserializeCStoryMusicClip((ByteBuf)(_buf));
				if (!((TableBase<CStoryMusicClip>)(this)).AddItem((CStoryMusicClip)(cStoryMusicClip)))
				{
					goto __obf_state_1730_1;
				}
				goto IL_0065;
			__obf_state_1730_4:
				num2 -= 1;
				goto IL_0075;
			__obf_state_1730_1:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((CStoryMusicClip)(_dataMapUnion[(((CStoryMusicClip)(cStoryMusicClip)).StoryID, ((CStoryMusicClip)(cStoryMusicClip)).DialogueNode)])).ReDeserialize((ByteBuf)(_buf));
				goto IL_0065;
			__obf_state_1730_2:
				if (num2 > 0)
				{
					goto __obf_state_1730_0;
				}
				return;
			__obf_state_1730_default:
				{
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0075;
				}
			IL_0065:
				goto __obf_state_1730_4;
			IL_0075:
				goto __obf_state_1730_2;


		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			List<CStoryMusicClip> list = default;
			Func<CStoryMusicClip, ValueDropdownItem> func = default;
			while (true)
			{
				List<CStoryMusicClip> list2;
				Func<CStoryMusicClip, ValueDropdownItem> func2;
				switch (num)
				{
				case 0:
					list2 = list;
					func2 = (<>c.<>9__6_0 = (CStoryMusicClip x) => new ValueDropdownItem((((CStoryMusicClip)(x)).StoryID, ((CStoryMusicClip)(x)).DialogueNode).ToString() + " " + ((CStoryMusicClip)(x)).DisplayName(), (((CStoryMusicClip)(x)).StoryID, ((CStoryMusicClip)(x)).DialogueNode)));
					goto IL_0057;
				default:
					list2 = _dataList;
					func2 = <>c.<>9__6_0;
					if (func2 == null)
					{
						func = func2;
						list = list2;
						num = 0;
						break;
					}
					goto IL_0057;
				case 1:
					{
						return ((IEnumerable<CStoryMusicClip>)(list)).Select((Func<CStoryMusicClip, ValueDropdownItem>)(func));
					}
					IL_0057:
					func = func2;
					list = list2;
					num = 1;
					break;
				}
			}
		}

		public override bool AddItem(CStoryMusicClip item)
		{
			int num = ((item == null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					_dataList.Add(item);
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					num = ((!_dataMapUnion.TryAdd((((CStoryMusicClip)(item)).StoryID, ((CStoryMusicClip)(item)).DialogueNode), item)) ? 1 : 0);
					break;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CStoryMusicClip item)
		{
			int num = ((item != null) ? 2 : 1);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 3:
					_dataMapUnion.Remove((((CStoryMusicClip)(item)).StoryID, ((CStoryMusicClip)(item)).DialogueNode));
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
					num = (_dataList.Remove(item) ? 3 : 0);
					break;
				case 0:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable GetDataList()
		{
			return _dataList;
		}

		public CStoryMusicClip Get(int StoryID, string DialogueNode)
		{
			switch (0)
			{
			default:
			{
				if (!_dataMapUnion.TryGetValue((StoryID, DialogueNode), out var value))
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
				List<CStoryMusicClip>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CStoryMusicClip)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CStoryMusicClip>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CStoryMusicClip)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
