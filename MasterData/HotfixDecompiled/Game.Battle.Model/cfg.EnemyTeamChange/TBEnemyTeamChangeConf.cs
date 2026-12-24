namespace cfg.EnemyTeamChange
{
	public class TBEnemyTeamChangeConf : TableBase<CEnemyTeamChangeConf>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CEnemyTeamChangeConf, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CEnemyTeamChangeConf x)
			{
				return new ValueDropdownItem(((CEnemyTeamChangeConf)(x)).TeamId + " " + ((CEnemyTeamChangeConf)(x)).DisplayName(), ((CEnemyTeamChangeConf)(x)).TeamId);
			}
		}

		private readonly Dictionary<int, CEnemyTeamChangeConf> _dataMap;

		private readonly List<CEnemyTeamChangeConf> _dataList;

		public override string NameSpace => "EnemyTeamChange";

		public Dictionary<int, CEnemyTeamChangeConf> DataMap => _dataMap;

		public List<CEnemyTeamChangeConf> DataList => _dataList;

		public CEnemyTeamChangeConf this[int key] => _dataMap[key];

		public TBEnemyTeamChangeConf(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1638_default;
			__obf_state_1638_1:
				{
					CEnemyTeamChangeConf cEnemyTeamChangeConf = CEnemyTeamChangeConf.DeserializeCEnemyTeamChangeConf((ByteBuf)(_buf));
					_dataList.Add(cEnemyTeamChangeConf);
					_dataMap.Add(((CEnemyTeamChangeConf)(cEnemyTeamChangeConf)).TeamId, cEnemyTeamChangeConf);
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0022;
				}
			__obf_state_1638_2:
				if (num2 > 0)
				{
					goto __obf_state_1638_1;
				}
				return;
			__obf_state_1638_default:
				{
					base..ctor();
					_dataMap = new Dictionary<int, CEnemyTeamChangeConf>();
					_dataList = new List<CEnemyTeamChangeConf>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0022;
				}
			IL_0022:
				goto __obf_state_1638_2;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			CEnemyTeamChangeConf cEnemyTeamChangeConf = default;
			int num2 = default;
						goto __obf_state_1639_default;
			__obf_state_1639_4:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				cEnemyTeamChangeConf = CEnemyTeamChangeConf.DeserializeCEnemyTeamChangeConf((ByteBuf)(_buf));
				if (!((TableBase<CEnemyTeamChangeConf>)(this)).AddItem((CEnemyTeamChangeConf)(cEnemyTeamChangeConf)))
				{
					goto __obf_state_1639_3;
				}
				goto IL_00a2;
			__obf_state_1639_3:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((CEnemyTeamChangeConf)(_dataMap[((CEnemyTeamChangeConf)(cEnemyTeamChangeConf)).TeamId])).ReDeserialize((ByteBuf)(_buf));
				goto IL_00a2;
			__obf_state_1639_0:
				if (num2 > 0)
				{
					goto __obf_state_1639_4;
				}
				return;
			__obf_state_1639_default:
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0055;
			__obf_state_1639_1:
				{
					num2 = ExprUtility.Subtract((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0055;
				}
			IL_0055:
				goto __obf_state_1639_0;
			IL_00a2:
				goto __obf_state_1639_1;


		}

		public override bool AddItem(CEnemyTeamChangeConf item)
		{
			int num = ((item == null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 2:
					num = ((!_dataMap.TryAdd(((CEnemyTeamChangeConf)(item)).TeamId, item)) ? 0 : 3);
					break;
				case 3:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CEnemyTeamChangeConf item)
		{
			int num = ((item != null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 2:
					num = ((!_dataList.Remove(item)) ? 3 : 1);
					break;
				case 1:
					_dataMap.Remove(((CEnemyTeamChangeConf)(item)).TeamId);
					return (byte)(1) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			Func<CEnemyTeamChangeConf, ValueDropdownItem> func = default;
			List<CEnemyTeamChangeConf> list = default;
			while (true)
			{
				List<CEnemyTeamChangeConf> list2;
				Func<CEnemyTeamChangeConf, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CEnemyTeamChangeConf x) => new ValueDropdownItem(((CEnemyTeamChangeConf)(x)).TeamId + " " + ((CEnemyTeamChangeConf)(x)).DisplayName(), ((CEnemyTeamChangeConf)(x)).TeamId));
					goto IL_0057;
				case 0:
					{
						return ((IEnumerable<CEnemyTeamChangeConf>)(list)).Select((Func<CEnemyTeamChangeConf, ValueDropdownItem>)(func));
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

		public CEnemyTeamChangeConf GetOrDefault(int key)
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

		public CEnemyTeamChangeConf Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CEnemyTeamChangeConf>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CEnemyTeamChangeConf)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CEnemyTeamChangeConf>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CEnemyTeamChangeConf)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
