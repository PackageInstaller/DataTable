namespace cfg.passiveSkill
{
	public class TBPSkillEvent : TableBase<CPSkillEvent>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CPSkillEvent, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CPSkillEvent x)
			{
				return new ValueDropdownItem(((cfg.passiveSkill.CPSkillEvent)(x)).Evt.ToString() + " " + ((cfg.passiveSkill.CPSkillEvent)(x)).DisplayName(), ((cfg.passiveSkill.CPSkillEvent)(x)).Evt);
			}
		}

		private readonly Dictionary<cfg.passive.EPSkillEvent, CPSkillEvent> _dataMap;

		private readonly List<CPSkillEvent> _dataList;

		public override string NameSpace => "passiveSkill";

		public Dictionary<cfg.passive.EPSkillEvent, CPSkillEvent> DataMap => _dataMap;

		public List<CPSkillEvent> DataList => _dataList;

		public CPSkillEvent this[cfg.passive.EPSkillEvent key] => _dataMap[key];

		public TBPSkillEvent(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1976_default;
			__obf_state_1976_default:
				base..ctor();
				_dataMap = new Dictionary<cfg.passive.EPSkillEvent, CPSkillEvent>();
				_dataList = new List<CPSkillEvent>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0054;
			__obf_state_1976_2:
				if (num2 > 0)
				{
					goto __obf_state_1976_0;
				}
				return;
			__obf_state_1976_0:
				{
					CPSkillEvent cPSkillEvent = cfg.passiveSkill.CPSkillEvent.DeserializeCPSkillEvent((ByteBuf)(_buf));
					_dataList.Add(cPSkillEvent);
					_dataMap.Add(((cfg.passiveSkill.CPSkillEvent)(cPSkillEvent)).Evt, cPSkillEvent);
					num2 = ExprUtility.Subtract((num2), (1));
					goto IL_0054;
				}
			IL_0054:
				goto __obf_state_1976_2;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 2;
			int num2 = default;
			int num3 = default;
			CPSkillEvent cPSkillEvent = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 0:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((cfg.passiveSkill.CPSkillEvent)(_dataMap[((cfg.passiveSkill.CPSkillEvent)(cPSkillEvent)).Evt])).ReDeserialize((ByteBuf)(_buf));
					goto IL_00b5;
				case 3:
					num2 -= 1;
					break;
				case 4:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cPSkillEvent = cfg.passiveSkill.CPSkillEvent.DeserializeCPSkillEvent((ByteBuf)(_buf));
					if (!((TableBase<cfg.passiveSkill.CPSkillEvent>)(this)).AddItem((cfg.passiveSkill.CPSkillEvent)(cPSkillEvent)))
					{
						num = 0;
						continue;
					}
					goto IL_00b5;
				case 1:
					{
						if (num2 > 0)
						{
							num = 4;
							continue;
						}
						return;
					}
					IL_00b5:
					num = 3;
					continue;
				}
				num = 1;
			}
		}

		public override bool AddItem(CPSkillEvent item)
		{
			int num = ((item == null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((!_dataMap.TryAdd(((cfg.passiveSkill.CPSkillEvent)(item)).Evt, item)) ? 1 : 2);
					break;
				case 2:
					_dataList.Add(item);
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CPSkillEvent item)
		{
			int num = ((item != null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 2:
					_dataMap.Remove(((cfg.passiveSkill.CPSkillEvent)(item)).Evt);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					num = ((!_dataList.Remove(item)) ? 1 : 2);
					break;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			List<CPSkillEvent> list = default;
			Func<CPSkillEvent, ValueDropdownItem> func = default;
			while (true)
			{
				List<CPSkillEvent> list2;
				Func<CPSkillEvent, ValueDropdownItem> func2;
				switch (num)
				{
				case 1:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CPSkillEvent x) => new ValueDropdownItem(((cfg.passiveSkill.CPSkillEvent)(x)).Evt.ToString() + " " + ((cfg.passiveSkill.CPSkillEvent)(x)).DisplayName(), ((cfg.passiveSkill.CPSkillEvent)(x)).Evt));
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
						return ((IEnumerable<cfg.passiveSkill.CPSkillEvent>)(list)).Select((Func<cfg.passiveSkill.CPSkillEvent, ValueDropdownItem>)(func));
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

		public CPSkillEvent GetOrDefault(cfg.passive.EPSkillEvent key)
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

		public CPSkillEvent Get(cfg.passive.EPSkillEvent key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CPSkillEvent>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.passiveSkill.CPSkillEvent)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CPSkillEvent>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.passiveSkill.CPSkillEvent)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
