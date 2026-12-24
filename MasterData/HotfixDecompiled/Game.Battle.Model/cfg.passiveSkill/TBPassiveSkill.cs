namespace cfg.passiveSkill
{
	public class TBPassiveSkill : TableBase<PassiveSkill>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<PassiveSkill, ValueDropdownItem> <>9__6_0;

			internal ValueDropdownItem <RefTbDropDown>b__6_0(PassiveSkill x)
			{
				return new ValueDropdownItem((((cfg.passiveSkill.PassiveSkill)(x)).Id, ((cfg.passiveSkill.PassiveSkill)(x)).Level).ToString() + " " + ((cfg.passiveSkill.PassiveSkill)(x)).DisplayName(), (((cfg.passiveSkill.PassiveSkill)(x)).Id, ((cfg.passiveSkill.PassiveSkill)(x)).Level));
			}
		}

		private readonly List<PassiveSkill> _dataList;

		private Dictionary<(int, int), PassiveSkill> _dataMapUnion;

		public override string NameSpace => "passiveSkill";

		public List<PassiveSkill> DataList => _dataList;

		public TBPassiveSkill(ByteBuf _buf)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((num2 <= 0) ? 3 : 0);
					break;
				default:
					base..ctor();
					_dataList = new List<PassiveSkill>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_006a;
				case 0:
				{
					PassiveSkill item = cfg.passiveSkill.PassiveSkill.DeserializePassiveSkill((ByteBuf)(_buf));
					_dataList.Add(item);
					num2 = ExprUtility.Subtract((num2), (1));
					goto IL_006a;
				}
				case 3:
					{
						_dataMapUnion = new Dictionary<(int, int), PassiveSkill>();
						List<PassiveSkill>.Enumerator enumerator = _dataList.GetEnumerator();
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
								PassiveSkill current = enumerator.Current;
								_dataMapUnion.Add((((cfg.passiveSkill.PassiveSkill)(current)).Id, ((cfg.passiveSkill.PassiveSkill)(current)).Level), current);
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
					IL_006a:
					num = 2;
					break;
				}
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 3;
			int num3 = default;
			int num2 = default;
			PassiveSkill passiveSkill2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num3 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0073;
				case 6:
					num3 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0073;
				case 4:
					if (num2 >= _dataList.Count)
					{
						return;
					}
					num = 1;
					break;
				case 2:
					_dataMapUnion[(((cfg.passiveSkill.PassiveSkill)(passiveSkill2)).Id, ((cfg.passiveSkill.PassiveSkill)(passiveSkill2)).Level)] = passiveSkill2;
					goto IL_00ca;
				case 5:
					passiveSkill2 = cfg.passiveSkill.PassiveSkill.DeserializePassiveSkill((ByteBuf)(_buf));
					if (!((TableBase<cfg.passiveSkill.PassiveSkill>)(this)).AddItem((cfg.passiveSkill.PassiveSkill)(passiveSkill2)))
					{
						num = 2;
						break;
					}
					goto IL_00ca;
				case 7:
					num = ((num3 > ExprUtility.Multiply((-1691519837), (0))) ? 5 : 0);
					break;
				case 0:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00d6;
				case 1:
					{
						PassiveSkill passiveSkill = _dataList[num2];
						_dataList[num2] = _dataMapUnion[(((cfg.passiveSkill.PassiveSkill)(passiveSkill)).Id, ((cfg.passiveSkill.PassiveSkill)(passiveSkill)).Level)];
						num2 += ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_00d6;
					}
					IL_00d6:
					num = 4;
					break;
					IL_0073:
					num = 7;
					break;
					IL_00ca:
					num = 6;
					break;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			Func<PassiveSkill, ValueDropdownItem> func = default;
			List<PassiveSkill> list = default;
			while (true)
			{
				List<PassiveSkill> list2;
				Func<PassiveSkill, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__6_0 = (PassiveSkill x) => new ValueDropdownItem((((cfg.passiveSkill.PassiveSkill)(x)).Id, ((cfg.passiveSkill.PassiveSkill)(x)).Level).ToString() + " " + ((cfg.passiveSkill.PassiveSkill)(x)).DisplayName(), (((cfg.passiveSkill.PassiveSkill)(x)).Id, ((cfg.passiveSkill.PassiveSkill)(x)).Level)));
					goto IL_0057;
				case 2:
					{
						return ((IEnumerable<cfg.passiveSkill.PassiveSkill>)(list)).Select((Func<cfg.passiveSkill.PassiveSkill, ValueDropdownItem>)(func));
					}
					IL_0057:
					func = func2;
					list = list2;
					num = 2;
					break;
				}
			}
		}

		public override bool AddItem(PassiveSkill item)
		{
			int num = ((item == null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 3:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 0:
					num = ((!_dataMapUnion.TryAdd((((cfg.passiveSkill.PassiveSkill)(item)).Id, ((cfg.passiveSkill.PassiveSkill)(item)).Level), item)) ? 2 : 3);
					break;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(PassiveSkill item)
		{
			int num = ((item != null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = (_dataList.Remove(item) ? 1 : 3);
					break;
				case 1:
					_dataMapUnion.Remove((((cfg.passiveSkill.PassiveSkill)(item)).Id, ((cfg.passiveSkill.PassiveSkill)(item)).Level));
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable GetDataList()
		{
			return _dataList;
		}

		public PassiveSkill Get(int id, int level)
		{
			switch (0)
			{
			default:
			{
				if (!_dataMapUnion.TryGetValue((id, level), out var value))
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
				List<PassiveSkill>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.passiveSkill.PassiveSkill)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<PassiveSkill>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.passiveSkill.PassiveSkill)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
