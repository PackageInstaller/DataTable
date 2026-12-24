namespace cfg.action
{
	public class TbChangeAtk : TableBase<CChangeAtk>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CChangeAtk, ValueDropdownItem> <>9__6_0;

			internal ValueDropdownItem <RefTbDropDown>b__6_0(CChangeAtk x)
			{
				return new ValueDropdownItem((((CChangeSkill)(x)).OwnerID, ((CChangeSkill)(x)).Id).ToString() + " " + ((CChangeAtk)(x)).DisplayName(), (((CChangeSkill)(x)).OwnerID, ((CChangeSkill)(x)).Id));
			}
		}

		private readonly List<CChangeAtk> _dataList;

		private Dictionary<(int, int), CChangeAtk> _dataMapUnion;

		public override string NameSpace => "action";

		public List<CChangeAtk> DataList => _dataList;

		public TbChangeAtk(ByteBuf _buf)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					CChangeAtk item = CChangeAtk.DeserializeCChangeAtk((ByteBuf)(_buf));
					_dataList.Add(item);
					num2 -= 1;
					goto IL_0029;
				}
				default:
					base..ctor();
					_dataList = new List<CChangeAtk>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0029;
				case 2:
					num = ((num2 <= ExprUtility.Multiply((-1691519837), (0))) ? 3 : 0);
					break;
				case 3:
					{
						_dataMapUnion = new Dictionary<(int, int), CChangeAtk>();
						List<CChangeAtk>.Enumerator enumerator = _dataList.GetEnumerator();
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
								CChangeAtk current = enumerator.Current;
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
					IL_0029:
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
			CChangeAtk cChangeAtk = default;
			while (true)
			{
				switch (num)
				{
				default:
					num3 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 4:
					num3 = ExprUtility.Subtract((num3), (1));
					break;
				case 2:
					num2 = ((ByteBuf)(_buf)).ReaderIndex;
					cChangeAtk = CChangeAtk.DeserializeCChangeAtk((ByteBuf)(_buf));
					if (!((TableBase<CChangeAtk>)(this)).AddItem((CChangeAtk)(cChangeAtk)))
					{
						num = 0;
						continue;
					}
					goto IL_0051;
				case 1:
					if (num3 > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 2;
						continue;
					}
					return;
				case 0:
					{
						((ByteBuf)(_buf)).ReaderIndex = (num2);
						((CChangeAtk)(_dataMapUnion[(((CChangeSkill)(cChangeAtk)).OwnerID, ((CChangeSkill)(cChangeAtk)).Id)])).ReDeserialize((ByteBuf)(_buf));
						goto IL_0051;
					}
					IL_0051:
					num = 4;
					continue;
				}
				num = 1;
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			List<CChangeAtk> list = default;
			Func<CChangeAtk, ValueDropdownItem> func = default;
			while (true)
			{
				List<CChangeAtk> list2;
				Func<CChangeAtk, ValueDropdownItem> func2;
				switch (num)
				{
				case 0:
					list2 = list;
					func2 = (<>c.<>9__6_0 = (CChangeAtk x) => new ValueDropdownItem((((CChangeSkill)(x)).OwnerID, ((CChangeSkill)(x)).Id).ToString() + " " + ((CChangeAtk)(x)).DisplayName(), (((CChangeSkill)(x)).OwnerID, ((CChangeSkill)(x)).Id)));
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
				case 1:
					{
						return ((IEnumerable<CChangeAtk>)(list)).Select((Func<CChangeAtk, ValueDropdownItem>)(func));
					}
					IL_0057:
					func = func2;
					list = list2;
					num = 1;
					break;
				}
			}
		}

		public override bool AddItem(CChangeAtk item)
		{
			int num = ((item == null) ? 0 : 1);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 1:
					num = (_dataMapUnion.TryAdd((((CChangeSkill)(item)).OwnerID, ((CChangeSkill)(item)).Id), item) ? 2 : 3);
					break;
				case 2:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(CChangeAtk item)
		{
			int num = ((item != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((!_dataList.Remove(item)) ? 1 : 2);
					break;
				case 2:
					_dataMapUnion.Remove((((CChangeSkill)(item)).OwnerID, ((CChangeSkill)(item)).Id));
					return (byte)(1) != 0;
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

		public CChangeAtk Get(int ownerID, int id)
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
				List<CChangeAtk>.Enumerator enumerator = _dataList.GetEnumerator();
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
				List<CChangeAtk>.Enumerator enumerator = _dataList.GetEnumerator();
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
