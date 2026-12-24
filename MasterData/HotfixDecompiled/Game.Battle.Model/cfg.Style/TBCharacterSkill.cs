namespace cfg.Style
{
	public class TBCharacterSkill : TableBase<CCharacterSkill>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CCharacterSkill, ValueDropdownItem> <>9__6_0;

			internal ValueDropdownItem <RefTbDropDown>b__6_0(CCharacterSkill x)
			{
				return new ValueDropdownItem((((cfg.Style.CCharacterSkill)(x)).ConfigID, ((cfg.Style.CCharacterSkill)(x)).SkillID).ToString() + " " + ((cfg.Style.CCharacterSkill)(x)).DisplayName(), (((cfg.Style.CCharacterSkill)(x)).ConfigID, ((cfg.Style.CCharacterSkill)(x)).SkillID));
			}
		}

		private readonly List<CCharacterSkill> _dataList;

		private Dictionary<(int, int), CCharacterSkill> _dataMapUnion;

		public override string NameSpace => "Style";

		public List<CCharacterSkill> DataList => _dataList;

		public TBCharacterSkill(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					base..ctor();
					_dataList = new List<CCharacterSkill>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0051;
				case 3:
					num = ((num2 <= 0) ? 1 : 2);
					break;
				case 2:
				{
					CCharacterSkill item = cfg.Style.CCharacterSkill.DeserializeCCharacterSkill((ByteBuf)(_buf));
					_dataList.Add(item);
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0051;
				}
				case 1:
					{
						_dataMapUnion = new Dictionary<(int, int), CCharacterSkill>();
						List<CCharacterSkill>.Enumerator enumerator = _dataList.GetEnumerator();
						try
						{
							while (true)
							{
								num = 0;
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
								CCharacterSkill current = enumerator.Current;
								_dataMapUnion.Add((((cfg.Style.CCharacterSkill)(current)).ConfigID, ((cfg.Style.CCharacterSkill)(current)).SkillID), current);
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
					IL_0051:
					num = 3;
					break;
				}
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
			CCharacterSkill cCharacterSkill = default;
						goto __obf_state_1525_default;
			__obf_state_1525_3:
				num3 = ExprUtility.Subtract((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
				goto IL_0044;
			__obf_state_1525_default:
				num3 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0044;
			__obf_state_1525_2:
				((ByteBuf)(_buf)).ReaderIndex = (num2);
				((cfg.Style.CCharacterSkill)(_dataMapUnion[(((cfg.Style.CCharacterSkill)(cCharacterSkill)).ConfigID, ((cfg.Style.CCharacterSkill)(cCharacterSkill)).SkillID)])).ReDeserialize((ByteBuf)(_buf));
				goto IL_00e5;
			__obf_state_1525_1:
				if (num3 <= ExprUtility.Multiply((-1691519837), (0)))
				{
					return;
				}
				goto __obf_state_1525_4;
			__obf_state_1525_4:
				{
					num2 = ((ByteBuf)(_buf)).ReaderIndex;
					cCharacterSkill = cfg.Style.CCharacterSkill.DeserializeCCharacterSkill((ByteBuf)(_buf));
					if (!((TableBase<cfg.Style.CCharacterSkill>)(this)).AddItem((cfg.Style.CCharacterSkill)(cCharacterSkill)))
					{
						goto __obf_state_1525_2;
					}
					goto IL_00e5;
				}
			IL_0044:
				goto __obf_state_1525_1;
			IL_00e5:
				goto __obf_state_1525_3;


		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			Func<CCharacterSkill, ValueDropdownItem> func = default;
			List<CCharacterSkill> list = default;
			while (true)
			{
				List<CCharacterSkill> list2;
				Func<CCharacterSkill, ValueDropdownItem> func2;
				switch (num)
				{
				default:
					list2 = _dataList;
					func2 = <>c.<>9__6_0;
					if (func2 == null)
					{
						func = func2;
						list = list2;
						num = 1;
						break;
					}
					goto IL_0057;
				case 1:
					list2 = list;
					func2 = (<>c.<>9__6_0 = (CCharacterSkill x) => new ValueDropdownItem((((cfg.Style.CCharacterSkill)(x)).ConfigID, ((cfg.Style.CCharacterSkill)(x)).SkillID).ToString() + " " + ((cfg.Style.CCharacterSkill)(x)).DisplayName(), (((cfg.Style.CCharacterSkill)(x)).ConfigID, ((cfg.Style.CCharacterSkill)(x)).SkillID)));
					goto IL_0057;
				case 0:
					{
						return ((IEnumerable<cfg.Style.CCharacterSkill>)(list)).Select((Func<cfg.Style.CCharacterSkill, ValueDropdownItem>)(func));
					}
					IL_0057:
					func = func2;
					list = list2;
					num = 0;
					break;
				}
			}
		}

		public override bool AddItem(CCharacterSkill item)
		{
			int num = ((item == null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((!_dataMapUnion.TryAdd((((cfg.Style.CCharacterSkill)(item)).ConfigID, ((cfg.Style.CCharacterSkill)(item)).SkillID), item)) ? 2 : 3);
					break;
				case 3:
					_dataList.Add(item);
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CCharacterSkill item)
		{
			int num = ((item != null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = (_dataList.Remove(item) ? 0 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
					_dataMapUnion.Remove((((cfg.Style.CCharacterSkill)(item)).ConfigID, ((cfg.Style.CCharacterSkill)(item)).SkillID));
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override IEnumerable GetDataList()
		{
			return _dataList;
		}

		public CCharacterSkill Get(int configID, int SkillID)
		{
			switch (0)
			{
			default:
			{
				if (!_dataMapUnion.TryGetValue((configID, SkillID), out var value))
				{
					return null;
				}
				return value;
			}
			}
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CCharacterSkill>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.Style.CCharacterSkill)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CCharacterSkill>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.Style.CCharacterSkill)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
