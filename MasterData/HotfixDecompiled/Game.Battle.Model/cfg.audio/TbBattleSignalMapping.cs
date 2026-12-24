namespace cfg.audio
{
	public class TbBattleSignalMapping : TableBase<CBattleSignalMapping>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CBattleSignalMapping, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CBattleSignalMapping x)
			{
				return new ValueDropdownItem(((CBattleSignalMapping)(x)).DungeonID + " " + ((CBattleSignalMapping)(x)).DisplayName(), ((CBattleSignalMapping)(x)).DungeonID);
			}
		}

		private readonly Dictionary<int, CBattleSignalMapping> _dataMap;

		private readonly List<CBattleSignalMapping> _dataList;

		public override string NameSpace => "audio";

		public Dictionary<int, CBattleSignalMapping> DataMap => _dataMap;

		public List<CBattleSignalMapping> DataList => _dataList;

		public CBattleSignalMapping this[int key] => _dataMap[key];

		public TbBattleSignalMapping(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1721_default;
			__obf_state_1721_default:
				base..ctor();
				_dataMap = new Dictionary<int, CBattleSignalMapping>();
				_dataList = new List<CBattleSignalMapping>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_001a;
			__obf_state_1721_1:
				if (num2 > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_1721_2;
				}
				return;
			__obf_state_1721_2:
				{
					CBattleSignalMapping cBattleSignalMapping = CBattleSignalMapping.DeserializeCBattleSignalMapping((ByteBuf)(_buf));
					_dataList.Add(cBattleSignalMapping);
					_dataMap.Add(((CBattleSignalMapping)(cBattleSignalMapping)).DungeonID, cBattleSignalMapping);
					num2 -= 1;
					goto IL_001a;
				}
			IL_001a:
				goto __obf_state_1721_1;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 4;
			int num3 = default;
			int num2 = default;
			CBattleSignalMapping cBattleSignalMapping = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num3 = ExprUtility.Subtract((num3), (1));
					break;
				default:
					num3 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 2:
					if (num3 <= 0)
					{
						return;
					}
					num = 0;
					continue;
				case 0:
					num2 = ((ByteBuf)(_buf)).ReaderIndex;
					cBattleSignalMapping = CBattleSignalMapping.DeserializeCBattleSignalMapping((ByteBuf)(_buf));
					if (!((TableBase<CBattleSignalMapping>)(this)).AddItem((CBattleSignalMapping)(cBattleSignalMapping)))
					{
						num = 3;
						continue;
					}
					goto IL_0061;
				case 3:
					{
						((ByteBuf)(_buf)).ReaderIndex = (num2);
						((CBattleSignalMapping)(_dataMap[((CBattleSignalMapping)(cBattleSignalMapping)).DungeonID])).ReDeserialize((ByteBuf)(_buf));
						goto IL_0061;
					}
					IL_0061:
					num = 1;
					continue;
				}
				num = 2;
			}
		}

		public override bool AddItem(CBattleSignalMapping item)
		{
			int num = ((item != null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 1:
					num = (_dataMap.TryAdd(((CBattleSignalMapping)(item)).DungeonID, item) ? 0 : 3);
					break;
				case 0:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CBattleSignalMapping item)
		{
			int num = ((item == null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((!_dataList.Remove(item)) ? 2 : 1);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					_dataMap.Remove(((CBattleSignalMapping)(item)).DungeonID);
					return (byte)(1) != 0;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			Func<CBattleSignalMapping, ValueDropdownItem> func = default;
			List<CBattleSignalMapping> list = default;
			while (true)
			{
				List<CBattleSignalMapping> list2;
				Func<CBattleSignalMapping, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CBattleSignalMapping x) => new ValueDropdownItem(((CBattleSignalMapping)(x)).DungeonID + " " + ((CBattleSignalMapping)(x)).DisplayName(), ((CBattleSignalMapping)(x)).DungeonID));
					goto IL_0057;
				case 0:
					{
						return ((IEnumerable<CBattleSignalMapping>)(list)).Select((Func<CBattleSignalMapping, ValueDropdownItem>)(func));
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

		public CBattleSignalMapping GetOrDefault(int key)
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

		public CBattleSignalMapping Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CBattleSignalMapping>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CBattleSignalMapping)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CBattleSignalMapping>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CBattleSignalMapping)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
