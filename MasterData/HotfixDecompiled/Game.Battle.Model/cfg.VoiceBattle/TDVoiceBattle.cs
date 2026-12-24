namespace cfg.VoiceBattle
{
	public class TDVoiceBattle : TableBase<VVoiceBattle>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<VVoiceBattle, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(VVoiceBattle x)
			{
				return new ValueDropdownItem(((VVoiceBattle)(x)).NodeID + " " + ((VVoiceBattle)(x)).DisplayName(), ((VVoiceBattle)(x)).NodeID);
			}
		}

		private readonly Dictionary<int, VVoiceBattle> _dataMap;

		private readonly List<VVoiceBattle> _dataList;

		public override string NameSpace => "VoiceBattle";

		public Dictionary<int, VVoiceBattle> DataMap => _dataMap;

		public List<VVoiceBattle> DataList => _dataList;

		public VVoiceBattle this[int key] => _dataMap[key];

		public TDVoiceBattle(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1491_default;
			__obf_state_1491_default:
				base..ctor();
				_dataMap = new Dictionary<int, VVoiceBattle>();
				_dataList = new List<VVoiceBattle>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_001a;
			__obf_state_1491_0:
				if (num2 <= 0)
				{
					return;
				}
				goto __obf_state_1491_1;
			__obf_state_1491_1:
				{
					VVoiceBattle vVoiceBattle = VVoiceBattle.DeserializeVVoiceBattle((ByteBuf)(_buf));
					_dataList.Add(vVoiceBattle);
					_dataMap.Add(((VVoiceBattle)(vVoiceBattle)).NodeID, vVoiceBattle);
					num2 -= 1;
					goto IL_001a;
				}
			IL_001a:
				goto __obf_state_1491_0;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
			VVoiceBattle vVoiceBattle = default;
						goto __obf_state_1492_default;
			__obf_state_1492_default:
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0077;
			__obf_state_1492_3:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((VVoiceBattle)(_dataMap[((VVoiceBattle)(vVoiceBattle)).NodeID])).ReDeserialize((ByteBuf)(_buf));
				goto IL_0022;
			__obf_state_1492_0:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				vVoiceBattle = VVoiceBattle.DeserializeVVoiceBattle((ByteBuf)(_buf));
				if (!((TableBase<VVoiceBattle>)(this)).AddItem((VVoiceBattle)(vVoiceBattle)))
				{
					goto __obf_state_1492_3;
				}
				goto IL_0022;
			__obf_state_1492_2:
				num2 -= 1;
				goto IL_0077;
			__obf_state_1492_4:
				{
					if (num2 > 0)
					{
						goto __obf_state_1492_0;
					}
					return;
				}
			IL_0077:
				goto __obf_state_1492_4;
			IL_0022:
				goto __obf_state_1492_2;


		}

		public override bool AddItem(VVoiceBattle item)
		{
			int num = ((item == null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = (_dataMap.TryAdd(((VVoiceBattle)(item)).NodeID, item) ? 3 : 1);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(VVoiceBattle item)
		{
			int num = ((item != null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((!_dataList.Remove(item)) ? 3 : 0);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
					_dataMap.Remove(((VVoiceBattle)(item)).NodeID);
					return (byte)(1) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			Func<VVoiceBattle, ValueDropdownItem> func = default;
			List<VVoiceBattle> list = default;
			while (true)
			{
				List<VVoiceBattle> list2;
				Func<VVoiceBattle, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (VVoiceBattle x) => new ValueDropdownItem(((VVoiceBattle)(x)).NodeID + " " + ((VVoiceBattle)(x)).DisplayName(), ((VVoiceBattle)(x)).NodeID));
					goto IL_0057;
				case 2:
					{
						return ((IEnumerable<VVoiceBattle>)(list)).Select((Func<VVoiceBattle, ValueDropdownItem>)(func));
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

		public VVoiceBattle GetOrDefault(int key)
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

		public VVoiceBattle Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<VVoiceBattle>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((VVoiceBattle)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<VVoiceBattle>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((VVoiceBattle)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
