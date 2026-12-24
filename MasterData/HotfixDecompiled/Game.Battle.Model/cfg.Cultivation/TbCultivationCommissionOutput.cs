namespace cfg.Cultivation
{
	public class TbCultivationCommissionOutput : TableBase<CCultivationCommissionOutput>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CCultivationCommissionOutput, ValueDropdownItem> <>9__6_0;

			internal ValueDropdownItem <RefTbDropDown>b__6_0(CCultivationCommissionOutput x)
			{
				return new ValueDropdownItem((((cfg.Cultivation.CCultivationCommissionOutput)(x)).ScriptID, ((cfg.Cultivation.CCultivationCommissionOutput)(x)).Difficulty).ToString() + " " + ((cfg.Cultivation.CCultivationCommissionOutput)(x)).DisplayName(), (((cfg.Cultivation.CCultivationCommissionOutput)(x)).ScriptID, ((cfg.Cultivation.CCultivationCommissionOutput)(x)).Difficulty));
			}
		}

		private readonly List<CCultivationCommissionOutput> _dataList;

		private Dictionary<(int, int), CCultivationCommissionOutput> _dataMapUnion;

		public override string NameSpace => "Cultivation";

		public List<CCultivationCommissionOutput> DataList => _dataList;

		public TbCultivationCommissionOutput(ByteBuf _buf)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					base..ctor();
					_dataList = new List<CCultivationCommissionOutput>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_009e;
				case 0:
				{
					CCultivationCommissionOutput item = cfg.Cultivation.CCultivationCommissionOutput.DeserializeCCultivationCommissionOutput((ByteBuf)(_buf));
					_dataList.Add(item);
					num2 = ExprUtility.Subtract((num2), (1));
					goto IL_009e;
				}
				case 1:
					num = ((num2 <= 0) ? 3 : 0);
					break;
				case 3:
					{
						_dataMapUnion = new Dictionary<(int, int), CCultivationCommissionOutput>();
						List<CCultivationCommissionOutput>.Enumerator enumerator = _dataList.GetEnumerator();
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
								CCultivationCommissionOutput current = enumerator.Current;
								_dataMapUnion.Add((((cfg.Cultivation.CCultivationCommissionOutput)(current)).ScriptID, ((cfg.Cultivation.CCultivationCommissionOutput)(current)).Difficulty), current);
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
					IL_009e:
					num = 1;
					break;
				}
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			CCultivationCommissionOutput cCultivationCommissionOutput = default;
			int num2 = default;
						goto __obf_state_1855_default;
			__obf_state_1855_4:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				cCultivationCommissionOutput = cfg.Cultivation.CCultivationCommissionOutput.DeserializeCCultivationCommissionOutput((ByteBuf)(_buf));
				if (!((TableBase<cfg.Cultivation.CCultivationCommissionOutput>)(this)).AddItem((cfg.Cultivation.CCultivationCommissionOutput)(cCultivationCommissionOutput)))
				{
					goto __obf_state_1855_1;
				}
				goto IL_007a;
			__obf_state_1855_2:
				num2 -= 1;
				goto IL_006a;
			__obf_state_1855_default:
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_006a;
			__obf_state_1855_1:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((cfg.Cultivation.CCultivationCommissionOutput)(_dataMapUnion[(((cfg.Cultivation.CCultivationCommissionOutput)(cCultivationCommissionOutput)).ScriptID, ((cfg.Cultivation.CCultivationCommissionOutput)(cCultivationCommissionOutput)).Difficulty)])).ReDeserialize((ByteBuf)(_buf));
				goto IL_007a;
			__obf_state_1855_0:
				{
					if (num2 > ExprUtility.Multiply((-1691519837), (0)))
					{
						goto __obf_state_1855_4;
					}
					return;
				}
			IL_007a:
				goto __obf_state_1855_2;
			IL_006a:
				goto __obf_state_1855_0;


		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			List<CCultivationCommissionOutput> list = default;
			Func<CCultivationCommissionOutput, ValueDropdownItem> func = default;
			while (true)
			{
				List<CCultivationCommissionOutput> list2;
				Func<CCultivationCommissionOutput, ValueDropdownItem> func2;
				switch (num)
				{
				case 0:
					list2 = list;
					func2 = (<>c.<>9__6_0 = (CCultivationCommissionOutput x) => new ValueDropdownItem((((cfg.Cultivation.CCultivationCommissionOutput)(x)).ScriptID, ((cfg.Cultivation.CCultivationCommissionOutput)(x)).Difficulty).ToString() + " " + ((cfg.Cultivation.CCultivationCommissionOutput)(x)).DisplayName(), (((cfg.Cultivation.CCultivationCommissionOutput)(x)).ScriptID, ((cfg.Cultivation.CCultivationCommissionOutput)(x)).Difficulty)));
					goto IL_0057;
				default:
					list2 = _dataList;
					func2 = <>c.<>9__6_0;
					if (func2 == null)
					{
						func = func2;
						list = list2;
						num = 0;
						break;
					}
					goto IL_0057;
				case 2:
					{
						return ((IEnumerable<cfg.Cultivation.CCultivationCommissionOutput>)(list)).Select((Func<cfg.Cultivation.CCultivationCommissionOutput, ValueDropdownItem>)(func));
					}
					IL_0057:
					func = func2;
					list = list2;
					num = 2;
					break;
				}
			}
		}

		public override bool AddItem(CCultivationCommissionOutput item)
		{
			int num = ((item == null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = (_dataMapUnion.TryAdd((((cfg.Cultivation.CCultivationCommissionOutput)(item)).ScriptID, ((cfg.Cultivation.CCultivationCommissionOutput)(item)).Difficulty), item) ? 3 : 2);
					break;
				case 3:
					_dataList.Add(item);
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(CCultivationCommissionOutput item)
		{
			int num = ((item != null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((!_dataList.Remove(item)) ? 3 : 0);
					break;
				case 0:
					_dataMapUnion.Remove((((cfg.Cultivation.CCultivationCommissionOutput)(item)).ScriptID, ((cfg.Cultivation.CCultivationCommissionOutput)(item)).Difficulty));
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

		public CCultivationCommissionOutput Get(int ScriptID, int Difficulty)
		{
			switch (0)
			{
			default:
			{
				if (!_dataMapUnion.TryGetValue((ScriptID, Difficulty), out var value))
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
				List<CCultivationCommissionOutput>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.Cultivation.CCultivationCommissionOutput)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CCultivationCommissionOutput>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.Cultivation.CCultivationCommissionOutput)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
