namespace cfg.Cultivation
{
	public class TbScriptRewardPreview : TableBase<CScriptRewardPreview>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CScriptRewardPreview, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CScriptRewardPreview x)
			{
				return new ValueDropdownItem(((CScriptRewardPreview)(x)).ID + " " + ((CScriptRewardPreview)(x)).DisplayName(), ((CScriptRewardPreview)(x)).ID);
			}
		}

		private readonly Dictionary<int, CScriptRewardPreview> _dataMap;

		private readonly List<CScriptRewardPreview> _dataList;

		public override string NameSpace => "Cultivation";

		public Dictionary<int, CScriptRewardPreview> DataMap => _dataMap;

		public List<CScriptRewardPreview> DataList => _dataList;

		public CScriptRewardPreview this[int key] => _dataMap[key];

		public TbScriptRewardPreview(ByteBuf _buf)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					base..ctor();
					_dataMap = new Dictionary<int, CScriptRewardPreview>();
					_dataList = new List<CScriptRewardPreview>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 1:
				{
					CScriptRewardPreview cScriptRewardPreview = CScriptRewardPreview.DeserializeCScriptRewardPreview((ByteBuf)(_buf));
					_dataList.Add(cScriptRewardPreview);
					_dataMap.Add(((CScriptRewardPreview)(cScriptRewardPreview)).ID, cScriptRewardPreview);
					num2 -= 1;
					break;
				}
				case 0:
					if (num2 <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 1;
					continue;
				}
				num = 0;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 3;
			int num3 = default;
			CScriptRewardPreview cScriptRewardPreview = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cScriptRewardPreview = CScriptRewardPreview.DeserializeCScriptRewardPreview((ByteBuf)(_buf));
					if (!((TableBase<CScriptRewardPreview>)(this)).AddItem((CScriptRewardPreview)(cScriptRewardPreview)))
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((CScriptRewardPreview)(_dataMap[((CScriptRewardPreview)(cScriptRewardPreview)).ID])).ReDeserialize((ByteBuf)(_buf));
					break;
				case 2:
					if (num2 <= 0)
					{
						return;
					}
					num = 0;
					continue;
				default:
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_008c;
				case 4:
					{
						num2 = ExprUtility.Subtract((num2), (1));
						goto IL_008c;
					}
					IL_008c:
					num = 2;
					continue;
				}
				num = 4;
			}
		}

		public override bool AddItem(CScriptRewardPreview item)
		{
			int num = ((item == null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 3:
					_dataList.Add(item);
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					num = (_dataMap.TryAdd(((CScriptRewardPreview)(item)).ID, item) ? 3 : 2);
					break;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CScriptRewardPreview item)
		{
			int num = ((item == null) ? 2 : 1);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((!_dataList.Remove(item)) ? 3 : 0);
					break;
				case 0:
					_dataMap.Remove(((CScriptRewardPreview)(item)).ID);
					return (byte)(1) != 0;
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
			Func<CScriptRewardPreview, ValueDropdownItem> func = default;
			List<CScriptRewardPreview> list = default;
			while (true)
			{
				List<CScriptRewardPreview> list2;
				Func<CScriptRewardPreview, ValueDropdownItem> func2;
				switch (num)
				{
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
				case 0:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CScriptRewardPreview x) => new ValueDropdownItem(((CScriptRewardPreview)(x)).ID + " " + ((CScriptRewardPreview)(x)).DisplayName(), ((CScriptRewardPreview)(x)).ID));
					goto IL_0057;
				case 1:
					{
						return ((IEnumerable<CScriptRewardPreview>)(list)).Select((Func<CScriptRewardPreview, ValueDropdownItem>)(func));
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

		public CScriptRewardPreview GetOrDefault(int key)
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

		public CScriptRewardPreview Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CScriptRewardPreview>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CScriptRewardPreview)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CScriptRewardPreview>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CScriptRewardPreview)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
