namespace cfg.Cultivation
{
	public class TbInquiryTask : TableBase<CInquiryTask>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CInquiryTask, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CInquiryTask x)
			{
				return new ValueDropdownItem(((cfg.Cultivation.CInquiryTask)(x)).TaskID + " " + ((cfg.Cultivation.CInquiryTask)(x)).DisplayName(), ((cfg.Cultivation.CInquiryTask)(x)).TaskID);
			}
		}

		private readonly Dictionary<int, CInquiryTask> _dataMap;

		private readonly List<CInquiryTask> _dataList;

		public override string NameSpace => "Cultivation";

		public Dictionary<int, CInquiryTask> DataMap => _dataMap;

		public List<CInquiryTask> DataList => _dataList;

		public CInquiryTask this[int key] => _dataMap[key];

		public TbInquiryTask(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1870_default;
			__obf_state_1870_2:
				{
					CInquiryTask cInquiryTask = cfg.Cultivation.CInquiryTask.DeserializeCInquiryTask((ByteBuf)(_buf));
					_dataList.Add(cInquiryTask);
					_dataMap.Add(((cfg.Cultivation.CInquiryTask)(cInquiryTask)).TaskID, cInquiryTask);
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00ad;
				}
			__obf_state_1870_default:
				base..ctor();
				_dataMap = new Dictionary<int, CInquiryTask>();
				_dataList = new List<CInquiryTask>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_00ad;
			__obf_state_1870_1:
				{
					if (num2 <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					goto __obf_state_1870_2;
				}
			IL_00ad:
				goto __obf_state_1870_1;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			CInquiryTask cInquiryTask = default;
			int num2 = default;
						goto __obf_state_1871_default;
			__obf_state_1871_2:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				cInquiryTask = cfg.Cultivation.CInquiryTask.DeserializeCInquiryTask((ByteBuf)(_buf));
				if (!((TableBase<cfg.Cultivation.CInquiryTask>)(this)).AddItem((cfg.Cultivation.CInquiryTask)(cInquiryTask)))
				{
					goto __obf_state_1871_0;
				}
				goto IL_0079;
			__obf_state_1871_default:
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_008c;
			__obf_state_1871_1:
				num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_008c;
			__obf_state_1871_0:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((cfg.Cultivation.CInquiryTask)(_dataMap[((cfg.Cultivation.CInquiryTask)(cInquiryTask)).TaskID])).ReDeserialize((ByteBuf)(_buf));
				goto IL_0079;
			__obf_state_1871_3:
				{
					if (num2 > ExprUtility.Multiply((-1691519837), (0)))
					{
						goto __obf_state_1871_2;
					}
					return;
				}
			IL_0079:
				goto __obf_state_1871_1;
			IL_008c:
				goto __obf_state_1871_3;


		}

		public override bool AddItem(CInquiryTask item)
		{
			int num = ((item != null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((!_dataMap.TryAdd(((cfg.Cultivation.CInquiryTask)(item)).TaskID, item)) ? 3 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CInquiryTask item)
		{
			int num = ((item == null) ? 3 : 2);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((!_dataList.Remove(item)) ? 1 : 0);
					break;
				case 0:
					_dataMap.Remove(((cfg.Cultivation.CInquiryTask)(item)).TaskID);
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
			Func<CInquiryTask, ValueDropdownItem> func = default;
			List<CInquiryTask> list = default;
			while (true)
			{
				List<CInquiryTask> list2;
				Func<CInquiryTask, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CInquiryTask x) => new ValueDropdownItem(((cfg.Cultivation.CInquiryTask)(x)).TaskID + " " + ((cfg.Cultivation.CInquiryTask)(x)).DisplayName(), ((cfg.Cultivation.CInquiryTask)(x)).TaskID));
					goto IL_0057;
				case 2:
					{
						return ((IEnumerable<cfg.Cultivation.CInquiryTask>)(list)).Select((Func<cfg.Cultivation.CInquiryTask, ValueDropdownItem>)(func));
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

		public CInquiryTask GetOrDefault(int key)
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

		public CInquiryTask Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CInquiryTask>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.Cultivation.CInquiryTask)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CInquiryTask>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.Cultivation.CInquiryTask)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
