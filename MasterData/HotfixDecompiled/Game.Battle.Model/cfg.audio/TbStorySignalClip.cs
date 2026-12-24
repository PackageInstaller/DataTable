namespace cfg.audio
{
	public class TbStorySignalClip : TableBase<CStorySignalClip>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CStorySignalClip, ValueDropdownItem> <>9__6_0;

			internal ValueDropdownItem <RefTbDropDown>b__6_0(CStorySignalClip x)
			{
				return new ValueDropdownItem((((CStorySignalClip)(x)).StoryID, ((CStorySignalClip)(x)).DialogueNode).ToString() + " " + ((CStorySignalClip)(x)).DisplayName(), (((CStorySignalClip)(x)).StoryID, ((CStorySignalClip)(x)).DialogueNode));
			}
		}

		private readonly List<CStorySignalClip> _dataList;

		private Dictionary<(int, string), CStorySignalClip> _dataMapUnion;

		public override string NameSpace => "audio";

		public List<CStorySignalClip> DataList => _dataList;

		public TbStorySignalClip(ByteBuf _buf)
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((num2 <= ExprUtility.Multiply((-1691519837), (0))) ? 0 : 2);
					break;
				case 2:
				{
					CStorySignalClip item = CStorySignalClip.DeserializeCStorySignalClip((ByteBuf)(_buf));
					_dataList.Add(item);
					num2 = ExprUtility.Subtract((num2), (1));
					goto IL_0029;
				}
				default:
					base..ctor();
					_dataList = new List<CStorySignalClip>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0029;
				case 0:
					{
						_dataMapUnion = new Dictionary<(int, string), CStorySignalClip>();
						List<CStorySignalClip>.Enumerator enumerator = _dataList.GetEnumerator();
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
								CStorySignalClip current = enumerator.Current;
								_dataMapUnion.Add((((CStorySignalClip)(current)).StoryID, ((CStorySignalClip)(current)).DialogueNode), current);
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
					num = 1;
					break;
				}
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			int num3 = default;
			CStorySignalClip cStorySignalClip = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (num2 <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 3;
					continue;
				case 2:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((CStorySignalClip)(_dataMapUnion[(((CStorySignalClip)(cStorySignalClip)).StoryID, ((CStorySignalClip)(cStorySignalClip)).DialogueNode)])).ReDeserialize((ByteBuf)(_buf));
					break;
				case 3:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cStorySignalClip = CStorySignalClip.DeserializeCStorySignalClip((ByteBuf)(_buf));
					if (!((TableBase<CStorySignalClip>)(this)).AddItem((CStorySignalClip)(cStorySignalClip)))
					{
						num = 2;
						continue;
					}
					break;
				default:
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0025;
				case 1:
					{
						num2 -= 1;
						goto IL_0025;
					}
					IL_0025:
					num = 4;
					continue;
				}
				num = 1;
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			Func<CStorySignalClip, ValueDropdownItem> func = default;
			List<CStorySignalClip> list = default;
			while (true)
			{
				List<CStorySignalClip> list2;
				Func<CStorySignalClip, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__6_0 = (CStorySignalClip x) => new ValueDropdownItem((((CStorySignalClip)(x)).StoryID, ((CStorySignalClip)(x)).DialogueNode).ToString() + " " + ((CStorySignalClip)(x)).DisplayName(), (((CStorySignalClip)(x)).StoryID, ((CStorySignalClip)(x)).DialogueNode)));
					goto IL_0057;
				case 0:
					{
						return ((IEnumerable<CStorySignalClip>)(list)).Select((Func<CStorySignalClip, ValueDropdownItem>)(func));
					}
					IL_0057:
					func = func2;
					list = list2;
					num = 0;
					break;
				}
			}
		}

		public override bool AddItem(CStorySignalClip item)
		{
			int num = ((item == null) ? 2 : 1);
			while (true)
			{
				switch (num)
				{
				case 0:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 1:
					num = (_dataMapUnion.TryAdd((((CStorySignalClip)(item)).StoryID, ((CStorySignalClip)(item)).DialogueNode), item) ? 0 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CStorySignalClip item)
		{
			int num = ((item != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 2:
					_dataMapUnion.Remove((((CStorySignalClip)(item)).StoryID, ((CStorySignalClip)(item)).DialogueNode));
					return (byte)(1) != 0;
				case 0:
					num = (_dataList.Remove(item) ? 2 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override IEnumerable GetDataList()
		{
			return _dataList;
		}

		public CStorySignalClip Get(int StoryID, string DialogueNode)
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
				List<CStorySignalClip>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CStorySignalClip)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CStorySignalClip>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CStorySignalClip)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
