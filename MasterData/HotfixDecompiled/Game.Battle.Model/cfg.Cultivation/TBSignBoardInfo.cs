namespace cfg.Cultivation
{
	public class TBSignBoardInfo : TableBase<CSignBoardCutscene>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CSignBoardCutscene, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CSignBoardCutscene x)
			{
				return new ValueDropdownItem(((CSignBoardCutscene)(x)).StandByID + " " + ((CSignBoardCutscene)(x)).DisplayName(), ((CSignBoardCutscene)(x)).StandByID);
			}
		}

		private readonly Dictionary<int, CSignBoardCutscene> _dataMap;

		private readonly List<CSignBoardCutscene> _dataList;

		public override string NameSpace => "Cultivation";

		public Dictionary<int, CSignBoardCutscene> DataMap => _dataMap;

		public List<CSignBoardCutscene> DataList => _dataList;

		public CSignBoardCutscene this[int key] => _dataMap[key];

		public TBSignBoardInfo(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1873_default;
			__obf_state_1873_default:
				base..ctor();
				_dataMap = new Dictionary<int, CSignBoardCutscene>();
				_dataList = new List<CSignBoardCutscene>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0044;
			__obf_state_1873_0:
				{
					CSignBoardCutscene cSignBoardCutscene = CSignBoardCutscene.DeserializeCSignBoardCutscene((ByteBuf)(_buf));
					_dataList.Add(cSignBoardCutscene);
					_dataMap.Add(((CSignBoardCutscene)(cSignBoardCutscene)).StandByID, cSignBoardCutscene);
					num2 -= 1;
					goto IL_0044;
				}
			__obf_state_1873_1:
				{
					if (num2 > 0)
					{
						goto __obf_state_1873_0;
					}
					return;
				}
			IL_0044:
				goto __obf_state_1873_1;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
			CSignBoardCutscene cSignBoardCutscene = default;
						goto __obf_state_1874_default;
			__obf_state_1874_default:
				num3 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_008f;
			__obf_state_1874_0:
				((ByteBuf)(_buf)).ReaderIndex = (num2);
				((CSignBoardCutscene)(_dataMap[((CSignBoardCutscene)(cSignBoardCutscene)).StandByID])).ReDeserialize((ByteBuf)(_buf));
				goto IL_009a;
			__obf_state_1874_3:
				if (num3 <= 0)
				{
					return;
				}
				goto __obf_state_1874_1;
			__obf_state_1874_4:
				num3 -= 1;
				goto IL_008f;
			__obf_state_1874_1:
				{
					num2 = ((ByteBuf)(_buf)).ReaderIndex;
					cSignBoardCutscene = CSignBoardCutscene.DeserializeCSignBoardCutscene((ByteBuf)(_buf));
					if (!((TableBase<CSignBoardCutscene>)(this)).AddItem((CSignBoardCutscene)(cSignBoardCutscene)))
					{
						goto __obf_state_1874_0;
					}
					goto IL_009a;
				}
			IL_008f:
				goto __obf_state_1874_3;
			IL_009a:
				goto __obf_state_1874_4;


		}

		public override bool AddItem(CSignBoardCutscene item)
		{
			int num = ((item != null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = (_dataMap.TryAdd(((CSignBoardCutscene)(item)).StandByID, item) ? 0 : 3);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(CSignBoardCutscene item)
		{
			int num = ((item != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((!_dataList.Remove(item)) ? 1 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
					_dataMap.Remove(((CSignBoardCutscene)(item)).StandByID);
					return (byte)(1) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			List<CSignBoardCutscene> list = default;
			Func<CSignBoardCutscene, ValueDropdownItem> func = default;
			while (true)
			{
				List<CSignBoardCutscene> list2;
				Func<CSignBoardCutscene, ValueDropdownItem> func2;
				switch (num)
				{
				case 1:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CSignBoardCutscene x) => new ValueDropdownItem(((CSignBoardCutscene)(x)).StandByID + " " + ((CSignBoardCutscene)(x)).DisplayName(), ((CSignBoardCutscene)(x)).StandByID));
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
						return ((IEnumerable<CSignBoardCutscene>)(list)).Select((Func<CSignBoardCutscene, ValueDropdownItem>)(func));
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

		public CSignBoardCutscene GetOrDefault(int key)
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

		public CSignBoardCutscene Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CSignBoardCutscene>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CSignBoardCutscene)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CSignBoardCutscene>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CSignBoardCutscene)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
