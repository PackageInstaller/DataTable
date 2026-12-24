namespace cfg.Cultivation
{
	public class TbCultivationScheduleDifficulty : TableBase<CCultivationScheduleDifficulty>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CCultivationScheduleDifficulty, ValueDropdownItem> <>9__6_0;

			internal ValueDropdownItem <RefTbDropDown>b__6_0(CCultivationScheduleDifficulty x)
			{
				return new ValueDropdownItem((((cfg.Cultivation.CCultivationScheduleDifficulty)(x)).ID, ((cfg.Cultivation.CCultivationScheduleDifficulty)(x)).Difficulty).ToString() + " " + ((cfg.Cultivation.CCultivationScheduleDifficulty)(x)).DisplayName(), (((cfg.Cultivation.CCultivationScheduleDifficulty)(x)).ID, ((cfg.Cultivation.CCultivationScheduleDifficulty)(x)).Difficulty));
			}
		}

		private readonly List<CCultivationScheduleDifficulty> _dataList;

		private Dictionary<(int, int), CCultivationScheduleDifficulty> _dataMapUnion;

		public override string NameSpace => "Cultivation";

		public List<CCultivationScheduleDifficulty> DataList => _dataList;

		public TbCultivationScheduleDifficulty(ByteBuf _buf)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					CCultivationScheduleDifficulty item = cfg.Cultivation.CCultivationScheduleDifficulty.DeserializeCCultivationScheduleDifficulty((ByteBuf)(_buf));
					_dataList.Add(item);
					num2 -= 1;
					goto IL_008c;
				}
				default:
					base..ctor();
					_dataList = new List<CCultivationScheduleDifficulty>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_008c;
				case 2:
					num = ((num2 <= 0) ? 3 : 0);
					break;
				case 3:
					{
						_dataMapUnion = new Dictionary<(int, int), CCultivationScheduleDifficulty>();
						List<CCultivationScheduleDifficulty>.Enumerator enumerator = _dataList.GetEnumerator();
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
								CCultivationScheduleDifficulty current = enumerator.Current;
								_dataMapUnion.Add((((cfg.Cultivation.CCultivationScheduleDifficulty)(current)).ID, ((cfg.Cultivation.CCultivationScheduleDifficulty)(current)).Difficulty), current);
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
					IL_008c:
					num = 2;
					break;
				}
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
			CCultivationScheduleDifficulty cCultivationScheduleDifficulty = default;
						goto __obf_state_1860_default;
			__obf_state_1860_4:
				num2 = ExprUtility.Subtract((num2), (1));
				goto IL_0081;
			__obf_state_1860_default:
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0081;
			__obf_state_1860_0:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				cCultivationScheduleDifficulty = cfg.Cultivation.CCultivationScheduleDifficulty.DeserializeCCultivationScheduleDifficulty((ByteBuf)(_buf));
				if (!((TableBase<cfg.Cultivation.CCultivationScheduleDifficulty>)(this)).AddItem((cfg.Cultivation.CCultivationScheduleDifficulty)(cCultivationScheduleDifficulty)))
				{
					goto __obf_state_1860_2;
				}
				goto IL_00d6;
			__obf_state_1860_2:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((cfg.Cultivation.CCultivationScheduleDifficulty)(_dataMapUnion[(((cfg.Cultivation.CCultivationScheduleDifficulty)(cCultivationScheduleDifficulty)).ID, ((cfg.Cultivation.CCultivationScheduleDifficulty)(cCultivationScheduleDifficulty)).Difficulty)])).ReDeserialize((ByteBuf)(_buf));
				goto IL_00d6;
			__obf_state_1860_1:
				{
					if (num2 > 0)
					{
						goto __obf_state_1860_0;
					}
					return;
				}
			IL_0081:
				goto __obf_state_1860_1;
			IL_00d6:
				goto __obf_state_1860_4;


		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			Func<CCultivationScheduleDifficulty, ValueDropdownItem> func = default;
			List<CCultivationScheduleDifficulty> list = default;
			while (true)
			{
				List<CCultivationScheduleDifficulty> list2;
				Func<CCultivationScheduleDifficulty, ValueDropdownItem> func2;
				switch (num)
				{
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
				case 0:
					list2 = list;
					func2 = (<>c.<>9__6_0 = (CCultivationScheduleDifficulty x) => new ValueDropdownItem((((cfg.Cultivation.CCultivationScheduleDifficulty)(x)).ID, ((cfg.Cultivation.CCultivationScheduleDifficulty)(x)).Difficulty).ToString() + " " + ((cfg.Cultivation.CCultivationScheduleDifficulty)(x)).DisplayName(), (((cfg.Cultivation.CCultivationScheduleDifficulty)(x)).ID, ((cfg.Cultivation.CCultivationScheduleDifficulty)(x)).Difficulty)));
					goto IL_0057;
				case 2:
					{
						return ((IEnumerable<cfg.Cultivation.CCultivationScheduleDifficulty>)(list)).Select((Func<cfg.Cultivation.CCultivationScheduleDifficulty, ValueDropdownItem>)(func));
					}
					IL_0057:
					func = func2;
					list = list2;
					num = 2;
					break;
				}
			}
		}

		public override bool AddItem(CCultivationScheduleDifficulty item)
		{
			int num = ((item != null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = (_dataMapUnion.TryAdd((((cfg.Cultivation.CCultivationScheduleDifficulty)(item)).ID, ((cfg.Cultivation.CCultivationScheduleDifficulty)(item)).Difficulty), item) ? 0 : 1);
					break;
				case 0:
					_dataList.Add(item);
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CCultivationScheduleDifficulty item)
		{
			int num = ((item == null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((!_dataList.Remove(item)) ? 1 : 0);
					break;
				case 0:
					_dataMapUnion.Remove((((cfg.Cultivation.CCultivationScheduleDifficulty)(item)).ID, ((cfg.Cultivation.CCultivationScheduleDifficulty)(item)).Difficulty));
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override IEnumerable GetDataList()
		{
			return _dataList;
		}

		public CCultivationScheduleDifficulty Get(int ID, int Difficulty)
		{
			switch (0)
			{
			default:
			{
				if (!_dataMapUnion.TryGetValue((ID, Difficulty), out var value))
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
				List<CCultivationScheduleDifficulty>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.Cultivation.CCultivationScheduleDifficulty)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CCultivationScheduleDifficulty>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.Cultivation.CCultivationScheduleDifficulty)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
