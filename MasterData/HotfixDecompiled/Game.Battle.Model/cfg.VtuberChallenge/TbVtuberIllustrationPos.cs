namespace cfg.VtuberChallenge
{
	public class TbVtuberIllustrationPos : TableBase<CVtuberIllustrationRect>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CVtuberIllustrationRect, ValueDropdownItem> <>9__6_0;

			internal ValueDropdownItem <RefTbDropDown>b__6_0(CVtuberIllustrationRect x)
			{
				return new ValueDropdownItem((((CVtuberIllustrationRect)(x)).Ipid, ((CVtuberIllustrationRect)(x)).LlustrationType).ToString() + " " + ((CVtuberIllustrationRect)(x)).DisplayName(), (((CVtuberIllustrationRect)(x)).Ipid, ((CVtuberIllustrationRect)(x)).LlustrationType));
			}
		}

		private readonly List<CVtuberIllustrationRect> _dataList;

		private Dictionary<(cfg.ip_character.IPCharacterEnum, EllustrationType), CVtuberIllustrationRect> _dataMapUnion;

		public override string NameSpace => "VtuberChallenge";

		public List<CVtuberIllustrationRect> DataList => _dataList;

		public TbVtuberIllustrationPos(ByteBuf _buf)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((num2 <= ExprUtility.Multiply((-1691519837), (0))) ? 0 : 1);
					break;
				default:
					base..ctor();
					_dataList = new List<CVtuberIllustrationRect>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0054;
				case 1:
				{
					CVtuberIllustrationRect item = CVtuberIllustrationRect.DeserializeCVtuberIllustrationRect((ByteBuf)(_buf));
					_dataList.Add(item);
					num2 -= 1;
					goto IL_0054;
				}
				case 0:
					{
						_dataMapUnion = new Dictionary<(cfg.ip_character.IPCharacterEnum, EllustrationType), CVtuberIllustrationRect>();
						List<CVtuberIllustrationRect>.Enumerator enumerator = _dataList.GetEnumerator();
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
										if (!enumerator.MoveNext())
										{
											return;
										}
										num = 1;
										continue;
									}
									break;
								}
								CVtuberIllustrationRect current = enumerator.Current;
								_dataMapUnion.Add((((CVtuberIllustrationRect)(current)).Ipid, ((CVtuberIllustrationRect)(current)).LlustrationType), current);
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
					IL_0054:
					num = 3;
					break;
				}
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 0;
			int num3 = default;
			int num2 = default;
			CVtuberIllustrationRect cVtuberIllustrationRect = default;
			while (true)
			{
				switch (num)
				{
				default:
					num3 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 1:
					if (num3 <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 4;
					continue;
				case 3:
					num3 -= 1;
					break;
				case 4:
					num2 = ((ByteBuf)(_buf)).ReaderIndex;
					cVtuberIllustrationRect = CVtuberIllustrationRect.DeserializeCVtuberIllustrationRect((ByteBuf)(_buf));
					if (!((TableBase<CVtuberIllustrationRect>)(this)).AddItem((CVtuberIllustrationRect)(cVtuberIllustrationRect)))
					{
						num = 2;
						continue;
					}
					goto IL_00d9;
				case 2:
					{
						((ByteBuf)(_buf)).ReaderIndex = (num2);
						((CVtuberIllustrationRect)(_dataMapUnion[(((CVtuberIllustrationRect)(cVtuberIllustrationRect)).Ipid, ((CVtuberIllustrationRect)(cVtuberIllustrationRect)).LlustrationType)])).ReDeserialize((ByteBuf)(_buf));
						goto IL_00d9;
					}
					IL_00d9:
					num = 3;
					continue;
				}
				num = 1;
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			List<CVtuberIllustrationRect> list = default;
			Func<CVtuberIllustrationRect, ValueDropdownItem> func = default;
			while (true)
			{
				List<CVtuberIllustrationRect> list2;
				Func<CVtuberIllustrationRect, ValueDropdownItem> func2;
				switch (num)
				{
				case 1:
					list2 = list;
					func2 = (<>c.<>9__6_0 = (CVtuberIllustrationRect x) => new ValueDropdownItem((((CVtuberIllustrationRect)(x)).Ipid, ((CVtuberIllustrationRect)(x)).LlustrationType).ToString() + " " + ((CVtuberIllustrationRect)(x)).DisplayName(), (((CVtuberIllustrationRect)(x)).Ipid, ((CVtuberIllustrationRect)(x)).LlustrationType)));
					goto IL_0057;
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
				case 0:
					{
						return ((IEnumerable<CVtuberIllustrationRect>)(list)).Select((Func<CVtuberIllustrationRect, ValueDropdownItem>)(func));
					}
					IL_0057:
					func = func2;
					list = list2;
					num = 0;
					break;
				}
			}
		}

		public override bool AddItem(CVtuberIllustrationRect item)
		{
			int num = ((item == null) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((!_dataMapUnion.TryAdd((((CVtuberIllustrationRect)(item)).Ipid, ((CVtuberIllustrationRect)(item)).LlustrationType), item)) ? 3 : 1);
					break;
				case 1:
					_dataList.Add(item);
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CVtuberIllustrationRect item)
		{
			int num = ((item != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 2:
					_dataMapUnion.Remove((((CVtuberIllustrationRect)(item)).Ipid, ((CVtuberIllustrationRect)(item)).LlustrationType));
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = ((!_dataList.Remove(item)) ? 1 : 2);
					break;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable GetDataList()
		{
			return _dataList;
		}

		public CVtuberIllustrationRect Get(cfg.ip_character.IPCharacterEnum Ipid, EllustrationType llustrationType)
		{
			switch (0)
			{
			default:
			{
				if (!_dataMapUnion.TryGetValue((Ipid, llustrationType), out var value))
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
				List<CVtuberIllustrationRect>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CVtuberIllustrationRect)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CVtuberIllustrationRect>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CVtuberIllustrationRect)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
