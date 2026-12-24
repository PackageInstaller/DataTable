namespace cfg.talks
{
	public class TbBuffTalk : TableBase<CBuffTalk>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CBuffTalk, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CBuffTalk x)
			{
				return new ValueDropdownItem(((CBuffTalk)(x)).Id + " " + ((CBuffTalk)(x)).DisplayName(), ((CBuffTalk)(x)).Id);
			}
		}

		private readonly Dictionary<int, CBuffTalk> _dataMap;

		private readonly List<CBuffTalk> _dataList;

		public override string NameSpace => "talks";

		public Dictionary<int, CBuffTalk> DataMap => _dataMap;

		public List<CBuffTalk> DataList => _dataList;

		public CBuffTalk this[int key] => _dataMap[key];

		public TbBuffTalk(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1509_default;
			__obf_state_1509_1:
				{
					CBuffTalk cBuffTalk = CBuffTalk.DeserializeCBuffTalk((ByteBuf)(_buf));
					_dataList.Add(cBuffTalk);
					_dataMap.Add(((CBuffTalk)(cBuffTalk)).Id, cBuffTalk);
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_008c;
				}
			__obf_state_1509_default:
				base..ctor();
				_dataMap = new Dictionary<int, CBuffTalk>();
				_dataList = new List<CBuffTalk>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_008c;
			__obf_state_1509_2:
				{
					if (num2 <= 0)
					{
						return;
					}
					goto __obf_state_1509_1;
				}
			IL_008c:
				goto __obf_state_1509_2;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
			CBuffTalk cBuffTalk = default;
						goto __obf_state_1510_default;
			__obf_state_1510_4:
				if (num3 <= 0)
				{
					return;
				}
				goto __obf_state_1510_0;
			__obf_state_1510_3:
				((ByteBuf)(_buf)).ReaderIndex = (num2);
				((CBuffTalk)(_dataMap[((CBuffTalk)(cBuffTalk)).Id])).ReDeserialize((ByteBuf)(_buf));
				goto IL_006f;
			__obf_state_1510_1:
				num3 = ExprUtility.Subtract((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
				goto IL_0038;
			__obf_state_1510_default:
				num3 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0038;
			__obf_state_1510_0:
				{
					num2 = ((ByteBuf)(_buf)).ReaderIndex;
					cBuffTalk = CBuffTalk.DeserializeCBuffTalk((ByteBuf)(_buf));
					if (!((TableBase<CBuffTalk>)(this)).AddItem((CBuffTalk)(cBuffTalk)))
					{
						goto __obf_state_1510_3;
					}
					goto IL_006f;
				}
			IL_0038:
				goto __obf_state_1510_4;
			IL_006f:
				goto __obf_state_1510_1;


		}

		public override bool AddItem(CBuffTalk item)
		{
			int num = ((item != null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 2:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 1:
					num = ((!_dataMap.TryAdd(((CBuffTalk)(item)).Id, item)) ? 3 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CBuffTalk item)
		{
			int num = ((item != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((!_dataList.Remove(item)) ? 2 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					_dataMap.Remove(((CBuffTalk)(item)).Id);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			Func<CBuffTalk, ValueDropdownItem> func = default;
			List<CBuffTalk> list = default;
			while (true)
			{
				List<CBuffTalk> list2;
				Func<CBuffTalk, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CBuffTalk x) => new ValueDropdownItem(((CBuffTalk)(x)).Id + " " + ((CBuffTalk)(x)).DisplayName(), ((CBuffTalk)(x)).Id));
					goto IL_0057;
				case 0:
					{
						return ((IEnumerable<CBuffTalk>)(list)).Select((Func<CBuffTalk, ValueDropdownItem>)(func));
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

		public CBuffTalk GetOrDefault(int key)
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

		public CBuffTalk Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CBuffTalk>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CBuffTalk)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CBuffTalk>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CBuffTalk)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
