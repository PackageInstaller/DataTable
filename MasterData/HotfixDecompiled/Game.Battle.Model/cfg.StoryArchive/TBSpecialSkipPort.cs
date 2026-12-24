namespace cfg.StoryArchive
{
	public class TBSpecialSkipPort : TableBase<CSpecialSkip>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CSpecialSkip, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CSpecialSkip x)
			{
				return new ValueDropdownItem(((CSpecialSkip)(x)).StoryID + " " + ((CSpecialSkip)(x)).DisplayName(), ((CSpecialSkip)(x)).StoryID);
			}
		}

		private readonly Dictionary<int, CSpecialSkip> _dataMap;

		private readonly List<CSpecialSkip> _dataList;

		public override string NameSpace => "StoryArchive";

		public Dictionary<int, CSpecialSkip> DataMap => _dataMap;

		public List<CSpecialSkip> DataList => _dataList;

		public CSpecialSkip this[int key] => _dataMap[key];

		public TBSpecialSkipPort(ByteBuf _buf)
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
					_dataMap = new Dictionary<int, CSpecialSkip>();
					_dataList = new List<CSpecialSkip>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 2:
				{
					CSpecialSkip cSpecialSkip = CSpecialSkip.DeserializeCSpecialSkip((ByteBuf)(_buf));
					_dataList.Add(cSpecialSkip);
					_dataMap.Add(((CSpecialSkip)(cSpecialSkip)).StoryID, cSpecialSkip);
					num2 -= 1;
					break;
				}
				}
				num = 1;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
			CSpecialSkip cSpecialSkip = default;
						goto __obf_state_1540_default;
			__obf_state_1540_2:
				num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_003e;
			__obf_state_1540_3:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((CSpecialSkip)(_dataMap[((CSpecialSkip)(cSpecialSkip)).StoryID])).ReDeserialize((ByteBuf)(_buf));
				goto IL_0075;
			__obf_state_1540_0:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				cSpecialSkip = CSpecialSkip.DeserializeCSpecialSkip((ByteBuf)(_buf));
				if (!((TableBase<CSpecialSkip>)(this)).AddItem((CSpecialSkip)(cSpecialSkip)))
				{
					goto __obf_state_1540_3;
				}
				goto IL_0075;
			__obf_state_1540_default:
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_003e;
			__obf_state_1540_4:
				{
					if (num2 > ExprUtility.Multiply((-1691519837), (0)))
					{
						goto __obf_state_1540_0;
					}
					return;
				}
			IL_003e:
				goto __obf_state_1540_4;
			IL_0075:
				goto __obf_state_1540_2;


		}

		public override bool AddItem(CSpecialSkip item)
		{
			int num = ((item == null) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((!_dataMap.TryAdd(((CSpecialSkip)(item)).StoryID, item)) ? 3 : 1);
					break;
				case 1:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CSpecialSkip item)
		{
			int num = ((item != null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((!_dataList.Remove(item)) ? 1 : 0);
					break;
				case 0:
					_dataMap.Remove(((CSpecialSkip)(item)).StoryID);
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			Func<CSpecialSkip, ValueDropdownItem> func = default;
			List<CSpecialSkip> list = default;
			while (true)
			{
				List<CSpecialSkip> list2;
				Func<CSpecialSkip, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CSpecialSkip x) => new ValueDropdownItem(((CSpecialSkip)(x)).StoryID + " " + ((CSpecialSkip)(x)).DisplayName(), ((CSpecialSkip)(x)).StoryID));
					goto IL_0057;
				case 0:
					{
						return ((IEnumerable<CSpecialSkip>)(list)).Select((Func<CSpecialSkip, ValueDropdownItem>)(func));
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

		public CSpecialSkip GetOrDefault(int key)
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

		public CSpecialSkip Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CSpecialSkip>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CSpecialSkip)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CSpecialSkip>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CSpecialSkip)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
