namespace cfg.passiveSkill
{
	public class TBPSkillShowTips : TableBase<CPSkillShowTips>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CPSkillShowTips, ValueDropdownItem> <>9__6_0;

			internal ValueDropdownItem <RefTbDropDown>b__6_0(CPSkillShowTips x)
			{
				return new ValueDropdownItem((((cfg.passiveSkill.CPSkillShowTips)(x)).NumericSkillId, ((cfg.passiveSkill.CPSkillShowTips)(x)).ShowState).ToString() + " " + ((cfg.passiveSkill.CPSkillShowTips)(x)).DisplayName(), (((cfg.passiveSkill.CPSkillShowTips)(x)).NumericSkillId, ((cfg.passiveSkill.CPSkillShowTips)(x)).ShowState));
			}
		}

		private readonly List<CPSkillShowTips> _dataList;

		private Dictionary<(int, int), CPSkillShowTips> _dataMapUnion;

		public override string NameSpace => "passiveSkill";

		public List<CPSkillShowTips> DataList => _dataList;

		public TBPSkillShowTips(ByteBuf _buf)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					CPSkillShowTips item = cfg.passiveSkill.CPSkillShowTips.DeserializeCPSkillShowTips((ByteBuf)(_buf));
					_dataList.Add(item);
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00a4;
				}
				default:
					base..ctor();
					_dataList = new List<CPSkillShowTips>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_00a4;
				case 0:
					num = ((num2 > 0) ? 2 : 3);
					break;
				case 3:
					{
						_dataMapUnion = new Dictionary<(int, int), CPSkillShowTips>();
						List<CPSkillShowTips>.Enumerator enumerator = _dataList.GetEnumerator();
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
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										return;
									}
									break;
								}
								CPSkillShowTips current = enumerator.Current;
								_dataMapUnion.Add((((cfg.passiveSkill.CPSkillShowTips)(current)).NumericSkillId, ((cfg.passiveSkill.CPSkillShowTips)(current)).ShowState), current);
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
					IL_00a4:
					num = 0;
					break;
				}
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 3;
			int num3 = default;
			int num2 = default;
			CPSkillShowTips cPSkillShowTips = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num3 -= 1;
					break;
				default:
					num3 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 0:
					if (num3 <= 0)
					{
						return;
					}
					num = 4;
					continue;
				case 1:
					((ByteBuf)(_buf)).ReaderIndex = (num2);
					((cfg.passiveSkill.CPSkillShowTips)(_dataMapUnion[(((cfg.passiveSkill.CPSkillShowTips)(cPSkillShowTips)).NumericSkillId, ((cfg.passiveSkill.CPSkillShowTips)(cPSkillShowTips)).ShowState)])).ReDeserialize((ByteBuf)(_buf));
					goto IL_0032;
				case 4:
					{
						num2 = ((ByteBuf)(_buf)).ReaderIndex;
						cPSkillShowTips = cfg.passiveSkill.CPSkillShowTips.DeserializeCPSkillShowTips((ByteBuf)(_buf));
						if (!((TableBase<cfg.passiveSkill.CPSkillShowTips>)(this)).AddItem((cfg.passiveSkill.CPSkillShowTips)(cPSkillShowTips)))
						{
							num = 1;
							continue;
						}
						goto IL_0032;
					}
					IL_0032:
					num = 2;
					continue;
				}
				num = 0;
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			Func<CPSkillShowTips, ValueDropdownItem> func = default;
			List<CPSkillShowTips> list = default;
			while (true)
			{
				List<CPSkillShowTips> list2;
				Func<CPSkillShowTips, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__6_0 = (CPSkillShowTips x) => new ValueDropdownItem((((cfg.passiveSkill.CPSkillShowTips)(x)).NumericSkillId, ((cfg.passiveSkill.CPSkillShowTips)(x)).ShowState).ToString() + " " + ((cfg.passiveSkill.CPSkillShowTips)(x)).DisplayName(), (((cfg.passiveSkill.CPSkillShowTips)(x)).NumericSkillId, ((cfg.passiveSkill.CPSkillShowTips)(x)).ShowState)));
					goto IL_0057;
				case 0:
					{
						return ((IEnumerable<cfg.passiveSkill.CPSkillShowTips>)(list)).Select((Func<cfg.passiveSkill.CPSkillShowTips, ValueDropdownItem>)(func));
					}
					IL_0057:
					func = func2;
					list = list2;
					num = 0;
					break;
				}
			}
		}

		public override bool AddItem(CPSkillShowTips item)
		{
			int num = ((item != null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = (_dataMapUnion.TryAdd((((cfg.passiveSkill.CPSkillShowTips)(item)).NumericSkillId, ((cfg.passiveSkill.CPSkillShowTips)(item)).ShowState), item) ? 0 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(CPSkillShowTips item)
		{
			int num = ((item != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 2:
					_dataMapUnion.Remove((((cfg.passiveSkill.CPSkillShowTips)(item)).NumericSkillId, ((cfg.passiveSkill.CPSkillShowTips)(item)).ShowState));
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((!_dataList.Remove(item)) ? 1 : 2);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override IEnumerable GetDataList()
		{
			return _dataList;
		}

		public CPSkillShowTips Get(int NumericSkillId, int ShowState)
		{
			switch (0)
			{
			default:
			{
				if (!_dataMapUnion.TryGetValue((NumericSkillId, ShowState), out var value))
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
				List<CPSkillShowTips>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.passiveSkill.CPSkillShowTips)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CPSkillShowTips>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.passiveSkill.CPSkillShowTips)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
