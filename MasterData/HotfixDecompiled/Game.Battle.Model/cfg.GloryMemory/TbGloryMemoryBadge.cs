namespace cfg.GloryMemory
{
	public class TbGloryMemoryBadge : TableBase<CGloryMemoryBadge>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CGloryMemoryBadge, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CGloryMemoryBadge x)
			{
				return new ValueDropdownItem(((cfg.GloryMemory.CGloryMemoryBadge)(x)).BadgeID + " " + ((cfg.GloryMemory.CGloryMemoryBadge)(x)).DisplayName(), ((cfg.GloryMemory.CGloryMemoryBadge)(x)).BadgeID);
			}
		}

		private readonly Dictionary<int, CGloryMemoryBadge> _dataMap;

		private readonly List<CGloryMemoryBadge> _dataList;

		public override string NameSpace => "GloryMemory";

		public Dictionary<int, CGloryMemoryBadge> DataMap => _dataMap;

		public List<CGloryMemoryBadge> DataList => _dataList;

		public CGloryMemoryBadge this[int key] => _dataMap[key];

		public TbGloryMemoryBadge(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1629_default;
			__obf_state_1629_2:
				{
					CGloryMemoryBadge cGloryMemoryBadge = cfg.GloryMemory.CGloryMemoryBadge.DeserializeCGloryMemoryBadge((ByteBuf)(_buf));
					_dataList.Add(cGloryMemoryBadge);
					_dataMap.Add(((cfg.GloryMemory.CGloryMemoryBadge)(cGloryMemoryBadge)).BadgeID, cGloryMemoryBadge);
					num2 = ExprUtility.Subtract((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_001d;
				}
			__obf_state_1629_0:
				if (num2 <= ExprUtility.Multiply((-1691519837), (0)))
				{
					return;
				}
				goto __obf_state_1629_2;
			__obf_state_1629_default:
				{
					base..ctor();
					_dataMap = new Dictionary<int, CGloryMemoryBadge>();
					_dataList = new List<CGloryMemoryBadge>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_001d;
				}
			IL_001d:
				goto __obf_state_1629_0;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 0;
			int num3 = default;
			CGloryMemoryBadge cGloryMemoryBadge = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((cfg.GloryMemory.CGloryMemoryBadge)(_dataMap[((cfg.GloryMemory.CGloryMemoryBadge)(cGloryMemoryBadge)).BadgeID])).ReDeserialize((ByteBuf)(_buf));
					break;
				case 1:
					if (num2 <= 0)
					{
						return;
					}
					num = 3;
					continue;
				default:
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_007a;
				case 3:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cGloryMemoryBadge = cfg.GloryMemory.CGloryMemoryBadge.DeserializeCGloryMemoryBadge((ByteBuf)(_buf));
					if (!((TableBase<cfg.GloryMemory.CGloryMemoryBadge>)(this)).AddItem((cfg.GloryMemory.CGloryMemoryBadge)(cGloryMemoryBadge)))
					{
						num = 4;
						continue;
					}
					break;
				case 2:
					{
						num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_007a;
					}
					IL_007a:
					num = 1;
					continue;
				}
				num = 2;
			}
		}

		public override bool AddItem(CGloryMemoryBadge item)
		{
			int num = ((item != null) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = (_dataMap.TryAdd(((cfg.GloryMemory.CGloryMemoryBadge)(item)).BadgeID, item) ? 3 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CGloryMemoryBadge item)
		{
			int num = ((item != null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 2:
					_dataMap.Remove(((cfg.GloryMemory.CGloryMemoryBadge)(item)).BadgeID);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					num = ((!_dataList.Remove(item)) ? 3 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			Func<CGloryMemoryBadge, ValueDropdownItem> func = default;
			List<CGloryMemoryBadge> list = default;
			while (true)
			{
				List<CGloryMemoryBadge> list2;
				Func<CGloryMemoryBadge, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CGloryMemoryBadge x) => new ValueDropdownItem(((cfg.GloryMemory.CGloryMemoryBadge)(x)).BadgeID + " " + ((cfg.GloryMemory.CGloryMemoryBadge)(x)).DisplayName(), ((cfg.GloryMemory.CGloryMemoryBadge)(x)).BadgeID));
					goto IL_0057;
				case 0:
					{
						return ((IEnumerable<cfg.GloryMemory.CGloryMemoryBadge>)(list)).Select((Func<cfg.GloryMemory.CGloryMemoryBadge, ValueDropdownItem>)(func));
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

		public CGloryMemoryBadge GetOrDefault(int key)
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

		public CGloryMemoryBadge Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CGloryMemoryBadge>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.GloryMemory.CGloryMemoryBadge)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CGloryMemoryBadge>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.GloryMemory.CGloryMemoryBadge)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
