namespace cfg.animation
{
	public class TbAnimation : TableBase<CAnimation>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CAnimation, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CAnimation x)
			{
				return new ValueDropdownItem(((CAnimation)(x)).AnimId + " " + ((CAnimation)(x)).DisplayName(), ((CAnimation)(x)).AnimId);
			}
		}

		private readonly Dictionary<int, CAnimation> _dataMap;

		private readonly List<CAnimation> _dataList;

		public override string NameSpace => "animation";

		public Dictionary<int, CAnimation> DataMap => _dataMap;

		public List<CAnimation> DataList => _dataList;

		public CAnimation this[int key] => _dataMap[key];

		public TbAnimation(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (num2 <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 2;
					continue;
				default:
					base..ctor();
					_dataMap = new Dictionary<int, CAnimation>();
					_dataList = new List<CAnimation>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 2:
				{
					CAnimation cAnimation = CAnimation.DeserializeCAnimation((ByteBuf)(_buf));
					_dataList.Add(cAnimation);
					_dataMap.Add(((CAnimation)(cAnimation)).AnimId, cAnimation);
					num2 -= 1;
					break;
				}
				}
				num = 1;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 3;
			int num3 = default;
			int num2 = default;
			CAnimation cAnimation = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num3 -= 1;
					goto IL_003a;
				case 0:
					if (num3 <= 0)
					{
						return;
					}
					num = 2;
					continue;
				case 2:
					num2 = ((ByteBuf)(_buf)).ReaderIndex;
					cAnimation = CAnimation.DeserializeCAnimation((ByteBuf)(_buf));
					if (!((TableBase<CAnimation>)(this)).AddItem((CAnimation)(cAnimation)))
					{
						num = 4;
						continue;
					}
					break;
				default:
					num3 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_003a;
				case 4:
					{
						((ByteBuf)(_buf)).ReaderIndex = (num2);
						((CAnimation)(_dataMap[((CAnimation)(cAnimation)).AnimId])).ReDeserialize((ByteBuf)(_buf));
						break;
					}
					IL_003a:
					num = 0;
					continue;
				}
				num = 1;
			}
		}

		public override bool AddItem(CAnimation item)
		{
			int num = ((item != null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = (_dataMap.TryAdd(((CAnimation)(item)).AnimId, item) ? 0 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(CAnimation item)
		{
			int num = ((item == null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((!_dataList.Remove(item)) ? 1 : 0);
					break;
				case 0:
					_dataMap.Remove(((CAnimation)(item)).AnimId);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			Func<CAnimation, ValueDropdownItem> func = default;
			List<CAnimation> list = default;
			while (true)
			{
				List<CAnimation> list2;
				Func<CAnimation, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CAnimation x) => new ValueDropdownItem(((CAnimation)(x)).AnimId + " " + ((CAnimation)(x)).DisplayName(), ((CAnimation)(x)).AnimId));
					goto IL_0057;
				case 0:
					{
						return ((IEnumerable<CAnimation>)(list)).Select((Func<CAnimation, ValueDropdownItem>)(func));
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

		public CAnimation GetOrDefault(int key)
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

		public CAnimation Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CAnimation>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CAnimation)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CAnimation>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CAnimation)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
