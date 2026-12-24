namespace cfg.skill
{
	public class TbDamageDefine : TableBase<CDamageDefine>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CDamageDefine, ValueDropdownItem> <>9__6_0;

			internal ValueDropdownItem <RefTbDropDown>b__6_0(CDamageDefine x)
			{
				return new ValueDropdownItem((((cfg.skill.CDamageDefine)(x)).Id, ((cfg.skill.CDamageDefine)(x)).Style).ToString() + " " + ((cfg.skill.CDamageDefine)(x)).DisplayName(), (((cfg.skill.CDamageDefine)(x)).Id, ((cfg.skill.CDamageDefine)(x)).Style));
			}
		}

		private readonly List<CDamageDefine> _dataList;

		private Dictionary<(int, int), CDamageDefine> _dataMapUnion;

		public override string NameSpace => "skill";

		public List<CDamageDefine> DataList => _dataList;

		public TbDamageDefine(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((num2 <= 0) ? 1 : 2);
					break;
				case 2:
				{
					CDamageDefine item = cfg.skill.CDamageDefine.DeserializeCDamageDefine((ByteBuf)(_buf));
					_dataList.Add(item);
					num2 -= 1;
					goto IL_0039;
				}
				default:
					base..ctor();
					_dataList = new List<CDamageDefine>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0039;
				case 1:
					{
						_dataMapUnion = new Dictionary<(int, int), CDamageDefine>();
						List<CDamageDefine>.Enumerator enumerator = _dataList.GetEnumerator();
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
								CDamageDefine current = enumerator.Current;
								_dataMapUnion.Add((((cfg.skill.CDamageDefine)(current)).Id, ((cfg.skill.CDamageDefine)(current)).Style), current);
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
					num = 3;
					break;
				}
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 4;
			int num2 = default;
			int num3 = default;
			CDamageDefine cDamageDefine = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (num2 <= 0)
					{
						return;
					}
					num = 2;
					continue;
				case 1:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((cfg.skill.CDamageDefine)(_dataMapUnion[(((cfg.skill.CDamageDefine)(cDamageDefine)).Id, ((cfg.skill.CDamageDefine)(cDamageDefine)).Style)])).ReDeserialize((ByteBuf)(_buf));
					goto IL_00d3;
				case 3:
					num2 -= 1;
					break;
				case 2:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cDamageDefine = cfg.skill.CDamageDefine.DeserializeCDamageDefine((ByteBuf)(_buf));
					if (!((TableBase<cfg.skill.CDamageDefine>)(this)).AddItem((cfg.skill.CDamageDefine)(cDamageDefine)))
					{
						num = 1;
						continue;
					}
					goto IL_00d3;
				default:
					{
						num2 = ((ByteBuf)(_buf)).ReadSize();
						break;
					}
					IL_00d3:
					num = 3;
					continue;
				}
				num = 0;
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			List<CDamageDefine> list = default;
			Func<CDamageDefine, ValueDropdownItem> func = default;
			while (true)
			{
				List<CDamageDefine> list2;
				Func<CDamageDefine, ValueDropdownItem> func2;
				switch (num)
				{
				case 1:
					list2 = list;
					func2 = (<>c.<>9__6_0 = (CDamageDefine x) => new ValueDropdownItem((((cfg.skill.CDamageDefine)(x)).Id, ((cfg.skill.CDamageDefine)(x)).Style).ToString() + " " + ((cfg.skill.CDamageDefine)(x)).DisplayName(), (((cfg.skill.CDamageDefine)(x)).Id, ((cfg.skill.CDamageDefine)(x)).Style)));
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
				case 2:
					{
						return ((IEnumerable<cfg.skill.CDamageDefine>)(list)).Select((Func<cfg.skill.CDamageDefine, ValueDropdownItem>)(func));
					}
					IL_0057:
					func = func2;
					list = list2;
					num = 2;
					break;
				}
			}
		}

		public override bool AddItem(CDamageDefine item)
		{
			int num = ((item == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 2:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = (_dataMapUnion.TryAdd((((cfg.skill.CDamageDefine)(item)).Id, ((cfg.skill.CDamageDefine)(item)).Style), item) ? 2 : 1);
					break;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CDamageDefine item)
		{
			int num = ((item != null) ? 0 : 1);
			while (true)
			{
				switch (num)
				{
				case 3:
					_dataMapUnion.Remove((((cfg.skill.CDamageDefine)(item)).Id, ((cfg.skill.CDamageDefine)(item)).Style));
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					num = (_dataList.Remove(item) ? 3 : 2);
					break;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable GetDataList()
		{
			return _dataList;
		}

		public CDamageDefine Get(int Id, int Style)
		{
			switch (0)
			{
			default:
			{
				if (!_dataMapUnion.TryGetValue((Id, Style), out var value))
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
				List<CDamageDefine>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.skill.CDamageDefine)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CDamageDefine>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.skill.CDamageDefine)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
