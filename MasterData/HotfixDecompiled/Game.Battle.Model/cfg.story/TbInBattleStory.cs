namespace cfg.story
{
	public class TbInBattleStory : TableBase<CInBattleStory>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CInBattleStory, ValueDropdownItem> <>9__6_0;

			internal ValueDropdownItem <RefTbDropDown>b__6_0(CInBattleStory x)
			{
				return new ValueDropdownItem((((CInBattleStory)(x)).SceneId, ((CInBattleStory)(x)).RoundNum).ToString() + " " + ((CInBattleStory)(x)).DisplayName(), (((CInBattleStory)(x)).SceneId, ((CInBattleStory)(x)).RoundNum));
			}
		}

		private readonly List<CInBattleStory> _dataList;

		private Dictionary<(int, int), CInBattleStory> _dataMapUnion;

		public override string NameSpace => "story";

		public List<CInBattleStory> DataList => _dataList;

		public TbInBattleStory(ByteBuf _buf)
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					CInBattleStory item = CInBattleStory.DeserializeCInBattleStory((ByteBuf)(_buf));
					_dataList.Add(item);
					num2 -= 1;
					goto IL_0079;
				}
				default:
					base..ctor();
					_dataList = new List<CInBattleStory>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0079;
				case 2:
					num = ((num2 <= 0) ? 0 : 1);
					break;
				case 0:
					{
						_dataMapUnion = new Dictionary<(int, int), CInBattleStory>();
						List<CInBattleStory>.Enumerator enumerator = _dataList.GetEnumerator();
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
								CInBattleStory current = enumerator.Current;
								_dataMapUnion.Add((((CInBattleStory)(current)).SceneId, ((CInBattleStory)(current)).RoundNum), current);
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
					IL_0079:
					num = 2;
					break;
				}
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 2;
			int num2 = default;
			int num3 = default;
			CInBattleStory cInBattleStory = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (num2 > 0)
					{
						num = 3;
						continue;
					}
					return;
				case 0:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((CInBattleStory)(_dataMapUnion[(((CInBattleStory)(cInBattleStory)).SceneId, ((CInBattleStory)(cInBattleStory)).RoundNum)])).ReDeserialize((ByteBuf)(_buf));
					goto IL_0084;
				default:
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 3:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cInBattleStory = CInBattleStory.DeserializeCInBattleStory((ByteBuf)(_buf));
					if (!((TableBase<CInBattleStory>)(this)).AddItem((CInBattleStory)(cInBattleStory)))
					{
						num = 0;
						continue;
					}
					goto IL_0084;
				case 1:
					{
						num2 = ExprUtility.Subtract((num2), (1));
						break;
					}
					IL_0084:
					num = 1;
					continue;
				}
				num = 4;
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			Func<CInBattleStory, ValueDropdownItem> func = default;
			List<CInBattleStory> list = default;
			while (true)
			{
				List<CInBattleStory> list2;
				Func<CInBattleStory, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__6_0 = (CInBattleStory x) => new ValueDropdownItem((((CInBattleStory)(x)).SceneId, ((CInBattleStory)(x)).RoundNum).ToString() + " " + ((CInBattleStory)(x)).DisplayName(), (((CInBattleStory)(x)).SceneId, ((CInBattleStory)(x)).RoundNum)));
					goto IL_0057;
				case 2:
					{
						return ((IEnumerable<CInBattleStory>)(list)).Select((Func<CInBattleStory, ValueDropdownItem>)(func));
					}
					IL_0057:
					func = func2;
					list = list2;
					num = 2;
					break;
				}
			}
		}

		public override bool AddItem(CInBattleStory item)
		{
			int num = ((item != null) ? 0 : 1);
			while (true)
			{
				switch (num)
				{
				case 3:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 0:
					num = (_dataMapUnion.TryAdd((((CInBattleStory)(item)).SceneId, ((CInBattleStory)(item)).RoundNum), item) ? 3 : 2);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(CInBattleStory item)
		{
			int num = ((item != null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((!_dataList.Remove(item)) ? 3 : 2);
					break;
				case 2:
					_dataMapUnion.Remove((((CInBattleStory)(item)).SceneId, ((CInBattleStory)(item)).RoundNum));
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override IEnumerable GetDataList()
		{
			return _dataList;
		}

		public CInBattleStory Get(int SceneId, int RoundNum)
		{
			switch (0)
			{
			default:
			{
				if (!_dataMapUnion.TryGetValue((SceneId, RoundNum), out var value))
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
				List<CInBattleStory>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CInBattleStory)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CInBattleStory>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CInBattleStory)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
