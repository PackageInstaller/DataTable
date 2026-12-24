namespace cfg.PresetTeam
{
	public class TBSceneFeatureRandomGroup : TableBase<CSceneFeatureRandomGroup>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CSceneFeatureRandomGroup, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CSceneFeatureRandomGroup x)
			{
				return new ValueDropdownItem(((cfg.PresetTeam.CSceneFeatureRandomGroup)(x)).Id + " " + ((cfg.PresetTeam.CSceneFeatureRandomGroup)(x)).DisplayName(), ((cfg.PresetTeam.CSceneFeatureRandomGroup)(x)).Id);
			}
		}

		private readonly Dictionary<int, CSceneFeatureRandomGroup> _dataMap;

		private readonly List<CSceneFeatureRandomGroup> _dataList;

		public override string NameSpace => "PresetTeam";

		public Dictionary<int, CSceneFeatureRandomGroup> DataMap => _dataMap;

		public List<CSceneFeatureRandomGroup> DataList => _dataList;

		public CSceneFeatureRandomGroup this[int key] => _dataMap[key];

		public TBSceneFeatureRandomGroup(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1585_default;
			__obf_state_1585_2:
				{
					CSceneFeatureRandomGroup cSceneFeatureRandomGroup = cfg.PresetTeam.CSceneFeatureRandomGroup.DeserializeCSceneFeatureRandomGroup((ByteBuf)(_buf));
					_dataList.Add(cSceneFeatureRandomGroup);
					_dataMap.Add(((cfg.PresetTeam.CSceneFeatureRandomGroup)(cSceneFeatureRandomGroup)).Id, cSceneFeatureRandomGroup);
					num2 -= 1;
					goto IL_0059;
				}
			__obf_state_1585_default:
				base..ctor();
				_dataMap = new Dictionary<int, CSceneFeatureRandomGroup>();
				_dataList = new List<CSceneFeatureRandomGroup>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0059;
			__obf_state_1585_1:
				{
					if (num2 <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					goto __obf_state_1585_2;
				}
			IL_0059:
				goto __obf_state_1585_1;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			CSceneFeatureRandomGroup cSceneFeatureRandomGroup = default;
			int num2 = default;
						goto __obf_state_1586_default;
			__obf_state_1586_0:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				cSceneFeatureRandomGroup = cfg.PresetTeam.CSceneFeatureRandomGroup.DeserializeCSceneFeatureRandomGroup((ByteBuf)(_buf));
				if (!((TableBase<cfg.PresetTeam.CSceneFeatureRandomGroup>)(this)).AddItem((cfg.PresetTeam.CSceneFeatureRandomGroup)(cSceneFeatureRandomGroup)))
				{
					goto __obf_state_1586_3;
				}
				goto IL_00b3;
			__obf_state_1586_3:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((cfg.PresetTeam.CSceneFeatureRandomGroup)(_dataMap[((cfg.PresetTeam.CSceneFeatureRandomGroup)(cSceneFeatureRandomGroup)).Id])).ReDeserialize((ByteBuf)(_buf));
				goto IL_00b3;
			__obf_state_1586_2:
				if (num2 <= ExprUtility.Multiply((-1691519837), (0)))
				{
					return;
				}
				goto __obf_state_1586_0;
			__obf_state_1586_1:
				num2 = ExprUtility.Subtract((num2), (1));
				goto IL_0050;
			__obf_state_1586_default:
				{
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0050;
				}
			IL_0050:
				goto __obf_state_1586_2;
			IL_00b3:
				goto __obf_state_1586_1;


		}

		public override bool AddItem(CSceneFeatureRandomGroup item)
		{
			int num = ((item == null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((!_dataMap.TryAdd(((cfg.PresetTeam.CSceneFeatureRandomGroup)(item)).Id, item)) ? 1 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CSceneFeatureRandomGroup item)
		{
			int num = ((item != null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 1:
					_dataMap.Remove(((cfg.PresetTeam.CSceneFeatureRandomGroup)(item)).Id);
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((!_dataList.Remove(item)) ? 2 : 1);
					break;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			Func<CSceneFeatureRandomGroup, ValueDropdownItem> func = default;
			List<CSceneFeatureRandomGroup> list = default;
			while (true)
			{
				List<CSceneFeatureRandomGroup> list2;
				Func<CSceneFeatureRandomGroup, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CSceneFeatureRandomGroup x) => new ValueDropdownItem(((cfg.PresetTeam.CSceneFeatureRandomGroup)(x)).Id + " " + ((cfg.PresetTeam.CSceneFeatureRandomGroup)(x)).DisplayName(), ((cfg.PresetTeam.CSceneFeatureRandomGroup)(x)).Id));
					goto IL_0057;
				case 0:
					{
						return ((IEnumerable<cfg.PresetTeam.CSceneFeatureRandomGroup>)(list)).Select((Func<cfg.PresetTeam.CSceneFeatureRandomGroup, ValueDropdownItem>)(func));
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

		public CSceneFeatureRandomGroup GetOrDefault(int key)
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

		public CSceneFeatureRandomGroup Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CSceneFeatureRandomGroup>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.PresetTeam.CSceneFeatureRandomGroup)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CSceneFeatureRandomGroup>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.PresetTeam.CSceneFeatureRandomGroup)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
