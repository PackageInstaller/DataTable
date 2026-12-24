namespace cfg.passiveSkill
{
	public class TBInsightCardLogicCurve : TableBase<CInsightCardLogicCurve>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CInsightCardLogicCurve, ValueDropdownItem> <>9__6_0;

			internal ValueDropdownItem <RefTbDropDown>b__6_0(CInsightCardLogicCurve x)
			{
				return new ValueDropdownItem((((cfg.passiveSkill.CInsightCardLogicCurve)(x)).PassiveId, ((cfg.passiveSkill.CInsightCardLogicCurve)(x)).ArgsName).ToString() + " " + ((cfg.passiveSkill.CInsightCardLogicCurve)(x)).DisplayName(), (((cfg.passiveSkill.CInsightCardLogicCurve)(x)).PassiveId, ((cfg.passiveSkill.CInsightCardLogicCurve)(x)).ArgsName));
			}
		}

		private readonly List<CInsightCardLogicCurve> _dataList;

		private Dictionary<(int, string), CInsightCardLogicCurve> _dataMapUnion;

		public override string NameSpace => "passiveSkill";

		public List<CInsightCardLogicCurve> DataList => _dataList;

		public TBInsightCardLogicCurve(ByteBuf _buf)
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((num2 > 0) ? 2 : 0);
					break;
				case 2:
				{
					CInsightCardLogicCurve item = cfg.passiveSkill.CInsightCardLogicCurve.DeserializeCInsightCardLogicCurve((ByteBuf)(_buf));
					_dataList.Add(item);
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0039;
				}
				default:
					base..ctor();
					_dataList = new List<CInsightCardLogicCurve>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0039;
				case 0:
					{
						_dataMapUnion = new Dictionary<(int, string), CInsightCardLogicCurve>();
						List<CInsightCardLogicCurve>.Enumerator enumerator = _dataList.GetEnumerator();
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
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										return;
									}
									break;
								}
								CInsightCardLogicCurve current = enumerator.Current;
								_dataMapUnion.Add((((cfg.passiveSkill.CInsightCardLogicCurve)(current)).PassiveId, ((cfg.passiveSkill.CInsightCardLogicCurve)(current)).ArgsName), current);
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
					IL_0039:
					num = 1;
					break;
				}
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 0;
			int num3 = default;
			int num2 = default;
			CInsightCardLogicCurve cInsightCardLogicCurve = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num3 = ExprUtility.Subtract((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0025;
				case 1:
					((ByteBuf)(_buf)).ReaderIndex = (num2);
					((cfg.passiveSkill.CInsightCardLogicCurve)(_dataMapUnion[(((cfg.passiveSkill.CInsightCardLogicCurve)(cInsightCardLogicCurve)).PassiveId, ((cfg.passiveSkill.CInsightCardLogicCurve)(cInsightCardLogicCurve)).ArgsName)])).ReDeserialize((ByteBuf)(_buf));
					break;
				case 4:
					if (num3 > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 3;
						continue;
					}
					return;
				default:
					num3 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0025;
				case 3:
					{
						num2 = ((ByteBuf)(_buf)).ReaderIndex;
						cInsightCardLogicCurve = cfg.passiveSkill.CInsightCardLogicCurve.DeserializeCInsightCardLogicCurve((ByteBuf)(_buf));
						if (!((TableBase<cfg.passiveSkill.CInsightCardLogicCurve>)(this)).AddItem((cfg.passiveSkill.CInsightCardLogicCurve)(cInsightCardLogicCurve)))
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_0025:
					num = 4;
					continue;
				}
				num = 2;
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			List<CInsightCardLogicCurve> list = default;
			Func<CInsightCardLogicCurve, ValueDropdownItem> func = default;
			while (true)
			{
				List<CInsightCardLogicCurve> list2;
				Func<CInsightCardLogicCurve, ValueDropdownItem> func2;
				switch (num)
				{
				case 1:
					list2 = list;
					func2 = (<>c.<>9__6_0 = (CInsightCardLogicCurve x) => new ValueDropdownItem((((cfg.passiveSkill.CInsightCardLogicCurve)(x)).PassiveId, ((cfg.passiveSkill.CInsightCardLogicCurve)(x)).ArgsName).ToString() + " " + ((cfg.passiveSkill.CInsightCardLogicCurve)(x)).DisplayName(), (((cfg.passiveSkill.CInsightCardLogicCurve)(x)).PassiveId, ((cfg.passiveSkill.CInsightCardLogicCurve)(x)).ArgsName)));
					goto IL_0057;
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
				case 0:
					{
						return ((IEnumerable<cfg.passiveSkill.CInsightCardLogicCurve>)(list)).Select((Func<cfg.passiveSkill.CInsightCardLogicCurve, ValueDropdownItem>)(func));
					}
					IL_0057:
					func = func2;
					list = list2;
					num = 0;
					break;
				}
			}
		}

		public override bool AddItem(CInsightCardLogicCurve item)
		{
			int num = ((item == null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = (_dataMapUnion.TryAdd((((cfg.passiveSkill.CInsightCardLogicCurve)(item)).PassiveId, ((cfg.passiveSkill.CInsightCardLogicCurve)(item)).ArgsName), item) ? 3 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(CInsightCardLogicCurve item)
		{
			int num = ((item != null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				case 0:
					_dataMapUnion.Remove((((cfg.passiveSkill.CInsightCardLogicCurve)(item)).PassiveId, ((cfg.passiveSkill.CInsightCardLogicCurve)(item)).ArgsName));
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					num = (_dataList.Remove(item) ? 0 : 3);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable GetDataList()
		{
			return _dataList;
		}

		public CInsightCardLogicCurve Get(int passiveId, string argsName)
		{
			switch (0)
			{
			default:
			{
				if (!_dataMapUnion.TryGetValue((passiveId, argsName), out var value))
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
				List<CInsightCardLogicCurve>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.passiveSkill.CInsightCardLogicCurve)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CInsightCardLogicCurve>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.passiveSkill.CInsightCardLogicCurve)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
