namespace cfg.Loading
{
	public class TBMiniStoryLoading : TableBase<CMiniStoryLoading>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CMiniStoryLoading, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CMiniStoryLoading x)
			{
				return new ValueDropdownItem(((CMiniStoryLoading)(x)).LoadingID + " " + ((CMiniStoryLoading)(x)).DisplayName(), ((CMiniStoryLoading)(x)).LoadingID);
			}
		}

		private readonly Dictionary<int, CMiniStoryLoading> _dataMap;

		private readonly List<CMiniStoryLoading> _dataList;

		public override string NameSpace => "Loading";

		public Dictionary<int, CMiniStoryLoading> DataMap => _dataMap;

		public List<CMiniStoryLoading> DataList => _dataList;

		public CMiniStoryLoading this[int key] => _dataMap[key];

		public TBMiniStoryLoading(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1623_default;
			__obf_state_1623_2:
				{
					CMiniStoryLoading cMiniStoryLoading = CMiniStoryLoading.DeserializeCMiniStoryLoading((ByteBuf)(_buf));
					_dataList.Add(cMiniStoryLoading);
					_dataMap.Add(((CMiniStoryLoading)(cMiniStoryLoading)).LoadingID, cMiniStoryLoading);
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0097;
				}
			__obf_state_1623_default:
				base..ctor();
				_dataMap = new Dictionary<int, CMiniStoryLoading>();
				_dataList = new List<CMiniStoryLoading>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0097;
			__obf_state_1623_1:
				{
					if (num2 <= 0)
					{
						return;
					}
					goto __obf_state_1623_2;
				}
			IL_0097:
				goto __obf_state_1623_1;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			CMiniStoryLoading cMiniStoryLoading = default;
			int num2 = default;
						goto __obf_state_1624_default;
			__obf_state_1624_0:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				cMiniStoryLoading = CMiniStoryLoading.DeserializeCMiniStoryLoading((ByteBuf)(_buf));
				if (!((TableBase<CMiniStoryLoading>)(this)).AddItem((CMiniStoryLoading)(cMiniStoryLoading)))
				{
					goto __obf_state_1624_4;
				}
				goto IL_0085;
			__obf_state_1624_2:
				num2 = ExprUtility.Subtract((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
				goto IL_0090;
			__obf_state_1624_default:
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0090;
			__obf_state_1624_4:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((CMiniStoryLoading)(_dataMap[((CMiniStoryLoading)(cMiniStoryLoading)).LoadingID])).ReDeserialize((ByteBuf)(_buf));
				goto IL_0085;
			__obf_state_1624_1:
				{
					if (num2 > ExprUtility.Multiply((-1691519837), (0)))
					{
						goto __obf_state_1624_0;
					}
					return;
				}
			IL_0085:
				goto __obf_state_1624_2;
			IL_0090:
				goto __obf_state_1624_1;


		}

		public override bool AddItem(CMiniStoryLoading item)
		{
			int num = ((item != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 2:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					num = (_dataMap.TryAdd(((CMiniStoryLoading)(item)).LoadingID, item) ? 2 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CMiniStoryLoading item)
		{
			int num = ((item == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 1:
					_dataMap.Remove(((CMiniStoryLoading)(item)).LoadingID);
					return (byte)(1) != 0;
				case 3:
					num = ((!_dataList.Remove(item)) ? 2 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			List<CMiniStoryLoading> list = default;
			Func<CMiniStoryLoading, ValueDropdownItem> func = default;
			while (true)
			{
				List<CMiniStoryLoading> list2;
				Func<CMiniStoryLoading, ValueDropdownItem> func2;
				switch (num)
				{
				case 0:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CMiniStoryLoading x) => new ValueDropdownItem(((CMiniStoryLoading)(x)).LoadingID + " " + ((CMiniStoryLoading)(x)).DisplayName(), ((CMiniStoryLoading)(x)).LoadingID));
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
				case 1:
					{
						return ((IEnumerable<CMiniStoryLoading>)(list)).Select((Func<CMiniStoryLoading, ValueDropdownItem>)(func));
					}
					IL_0057:
					func = func2;
					list = list2;
					num = 1;
					break;
				}
			}
		}

		public override IEnumerable GetDataList()
		{
			return _dataList;
		}

		public CMiniStoryLoading GetOrDefault(int key)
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

		public CMiniStoryLoading Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CMiniStoryLoading>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CMiniStoryLoading)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CMiniStoryLoading>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CMiniStoryLoading)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
