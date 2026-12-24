namespace cfg.action
{
	public class TbMoveSkill : TableBase<CMoveSkill>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CMoveSkill, ValueDropdownItem> <>9__6_0;

			internal ValueDropdownItem <RefTbDropDown>b__6_0(CMoveSkill x)
			{
				return new ValueDropdownItem((((CMoveSkill)(x)).OwnerID, ((CMoveSkill)(x)).Id).ToString() + " " + ((CMoveSkill)(x)).DisplayName(), (((CMoveSkill)(x)).OwnerID, ((CMoveSkill)(x)).Id));
			}
		}

		private readonly List<CMoveSkill> _dataList;

		private Dictionary<(int, int), CMoveSkill> _dataMapUnion;

		public override string NameSpace => "action";

		public List<CMoveSkill> DataList => _dataList;

		public TbMoveSkill(ByteBuf _buf)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					base..ctor();
					_dataList = new List<CMoveSkill>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0020;
				case 0:
				{
					CMoveSkill item = CMoveSkill.DeserializeCMoveSkill((ByteBuf)(_buf));
					_dataList.Add(item);
					num2 -= 1;
					goto IL_0020;
				}
				case 1:
					num = ((num2 <= ExprUtility.Multiply((-1691519837), (0))) ? 3 : 0);
					break;
				case 3:
					{
						_dataMapUnion = new Dictionary<(int, int), CMoveSkill>();
						List<CMoveSkill>.Enumerator enumerator = _dataList.GetEnumerator();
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
								CMoveSkill current = enumerator.Current;
								_dataMapUnion.Add((((CMoveSkill)(current)).OwnerID, ((CMoveSkill)(current)).Id), current);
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
					IL_0020:
					num = 1;
					break;
				}
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 4;
			int num2 = default;
			int num3 = default;
			CMoveSkill cMoveSkill = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 -= 1;
					goto IL_0061;
				case 3:
					if (num2 > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cMoveSkill = CMoveSkill.DeserializeCMoveSkill((ByteBuf)(_buf));
					if (!((TableBase<CMoveSkill>)(this)).AddItem((CMoveSkill)(cMoveSkill)))
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((CMoveSkill)(_dataMapUnion[(((CMoveSkill)(cMoveSkill)).OwnerID, ((CMoveSkill)(cMoveSkill)).Id)])).ReDeserialize((ByteBuf)(_buf));
					break;
				default:
					{
						num2 = ((ByteBuf)(_buf)).ReadSize();
						goto IL_0061;
					}
					IL_0061:
					num = 3;
					continue;
				}
				num = 1;
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			List<CMoveSkill> list = default;
			Func<CMoveSkill, ValueDropdownItem> func = default;
			while (true)
			{
				List<CMoveSkill> list2;
				Func<CMoveSkill, ValueDropdownItem> func2;
				switch (num)
				{
				case 0:
					list2 = list;
					func2 = (<>c.<>9__6_0 = (CMoveSkill x) => new ValueDropdownItem((((CMoveSkill)(x)).OwnerID, ((CMoveSkill)(x)).Id).ToString() + " " + ((CMoveSkill)(x)).DisplayName(), (((CMoveSkill)(x)).OwnerID, ((CMoveSkill)(x)).Id)));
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
						return ((IEnumerable<CMoveSkill>)(list)).Select((Func<CMoveSkill, ValueDropdownItem>)(func));
					}
					IL_0057:
					func = func2;
					list = list2;
					num = 2;
					break;
				}
			}
		}

		public override bool AddItem(CMoveSkill item)
		{
			int num = ((item != null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 3:
					num = (_dataMapUnion.TryAdd((((CMoveSkill)(item)).OwnerID, ((CMoveSkill)(item)).Id), item) ? 1 : 2);
					break;
				case 1:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(CMoveSkill item)
		{
			int num = ((item == null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				case 3:
					_dataMapUnion.Remove((((CMoveSkill)(item)).OwnerID, ((CMoveSkill)(item)).Id));
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)(0) != 0;
				case 2:
					num = ((!_dataList.Remove(item)) ? 0 : 3);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override IEnumerable GetDataList()
		{
			return _dataList;
		}

		public CMoveSkill Get(int ownerID, int id)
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
				List<CMoveSkill>.Enumerator enumerator = _dataList.GetEnumerator();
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
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								return;
							}
							break;
						}
						((CMoveSkill)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CMoveSkill>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CMoveSkill)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
