namespace cfg.Cultivation
{
	public class TbCultivationRating : TableBase<CCultivationRating>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CCultivationRating, ValueDropdownItem> <>9__10_0;

			internal ValueDropdownItem <RefTbDropDown>b__10_0(CCultivationRating x)
			{
				return new ValueDropdownItem(((cfg.Cultivation.CCultivationRating)(x)).ScriptID + " " + ((cfg.Cultivation.CCultivationRating)(x)).DisplayName(), ((cfg.Cultivation.CCultivationRating)(x)).ScriptID);
			}
		}

		private readonly Dictionary<int, CCultivationRating> _dataMap;

		private readonly List<CCultivationRating> _dataList;

		public override string NameSpace => "Cultivation";

		public Dictionary<int, CCultivationRating> DataMap => _dataMap;

		public List<CCultivationRating> DataList => _dataList;

		public CCultivationRating this[int key] => _dataMap[key];

		public CultivationRating GetRating(int scriptId, int gradeId)
		{
			int num = 2;
			List<CultivationRating> list = default;
			object obj2 = default;
			int num2 = default;
			CCultivationRating cCultivationRating = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 7:
					list = (List<CultivationRating>)obj2;
					if (list != null)
					{
						num = 0;
						continue;
					}
					return null;
				case 4:
					num2 += 1;
					goto IL_00c1;
				case 0:
					num2 = 0;
					goto IL_00c1;
				case 5:
					obj = ((cfg.Cultivation.CCultivationRating)(cCultivationRating)).CultivationRatingList;
					goto IL_00f4;
				case 1:
					if (num2 < list.Count)
					{
						num = 8;
						continue;
					}
					return null;
				case 8:
					num = ((((cfg.Cultivation.CultivationRating)(list[num2])).GradeID != gradeId) ? 4 : 6);
					continue;
				case 6:
					return list[num2];
				case 3:
					{
						obj = null;
						goto IL_00f4;
					}
					IL_00f4:
					obj2 = obj;
					num = 7;
					continue;
					IL_00c1:
					num = 1;
					continue;
				}
				CCultivationRating cCultivationRating2 = ((cfg.Cultivation.TbCultivationRating)(this)).GetOrDefault((scriptId));
				if (cCultivationRating2 == null)
				{
					cCultivationRating = cCultivationRating2;
					num = 3;
				}
				else
				{
					cCultivationRating = cCultivationRating2;
					num = 5;
				}
			}
		}

		public CCultivationRatingStyle GetStyle(int scriptId, int gradeId)
		{
			int num = 1;
			CultivationRating cultivationRating = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ((cfg.Cultivation.TbCultivationRatingStyle)(((Tables)(CfgManager.tables)).TbCultivationRatingStyle)).GetOrDefault((cfg.Cultivation.EMemoryCardGradeType)((int)((cfg.Cultivation.CultivationRating)(cultivationRating)).GradeType));
				}
				cultivationRating = ((cfg.Cultivation.TbCultivationRating)(this)).GetRating((scriptId), (gradeId));
				if (cultivationRating != null)
				{
					num = 0;
					continue;
				}
				return null;
			}
		}

		public TbCultivationRating(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1844_default;
			__obf_state_1844_default:
				base..ctor();
				_dataMap = new Dictionary<int, CCultivationRating>();
				_dataList = new List<CCultivationRating>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_004c;
			__obf_state_1844_0:
				{
					CCultivationRating cCultivationRating = cfg.Cultivation.CCultivationRating.DeserializeCCultivationRating((ByteBuf)(_buf));
					_dataList.Add(cCultivationRating);
					_dataMap.Add(((cfg.Cultivation.CCultivationRating)(cCultivationRating)).ScriptID, cCultivationRating);
					num2 = ExprUtility.Subtract((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_004c;
				}
			__obf_state_1844_1:
				{
					if (num2 > ExprUtility.Multiply((-1691519837), (0)))
					{
						goto __obf_state_1844_0;
					}
					return;
				}
			IL_004c:
				goto __obf_state_1844_1;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
			CCultivationRating cCultivationRating = default;
						goto __obf_state_1845_default;
			__obf_state_1845_default:
				num3 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_00be;
			__obf_state_1845_0:
				if (num3 > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_1845_1;
				}
				return;
			__obf_state_1845_3:
				num3 -= 1;
				goto IL_00be;
			__obf_state_1845_1:
				num2 = ((ByteBuf)(_buf)).ReaderIndex;
				cCultivationRating = cfg.Cultivation.CCultivationRating.DeserializeCCultivationRating((ByteBuf)(_buf));
				if (!((TableBase<cfg.Cultivation.CCultivationRating>)(this)).AddItem((cfg.Cultivation.CCultivationRating)(cCultivationRating)))
				{
					goto __obf_state_1845_2;
				}
				goto IL_00c9;
			__obf_state_1845_2:
				{
					((ByteBuf)(_buf)).ReaderIndex = (num2);
					((cfg.Cultivation.CCultivationRating)(_dataMap[((cfg.Cultivation.CCultivationRating)(cCultivationRating)).ScriptID])).ReDeserialize((ByteBuf)(_buf));
					goto IL_00c9;
				}
			IL_00c9:
				goto __obf_state_1845_3;
			IL_00be:
				goto __obf_state_1845_0;


		}

		public override bool AddItem(CCultivationRating item)
		{
			int num = ((item == null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((!_dataMap.TryAdd(((cfg.Cultivation.CCultivationRating)(item)).ScriptID, item)) ? 1 : 0);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CCultivationRating item)
		{
			int num = ((item == null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 3:
					_dataMap.Remove(((cfg.Cultivation.CCultivationRating)(item)).ScriptID);
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					num = (_dataList.Remove(item) ? 3 : 1);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			Func<CCultivationRating, ValueDropdownItem> func = default;
			List<CCultivationRating> list = default;
			while (true)
			{
				List<CCultivationRating> list2;
				Func<CCultivationRating, ValueDropdownItem> func2;
				switch (num)
				{
				default:
					list2 = _dataList;
					func2 = <>c.<>9__10_0;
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
					func2 = (<>c.<>9__10_0 = (CCultivationRating x) => new ValueDropdownItem(((cfg.Cultivation.CCultivationRating)(x)).ScriptID + " " + ((cfg.Cultivation.CCultivationRating)(x)).DisplayName(), ((cfg.Cultivation.CCultivationRating)(x)).ScriptID));
					goto IL_0057;
				case 1:
					{
						return ((IEnumerable<cfg.Cultivation.CCultivationRating>)(list)).Select((Func<cfg.Cultivation.CCultivationRating, ValueDropdownItem>)(func));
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

		public CCultivationRating GetOrDefault(int key)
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

		public CCultivationRating Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CCultivationRating>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.Cultivation.CCultivationRating)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CCultivationRating>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.Cultivation.CCultivationRating)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
