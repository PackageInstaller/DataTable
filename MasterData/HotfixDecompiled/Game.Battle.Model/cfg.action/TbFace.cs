namespace cfg.action
{
	public class TbFace : TableBase<CFace>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CFace, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CFace x)
			{
				return new ValueDropdownItem(((CFace)(x)).Id.ToString() + " " + ((CFace)(x)).DisplayName(), ((CFace)(x)).Id);
			}
		}

		private readonly Dictionary<EFaceType, CFace> _dataMap;

		private readonly List<CFace> _dataList;

		public override string NameSpace => "action";

		public Dictionary<EFaceType, CFace> DataMap => _dataMap;

		public List<CFace> DataList => _dataList;

		public CFace this[EFaceType key] => _dataMap[key];

		public TbFace(ByteBuf _buf)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					base..ctor();
					_dataMap = new Dictionary<EFaceType, CFace>();
					_dataList = new List<CFace>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 2:
					if (num2 > 0)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
				{
					CFace cFace = CFace.DeserializeCFace((ByteBuf)(_buf));
					_dataList.Add(cFace);
					_dataMap.Add(((CFace)(cFace)).Id, cFace);
					num2 = ExprUtility.Subtract((num2), (1));
					break;
				}
				}
				num = 2;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			int num3 = default;
			CFace cFace = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (num2 <= 0)
					{
						return;
					}
					num = 4;
					continue;
				case 4:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cFace = CFace.DeserializeCFace((ByteBuf)(_buf));
					if (!((TableBase<CFace>)(this)).AddItem((CFace)(cFace)))
					{
						num = 2;
						continue;
					}
					break;
				default:
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_00ad;
				case 2:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((CFace)(_dataMap[((CFace)(cFace)).Id])).ReDeserialize((ByteBuf)(_buf));
					break;
				case 3:
					{
						num2 -= 1;
						goto IL_00ad;
					}
					IL_00ad:
					num = 1;
					continue;
				}
				num = 3;
			}
		}

		public override bool AddItem(CFace item)
		{
			int num = ((item != null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((!_dataMap.TryAdd(((CFace)(item)).Id, item)) ? 3 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CFace item)
		{
			int num = ((item == null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((!_dataList.Remove(item)) ? 2 : 1);
					break;
				case 1:
					_dataMap.Remove(((CFace)(item)).Id);
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			Func<CFace, ValueDropdownItem> func = default;
			List<CFace> list = default;
			while (true)
			{
				List<CFace> list2;
				Func<CFace, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CFace x) => new ValueDropdownItem(((CFace)(x)).Id.ToString() + " " + ((CFace)(x)).DisplayName(), ((CFace)(x)).Id));
					goto IL_0057;
				case 2:
					{
						return ((IEnumerable<CFace>)(list)).Select((Func<CFace, ValueDropdownItem>)(func));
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

		public CFace GetOrDefault(EFaceType key)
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

		public CFace Get(EFaceType key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CFace>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CFace)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CFace>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CFace)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
