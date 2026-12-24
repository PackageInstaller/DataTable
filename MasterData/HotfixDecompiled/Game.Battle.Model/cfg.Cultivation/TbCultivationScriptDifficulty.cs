namespace cfg.Cultivation
{
	public class TbCultivationScriptDifficulty : TableBase<CCultivationScriptDifficulty>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CCultivationScriptDifficulty, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CCultivationScriptDifficulty x)
			{
				return new ValueDropdownItem(((cfg.Cultivation.CCultivationScriptDifficulty)(x)).ScriptID + " " + ((cfg.Cultivation.CCultivationScriptDifficulty)(x)).DisplayName(), ((cfg.Cultivation.CCultivationScriptDifficulty)(x)).ScriptID);
			}
		}

		private readonly Dictionary<int, CCultivationScriptDifficulty> _dataMap;

		private readonly List<CCultivationScriptDifficulty> _dataList;

		public override string NameSpace => "Cultivation";

		public Dictionary<int, CCultivationScriptDifficulty> DataMap => _dataMap;

		public List<CCultivationScriptDifficulty> DataList => _dataList;

		public CCultivationScriptDifficulty this[int key] => _dataMap[key];

		public TbCultivationScriptDifficulty(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1863_default;
			__obf_state_1863_default:
				base..ctor();
				_dataMap = new Dictionary<int, CCultivationScriptDifficulty>();
				_dataList = new List<CCultivationScriptDifficulty>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_001a;
			__obf_state_1863_1:
				{
					CCultivationScriptDifficulty cCultivationScriptDifficulty = cfg.Cultivation.CCultivationScriptDifficulty.DeserializeCCultivationScriptDifficulty((ByteBuf)(_buf));
					_dataList.Add(cCultivationScriptDifficulty);
					_dataMap.Add(((cfg.Cultivation.CCultivationScriptDifficulty)(cCultivationScriptDifficulty)).ScriptID, cCultivationScriptDifficulty);
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_001a;
				}
			__obf_state_1863_0:
				{
					if (num2 <= 0)
					{
						return;
					}
					goto __obf_state_1863_1;
				}
			IL_001a:
				goto __obf_state_1863_0;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 1;
			int num3 = default;
			int num2 = default;
			CCultivationScriptDifficulty cCultivationScriptDifficulty = default;
			while (true)
			{
				switch (num)
				{
				default:
					num3 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 3:
					((ByteBuf)(_buf)).ReaderIndex = (num2);
					((cfg.Cultivation.CCultivationScriptDifficulty)(_dataMap[((cfg.Cultivation.CCultivationScriptDifficulty)(cCultivationScriptDifficulty)).ScriptID])).ReDeserialize((ByteBuf)(_buf));
					goto IL_006f;
				case 2:
					num3 -= ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				case 4:
					if (num3 > 0)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					{
						num2 = ((ByteBuf)(_buf)).ReaderIndex;
						cCultivationScriptDifficulty = cfg.Cultivation.CCultivationScriptDifficulty.DeserializeCCultivationScriptDifficulty((ByteBuf)(_buf));
						if (!((TableBase<cfg.Cultivation.CCultivationScriptDifficulty>)(this)).AddItem((cfg.Cultivation.CCultivationScriptDifficulty)(cCultivationScriptDifficulty)))
						{
							num = 3;
							continue;
						}
						goto IL_006f;
					}
					IL_006f:
					num = 2;
					continue;
				}
				num = 4;
			}
		}

		public override bool AddItem(CCultivationScriptDifficulty item)
		{
			int num = ((item == null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					num = ((!_dataMap.TryAdd(((cfg.Cultivation.CCultivationScriptDifficulty)(item)).ScriptID, item)) ? 1 : 0);
					break;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CCultivationScriptDifficulty item)
		{
			int num = ((item != null) ? 0 : 1);
			while (true)
			{
				switch (num)
				{
				case 3:
					_dataMap.Remove(((cfg.Cultivation.CCultivationScriptDifficulty)(item)).ScriptID);
					return (byte)(1) != 0;
				case 0:
					num = (_dataList.Remove(item) ? 3 : 2);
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
			Func<CCultivationScriptDifficulty, ValueDropdownItem> func = default;
			List<CCultivationScriptDifficulty> list = default;
			while (true)
			{
				List<CCultivationScriptDifficulty> list2;
				Func<CCultivationScriptDifficulty, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CCultivationScriptDifficulty x) => new ValueDropdownItem(((cfg.Cultivation.CCultivationScriptDifficulty)(x)).ScriptID + " " + ((cfg.Cultivation.CCultivationScriptDifficulty)(x)).DisplayName(), ((cfg.Cultivation.CCultivationScriptDifficulty)(x)).ScriptID));
					goto IL_0057;
				case 1:
					{
						return ((IEnumerable<cfg.Cultivation.CCultivationScriptDifficulty>)(list)).Select((Func<cfg.Cultivation.CCultivationScriptDifficulty, ValueDropdownItem>)(func));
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

		public CCultivationScriptDifficulty GetOrDefault(int key)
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

		public CCultivationScriptDifficulty Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CCultivationScriptDifficulty>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.Cultivation.CCultivationScriptDifficulty)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CCultivationScriptDifficulty>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.Cultivation.CCultivationScriptDifficulty)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
