namespace cfg.action
{
	public class TbFbxImport : TableBase<CFbxImport>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CFbxImport, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CFbxImport x)
			{
				return new ValueDropdownItem(((CFbxImport)(x)).Id + " " + ((CFbxImport)(x)).DisplayName(), ((CFbxImport)(x)).Id);
			}
		}

		private readonly Dictionary<int, CFbxImport> _dataMap;

		private readonly List<CFbxImport> _dataList;

		public override string NameSpace => "action";

		public Dictionary<int, CFbxImport> DataMap => _dataMap;

		public List<CFbxImport> DataList => _dataList;

		public CFbxImport this[int key] => _dataMap[key];

		public TbFbxImport(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1900_default;
			__obf_state_1900_default:
				base..ctor();
				_dataMap = new Dictionary<int, CFbxImport>();
				_dataList = new List<CFbxImport>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0054;
			__obf_state_1900_0:
				{
					CFbxImport cFbxImport = CFbxImport.DeserializeCFbxImport((ByteBuf)(_buf));
					_dataList.Add(cFbxImport);
					_dataMap.Add(((CFbxImport)(cFbxImport)).Id, cFbxImport);
					num2 -= 1;
					goto IL_0054;
				}
			__obf_state_1900_2:
				{
					if (num2 > 0)
					{
						goto __obf_state_1900_0;
					}
					return;
				}
			IL_0054:
				goto __obf_state_1900_2;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			int num3 = default;
			CFbxImport cFbxImport = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				case 1:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((CFbxImport)(_dataMap[((CFbxImport)(cFbxImport)).Id])).ReDeserialize((ByteBuf)(_buf));
					goto IL_00a8;
				case 4:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cFbxImport = CFbxImport.DeserializeCFbxImport((ByteBuf)(_buf));
					if (!((TableBase<CFbxImport>)(this)).AddItem((CFbxImport)(cFbxImport)))
					{
						num = 1;
						continue;
					}
					goto IL_00a8;
				default:
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 2:
					{
						if (num2 <= ExprUtility.Multiply((-1691519837), (0)))
						{
							return;
						}
						num = 4;
						continue;
					}
					IL_00a8:
					num = 3;
					continue;
				}
				num = 2;
			}
		}

		public override bool AddItem(CFbxImport item)
		{
			int num = ((item != null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 2:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 3:
					num = ((!_dataMap.TryAdd(((CFbxImport)(item)).Id, item)) ? 1 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CFbxImport item)
		{
			int num = ((item == null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 3:
					_dataMap.Remove(((CFbxImport)(item)).Id);
					return (byte)(1) != 0;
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
			int num = 0;
			List<CFbxImport> list = default;
			Func<CFbxImport, ValueDropdownItem> func = default;
			while (true)
			{
				List<CFbxImport> list2;
				Func<CFbxImport, ValueDropdownItem> func2;
				switch (num)
				{
				case 1:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CFbxImport x) => new ValueDropdownItem(((CFbxImport)(x)).Id + " " + ((CFbxImport)(x)).DisplayName(), ((CFbxImport)(x)).Id));
					goto IL_0057;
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
				case 2:
					{
						return ((IEnumerable<CFbxImport>)(list)).Select((Func<CFbxImport, ValueDropdownItem>)(func));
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

		public CFbxImport GetOrDefault(int key)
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

		public CFbxImport Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CFbxImport>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CFbxImport)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CFbxImport>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CFbxImport)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
