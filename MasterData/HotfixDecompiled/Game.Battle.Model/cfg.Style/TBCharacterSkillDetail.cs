namespace cfg.Style
{
	public class TBCharacterSkillDetail : TableBase<CCharacterSkillDetail>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CCharacterSkillDetail, ValueDropdownItem> <>9__6_0;

			internal ValueDropdownItem <RefTbDropDown>b__6_0(CCharacterSkillDetail x)
			{
				return new ValueDropdownItem((((CCharacterSkillDetail)(x)).ConfigID, ((CCharacterSkillDetail)(x)).SkillID, ((CCharacterSkillDetail)(x)).Level).ToString() + " " + ((CCharacterSkillDetail)(x)).DisplayName(), (((CCharacterSkillDetail)(x)).ConfigID, ((CCharacterSkillDetail)(x)).SkillID, ((CCharacterSkillDetail)(x)).Level));
			}
		}

		private readonly List<CCharacterSkillDetail> _dataList;

		private Dictionary<(int, int, int), CCharacterSkillDetail> _dataMapUnion;

		public override string NameSpace => "Style";

		public List<CCharacterSkillDetail> DataList => _dataList;

		public TBCharacterSkillDetail(ByteBuf _buf)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					CCharacterSkillDetail item = CCharacterSkillDetail.DeserializeCCharacterSkillDetail((ByteBuf)(_buf));
					_dataList.Add(item);
					num2 = ExprUtility.Subtract((num2), (1));
					goto IL_0051;
				}
				case 2:
					num = ((num2 > 0) ? 0 : 3);
					break;
				default:
					base..ctor();
					_dataList = new List<CCharacterSkillDetail>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0051;
				case 3:
					{
						_dataMapUnion = new Dictionary<(int, int, int), CCharacterSkillDetail>();
						List<CCharacterSkillDetail>.Enumerator enumerator = _dataList.GetEnumerator();
						try
						{
							while (true)
							{
								num = 1;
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
								CCharacterSkillDetail current = enumerator.Current;
								_dataMapUnion.Add((((CCharacterSkillDetail)(current)).ConfigID, ((CCharacterSkillDetail)(current)).SkillID, ((CCharacterSkillDetail)(current)).Level), current);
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
					num = 2;
					break;
				}
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			CCharacterSkillDetail cCharacterSkillDetail = default;
			int num2 = default;
						goto __obf_state_1526_default;
			__obf_state_1526_0:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				cCharacterSkillDetail = CCharacterSkillDetail.DeserializeCCharacterSkillDetail((ByteBuf)(_buf));
				if (!((TableBase<CCharacterSkillDetail>)(this)).AddItem((CCharacterSkillDetail)(cCharacterSkillDetail)))
				{
					goto __obf_state_1526_1;
				}
				goto IL_00d4;
			__obf_state_1526_1:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((CCharacterSkillDetail)(_dataMapUnion[(((CCharacterSkillDetail)(cCharacterSkillDetail)).ConfigID, ((CCharacterSkillDetail)(cCharacterSkillDetail)).SkillID, ((CCharacterSkillDetail)(cCharacterSkillDetail)).Level)])).ReDeserialize((ByteBuf)(_buf));
				goto IL_00d4;
			__obf_state_1526_2:
				num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_00c9;
			__obf_state_1526_default:
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_00c9;
			__obf_state_1526_4:
				{
					if (num2 > 0)
					{
						goto __obf_state_1526_0;
					}
					return;
				}
			IL_00d4:
				goto __obf_state_1526_2;
			IL_00c9:
				goto __obf_state_1526_4;


		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			Func<CCharacterSkillDetail, ValueDropdownItem> func = default;
			List<CCharacterSkillDetail> list = default;
			while (true)
			{
				List<CCharacterSkillDetail> list2;
				Func<CCharacterSkillDetail, ValueDropdownItem> func2;
				switch (num)
				{
				default:
					list2 = _dataList;
					func2 = <>c.<>9__6_0;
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
					func2 = (<>c.<>9__6_0 = (CCharacterSkillDetail x) => new ValueDropdownItem((((CCharacterSkillDetail)(x)).ConfigID, ((CCharacterSkillDetail)(x)).SkillID, ((CCharacterSkillDetail)(x)).Level).ToString() + " " + ((CCharacterSkillDetail)(x)).DisplayName(), (((CCharacterSkillDetail)(x)).ConfigID, ((CCharacterSkillDetail)(x)).SkillID, ((CCharacterSkillDetail)(x)).Level)));
					goto IL_0057;
				case 0:
					{
						return ((IEnumerable<CCharacterSkillDetail>)(list)).Select((Func<CCharacterSkillDetail, ValueDropdownItem>)(func));
					}
					IL_0057:
					func = func2;
					list = list2;
					num = 0;
					break;
				}
			}
		}

		public override bool AddItem(CCharacterSkillDetail item)
		{
			int num = ((item != null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 1:
					num = (_dataMapUnion.TryAdd((((CCharacterSkillDetail)(item)).ConfigID, ((CCharacterSkillDetail)(item)).SkillID, ((CCharacterSkillDetail)(item)).Level), item) ? 2 : 3);
					break;
				case 2:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(CCharacterSkillDetail item)
		{
			int num = ((item == null) ? 3 : 2);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((!_dataList.Remove(item)) ? 1 : 0);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					_dataMapUnion.Remove((((CCharacterSkillDetail)(item)).ConfigID, ((CCharacterSkillDetail)(item)).SkillID, ((CCharacterSkillDetail)(item)).Level));
					return (byte)(1) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override IEnumerable GetDataList()
		{
			return _dataList;
		}

		public CCharacterSkillDetail Get(int configID, int SkillID, int Level)
		{
			switch (0)
			{
			default:
			{
				if (!_dataMapUnion.TryGetValue((configID, SkillID, Level), out var value))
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
				List<CCharacterSkillDetail>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CCharacterSkillDetail)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CCharacterSkillDetail>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CCharacterSkillDetail)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
