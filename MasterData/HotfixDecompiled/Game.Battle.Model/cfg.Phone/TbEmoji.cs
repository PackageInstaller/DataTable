namespace cfg.Phone
{
	public class TbEmoji : TableBase<Emoji>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<Emoji, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(Emoji x)
			{
				return new ValueDropdownItem(((Emoji)(x)).ID + " " + ((Emoji)(x)).DisplayName(), ((Emoji)(x)).ID);
			}
		}

		private readonly Dictionary<int, Emoji> _dataMap;

		private readonly List<Emoji> _dataList;

		public override string NameSpace => "Phone";

		public Dictionary<int, Emoji> DataMap => _dataMap;

		public List<Emoji> DataList => _dataList;

		public Emoji this[int key] => _dataMap[key];

		public TbEmoji(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					Emoji emoji = Emoji.DeserializeEmoji((ByteBuf)(_buf));
					_dataList.Add(emoji);
					_dataMap.Add(((Emoji)(emoji)).ID, emoji);
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				}
				default:
					base..ctor();
					_dataMap = new Dictionary<int, Emoji>();
					_dataList = new List<Emoji>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 1:
					if (num2 > 0)
					{
						num = 2;
						continue;
					}
					return;
				}
				num = 1;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 1;
			int num2 = default;
			int num3 = default;
			Emoji emoji = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 4:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((Emoji)(_dataMap[((Emoji)(emoji)).ID])).ReDeserialize((ByteBuf)(_buf));
					goto IL_0022;
				case 3:
					if (num2 > 0)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					emoji = Emoji.DeserializeEmoji((ByteBuf)(_buf));
					if (!((TableBase<Emoji>)(this)).AddItem((Emoji)(emoji)))
					{
						num = 4;
						continue;
					}
					goto IL_0022;
				case 0:
					{
						num2 = ExprUtility.Subtract((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
						break;
					}
					IL_0022:
					num = 0;
					continue;
				}
				num = 3;
			}
		}

		public override bool AddItem(Emoji item)
		{
			int num = ((item == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 2:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					num = ((!_dataMap.TryAdd(((Emoji)(item)).ID, item)) ? 1 : 2);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(Emoji item)
		{
			int num = ((item == null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 3:
					_dataMap.Remove(((Emoji)(item)).ID);
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = (_dataList.Remove(item) ? 3 : 2);
					break;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			List<Emoji> list = default;
			Func<Emoji, ValueDropdownItem> func = default;
			while (true)
			{
				List<Emoji> list2;
				Func<Emoji, ValueDropdownItem> func2;
				switch (num)
				{
				case 0:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (Emoji x) => new ValueDropdownItem(((Emoji)(x)).ID + " " + ((Emoji)(x)).DisplayName(), ((Emoji)(x)).ID));
					goto IL_0057;
				default:
					list2 = _dataList;
					func2 = <>c.<>9__8_0;
					if (func2 == null)
					{
						func = func2;
						list = list2;
						num = 0;
						break;
					}
					goto IL_0057;
				case 2:
					{
						return ((IEnumerable<Emoji>)(list)).Select((Func<Emoji, ValueDropdownItem>)(func));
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

		public Emoji GetOrDefault(int key)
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

		public Emoji Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<Emoji>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((Emoji)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<Emoji>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((Emoji)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
