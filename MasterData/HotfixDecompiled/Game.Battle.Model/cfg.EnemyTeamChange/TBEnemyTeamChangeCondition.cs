namespace cfg.EnemyTeamChange
{
	public class TBEnemyTeamChangeCondition : TableBase<CEnemyTeamChangeConditionConf>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CEnemyTeamChangeConditionConf, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CEnemyTeamChangeConditionConf x)
			{
				return new ValueDropdownItem(((CEnemyTeamChangeConditionConf)(x)).Id + " " + ((CEnemyTeamChangeConditionConf)(x)).DisplayName(), ((CEnemyTeamChangeConditionConf)(x)).Id);
			}
		}

		private readonly Dictionary<int, CEnemyTeamChangeConditionConf> _dataMap;

		private readonly List<CEnemyTeamChangeConditionConf> _dataList;

		public override string NameSpace => "EnemyTeamChange";

		public Dictionary<int, CEnemyTeamChangeConditionConf> DataMap => _dataMap;

		public List<CEnemyTeamChangeConditionConf> DataList => _dataList;

		public CEnemyTeamChangeConditionConf this[int key] => _dataMap[key];

		public TBEnemyTeamChangeCondition(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1636_default;
			__obf_state_1636_default:
				base..ctor();
				_dataMap = new Dictionary<int, CEnemyTeamChangeConditionConf>();
				_dataList = new List<CEnemyTeamChangeConditionConf>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_001a;
			__obf_state_1636_1:
				if (num2 <= ExprUtility.Multiply((-1691519837), (0)))
				{
					return;
				}
				goto __obf_state_1636_0;
			__obf_state_1636_0:
				{
					CEnemyTeamChangeConditionConf cEnemyTeamChangeConditionConf = CEnemyTeamChangeConditionConf.DeserializeCEnemyTeamChangeConditionConf((ByteBuf)(_buf));
					_dataList.Add(cEnemyTeamChangeConditionConf);
					_dataMap.Add(((CEnemyTeamChangeConditionConf)(cEnemyTeamChangeConditionConf)).Id, cEnemyTeamChangeConditionConf);
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_001a;
				}
			IL_001a:
				goto __obf_state_1636_1;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
			CEnemyTeamChangeConditionConf cEnemyTeamChangeConditionConf = default;
						goto __obf_state_1637_default;
			__obf_state_1637_0:
				if (num2 <= 0)
				{
					return;
				}
				goto __obf_state_1637_1;
			__obf_state_1637_2:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((CEnemyTeamChangeConditionConf)(_dataMap[((CEnemyTeamChangeConditionConf)(cEnemyTeamChangeConditionConf)).Id])).ReDeserialize((ByteBuf)(_buf));
				goto IL_0043;
			__obf_state_1637_3:
				num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_003b;
			__obf_state_1637_1:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				cEnemyTeamChangeConditionConf = CEnemyTeamChangeConditionConf.DeserializeCEnemyTeamChangeConditionConf((ByteBuf)(_buf));
				if (!((TableBase<CEnemyTeamChangeConditionConf>)(this)).AddItem((CEnemyTeamChangeConditionConf)(cEnemyTeamChangeConditionConf)))
				{
					goto __obf_state_1637_2;
				}
				goto IL_0043;
			__obf_state_1637_default:
				{
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_003b;
				}
			IL_003b:
				goto __obf_state_1637_0;
			IL_0043:
				goto __obf_state_1637_3;


		}

		public override bool AddItem(CEnemyTeamChangeConditionConf item)
		{
			int num = ((item != null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 1:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 2:
					num = ((!_dataMap.TryAdd(((CEnemyTeamChangeConditionConf)(item)).Id, item)) ? 3 : 1);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CEnemyTeamChangeConditionConf item)
		{
			int num = ((item != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((!_dataList.Remove(item)) ? 2 : 1);
					break;
				case 1:
					_dataMap.Remove(((CEnemyTeamChangeConditionConf)(item)).Id);
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			List<CEnemyTeamChangeConditionConf> list = default;
			Func<CEnemyTeamChangeConditionConf, ValueDropdownItem> func = default;
			while (true)
			{
				List<CEnemyTeamChangeConditionConf> list2;
				Func<CEnemyTeamChangeConditionConf, ValueDropdownItem> func2;
				switch (num)
				{
				case 2:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CEnemyTeamChangeConditionConf x) => new ValueDropdownItem(((CEnemyTeamChangeConditionConf)(x)).Id + " " + ((CEnemyTeamChangeConditionConf)(x)).DisplayName(), ((CEnemyTeamChangeConditionConf)(x)).Id));
					goto IL_0057;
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
				case 1:
					{
						return ((IEnumerable<CEnemyTeamChangeConditionConf>)(list)).Select((Func<CEnemyTeamChangeConditionConf, ValueDropdownItem>)(func));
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

		public CEnemyTeamChangeConditionConf GetOrDefault(int key)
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

		public CEnemyTeamChangeConditionConf Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CEnemyTeamChangeConditionConf>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CEnemyTeamChangeConditionConf)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CEnemyTeamChangeConditionConf>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CEnemyTeamChangeConditionConf)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
