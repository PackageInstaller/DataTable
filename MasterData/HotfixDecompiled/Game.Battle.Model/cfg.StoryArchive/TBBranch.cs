namespace cfg.StoryArchive
{
	public class TBBranch : TableBase<CBranch>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CBranch, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CBranch x)
			{
				return new ValueDropdownItem(((cfg.StoryArchive.CBranch)(x)).StoryID + " " + ((cfg.StoryArchive.CBranch)(x)).DisplayName(), ((cfg.StoryArchive.CBranch)(x)).StoryID);
			}
		}

		private readonly Dictionary<int, CBranch> _dataMap;

		private readonly List<CBranch> _dataList;

		public override string NameSpace => "StoryArchive";

		public Dictionary<int, CBranch> DataMap => _dataMap;

		public List<CBranch> DataList => _dataList;

		public CBranch this[int key] => _dataMap[key];

		public TBBranch(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1536_default;
			__obf_state_1536_2:
				{
					CBranch cBranch = cfg.StoryArchive.CBranch.DeserializeCBranch((ByteBuf)(_buf));
					_dataList.Add(cBranch);
					_dataMap.Add(((cfg.StoryArchive.CBranch)(cBranch)).StoryID, cBranch);
					num2 = ExprUtility.Subtract((num2), (1));
					goto IL_001a;
				}
			__obf_state_1536_default:
				base..ctor();
				_dataMap = new Dictionary<int, CBranch>();
				_dataList = new List<CBranch>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_001a;
			__obf_state_1536_0:
				{
					if (num2 > ExprUtility.Multiply((-1691519837), (0)))
					{
						goto __obf_state_1536_2;
					}
					return;
				}
			IL_001a:
				goto __obf_state_1536_0;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
			CBranch cBranch = default;
						goto __obf_state_1537_default;
			__obf_state_1537_4:
				num3 -= ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_0062;
			__obf_state_1537_2:
				if (num3 <= ExprUtility.Multiply((-1691519837), (0)))
				{
					return;
				}
				goto __obf_state_1537_3;
			__obf_state_1537_3:
				num2 = ((ByteBuf)(_buf)).ReaderIndex;
				cBranch = cfg.StoryArchive.CBranch.DeserializeCBranch((ByteBuf)(_buf));
				if (!((TableBase<cfg.StoryArchive.CBranch>)(this)).AddItem((cfg.StoryArchive.CBranch)(cBranch)))
				{
					goto __obf_state_1537_1;
				}
				goto IL_00da;
			__obf_state_1537_default:
				num3 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0062;
			__obf_state_1537_1:
				{
					((ByteBuf)(_buf)).ReaderIndex = (num2);
					((cfg.StoryArchive.CBranch)(_dataMap[((cfg.StoryArchive.CBranch)(cBranch)).StoryID])).ReDeserialize((ByteBuf)(_buf));
					goto IL_00da;
				}
			IL_00da:
				goto __obf_state_1537_4;
			IL_0062:
				goto __obf_state_1537_2;


		}

		public override bool AddItem(CBranch item)
		{
			int num = ((item == null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((!_dataMap.TryAdd(((cfg.StoryArchive.CBranch)(item)).StoryID, item)) ? 2 : 1);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CBranch item)
		{
			int num = ((item == null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 0:
					_dataMap.Remove(((cfg.StoryArchive.CBranch)(item)).StoryID);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					num = (_dataList.Remove(item) ? 0 : 1);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			List<CBranch> list = default;
			Func<CBranch, ValueDropdownItem> func = default;
			while (true)
			{
				List<CBranch> list2;
				Func<CBranch, ValueDropdownItem> func2;
				switch (num)
				{
				case 1:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CBranch x) => new ValueDropdownItem(((cfg.StoryArchive.CBranch)(x)).StoryID + " " + ((cfg.StoryArchive.CBranch)(x)).DisplayName(), ((cfg.StoryArchive.CBranch)(x)).StoryID));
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
						return ((IEnumerable<cfg.StoryArchive.CBranch>)(list)).Select((Func<cfg.StoryArchive.CBranch, ValueDropdownItem>)(func));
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

		public CBranch GetOrDefault(int key)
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

		public CBranch Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CBranch>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.StoryArchive.CBranch)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CBranch>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.StoryArchive.CBranch)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
