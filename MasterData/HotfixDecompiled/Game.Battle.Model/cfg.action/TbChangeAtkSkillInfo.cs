namespace cfg.action
{
	public class TbChangeAtkSkillInfo : TableBase<CChangeAtkSkillInfo>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CChangeAtkSkillInfo, ValueDropdownItem> <>9__6_0;

			internal ValueDropdownItem <RefTbDropDown>b__6_0(CChangeAtkSkillInfo x)
			{
				return new ValueDropdownItem((((CChangeAtkSkillInfo)(x)).Id, ((CChangeAtkSkillInfo)(x)).ChangeID).ToString() + " " + ((CChangeAtkSkillInfo)(x)).DisplayName(), (((CChangeAtkSkillInfo)(x)).Id, ((CChangeAtkSkillInfo)(x)).ChangeID));
			}
		}

		private readonly List<CChangeAtkSkillInfo> _dataList;

		private Dictionary<(int, int), CChangeAtkSkillInfo> _dataMapUnion;

		public override string NameSpace => "action";

		public List<CChangeAtkSkillInfo> DataList => _dataList;

		public TbChangeAtkSkillInfo(ByteBuf _buf)
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					CChangeAtkSkillInfo item = CChangeAtkSkillInfo.DeserializeCChangeAtkSkillInfo((ByteBuf)(_buf));
					_dataList.Add(item);
					num2 -= 1;
					goto IL_009b;
				}
				default:
					base..ctor();
					_dataList = new List<CChangeAtkSkillInfo>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_009b;
				case 2:
					num = ((num2 > ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					break;
				case 0:
					{
						_dataMapUnion = new Dictionary<(int, int), CChangeAtkSkillInfo>();
						List<CChangeAtkSkillInfo>.Enumerator enumerator = _dataList.GetEnumerator();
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
								CChangeAtkSkillInfo current = enumerator.Current;
								_dataMapUnion.Add((((CChangeAtkSkillInfo)(current)).Id, ((CChangeAtkSkillInfo)(current)).ChangeID), current);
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
					IL_009b:
					num = 2;
					break;
				}
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
			CChangeAtkSkillInfo cChangeAtkSkillInfo = default;
						goto __obf_state_1896_default;
			__obf_state_1896_0:
				if (num3 <= ExprUtility.Multiply((-1691519837), (0)))
				{
					return;
				}
				goto __obf_state_1896_3;
			__obf_state_1896_default:
				num3 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_006c;
			__obf_state_1896_1:
				num3 -= 1;
				goto IL_006c;
			__obf_state_1896_3:
				num2 = ((ByteBuf)(_buf)).ReaderIndex;
				cChangeAtkSkillInfo = CChangeAtkSkillInfo.DeserializeCChangeAtkSkillInfo((ByteBuf)(_buf));
				if (!((TableBase<CChangeAtkSkillInfo>)(this)).AddItem((CChangeAtkSkillInfo)(cChangeAtkSkillInfo)))
				{
					goto __obf_state_1896_4;
				}
				goto IL_0022;
			__obf_state_1896_4:
				{
					((ByteBuf)(_buf)).ReaderIndex = (num2);
					((CChangeAtkSkillInfo)(_dataMapUnion[(((CChangeAtkSkillInfo)(cChangeAtkSkillInfo)).Id, ((CChangeAtkSkillInfo)(cChangeAtkSkillInfo)).ChangeID)])).ReDeserialize((ByteBuf)(_buf));
					goto IL_0022;
				}
			IL_0022:
				goto __obf_state_1896_1;
			IL_006c:
				goto __obf_state_1896_0;


		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			List<CChangeAtkSkillInfo> list = default;
			Func<CChangeAtkSkillInfo, ValueDropdownItem> func = default;
			while (true)
			{
				List<CChangeAtkSkillInfo> list2;
				Func<CChangeAtkSkillInfo, ValueDropdownItem> func2;
				switch (num)
				{
				case 2:
					list2 = list;
					func2 = (<>c.<>9__6_0 = (CChangeAtkSkillInfo x) => new ValueDropdownItem((((CChangeAtkSkillInfo)(x)).Id, ((CChangeAtkSkillInfo)(x)).ChangeID).ToString() + " " + ((CChangeAtkSkillInfo)(x)).DisplayName(), (((CChangeAtkSkillInfo)(x)).Id, ((CChangeAtkSkillInfo)(x)).ChangeID)));
					goto IL_0057;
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
				case 1:
					{
						return ((IEnumerable<CChangeAtkSkillInfo>)(list)).Select((Func<CChangeAtkSkillInfo, ValueDropdownItem>)(func));
					}
					IL_0057:
					func = func2;
					list = list2;
					num = 1;
					break;
				}
			}
		}

		public override bool AddItem(CChangeAtkSkillInfo item)
		{
			int num = ((item != null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((!_dataMapUnion.TryAdd((((CChangeAtkSkillInfo)(item)).Id, ((CChangeAtkSkillInfo)(item)).ChangeID), item)) ? 3 : 0);
					break;
				case 0:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CChangeAtkSkillInfo item)
		{
			int num = ((item != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((!_dataList.Remove(item)) ? 2 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					_dataMapUnion.Remove((((CChangeAtkSkillInfo)(item)).Id, ((CChangeAtkSkillInfo)(item)).ChangeID));
					return (byte)(1) != 0;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable GetDataList()
		{
			return _dataList;
		}

		public CChangeAtkSkillInfo Get(int id, int changeID)
		{
			switch (0)
			{
			default:
			{
				if (!_dataMapUnion.TryGetValue((id, changeID), out var value))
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
				List<CChangeAtkSkillInfo>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CChangeAtkSkillInfo)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CChangeAtkSkillInfo>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CChangeAtkSkillInfo)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
