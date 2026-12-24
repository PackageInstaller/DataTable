namespace cfg.action
{
	public class TbChangeDef : TableBase<CChangeDef>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CChangeDef, ValueDropdownItem> <>9__6_0;

			internal ValueDropdownItem <RefTbDropDown>b__6_0(CChangeDef x)
			{
				return new ValueDropdownItem((((CChangeSkill)(x)).OwnerID, ((CChangeSkill)(x)).Id).ToString() + " " + ((CChangeDef)(x)).DisplayName(), (((CChangeSkill)(x)).OwnerID, ((CChangeSkill)(x)).Id));
			}
		}

		private readonly List<CChangeDef> _dataList;

		private Dictionary<(int, int), CChangeDef> _dataMapUnion;

		public override string NameSpace => "action";

		public List<CChangeDef> DataList => _dataList;

		public TbChangeDef(ByteBuf _buf)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((num2 <= 0) ? 0 : 1);
					break;
				default:
					base..ctor();
					_dataList = new List<CChangeDef>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0042;
				case 1:
				{
					CChangeDef item = CChangeDef.DeserializeCChangeDef((ByteBuf)(_buf));
					_dataList.Add(item);
					num2 -= 1;
					goto IL_0042;
				}
				case 0:
					{
						_dataMapUnion = new Dictionary<(int, int), CChangeDef>();
						List<CChangeDef>.Enumerator enumerator = _dataList.GetEnumerator();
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
								CChangeDef current = enumerator.Current;
								_dataMapUnion.Add((((CChangeSkill)(current)).OwnerID, ((CChangeSkill)(current)).Id), current);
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
					IL_0042:
					num = 3;
					break;
				}
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			CChangeDef cChangeDef = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 = ((ByteBuf)(_buf)).ReaderIndex;
					cChangeDef = CChangeDef.DeserializeCChangeDef((ByteBuf)(_buf));
					if (!((TableBase<CChangeDef>)(this)).AddItem((CChangeDef)(cChangeDef)))
					{
						num = 1;
						continue;
					}
					break;
				case 3:
					if (num3 > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 2;
						continue;
					}
					return;
				case 4:
					num3 = ExprUtility.Subtract((num3), (1));
					goto IL_0022;
				default:
					num3 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0022;
				case 1:
					{
						((ByteBuf)(_buf)).ReaderIndex = (num2);
						((CChangeDef)(_dataMapUnion[(((CChangeSkill)(cChangeDef)).OwnerID, ((CChangeSkill)(cChangeDef)).Id)])).ReDeserialize((ByteBuf)(_buf));
						break;
					}
					IL_0022:
					num = 3;
					continue;
				}
				num = 4;
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			Func<CChangeDef, ValueDropdownItem> func = default;
			List<CChangeDef> list = default;
			while (true)
			{
				List<CChangeDef> list2;
				Func<CChangeDef, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__6_0 = (CChangeDef x) => new ValueDropdownItem((((CChangeSkill)(x)).OwnerID, ((CChangeSkill)(x)).Id).ToString() + " " + ((CChangeDef)(x)).DisplayName(), (((CChangeSkill)(x)).OwnerID, ((CChangeSkill)(x)).Id)));
					goto IL_0057;
				case 0:
					{
						return ((IEnumerable<CChangeDef>)(list)).Select((Func<CChangeDef, ValueDropdownItem>)(func));
					}
					IL_0057:
					func = func2;
					list = list2;
					num = 0;
					break;
				}
			}
		}

		public override bool AddItem(CChangeDef item)
		{
			int num = ((item == null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 3:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 2:
					num = (_dataMapUnion.TryAdd((((CChangeSkill)(item)).OwnerID, ((CChangeSkill)(item)).Id), item) ? 3 : 0);
					break;
				case 0:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CChangeDef item)
		{
			int num = ((item != null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				case 0:
					_dataMapUnion.Remove((((CChangeSkill)(item)).OwnerID, ((CChangeSkill)(item)).Id));
					return (byte)(1) != 0;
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

		public CChangeDef Get(int ownerID, int id)
		{
			switch (0)
			{
			default:
			{
				if (!_dataMapUnion.TryGetValue((ownerID, id), out var value))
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
				List<CChangeDef>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CChangeSkill)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CChangeDef>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CChangeSkill)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
