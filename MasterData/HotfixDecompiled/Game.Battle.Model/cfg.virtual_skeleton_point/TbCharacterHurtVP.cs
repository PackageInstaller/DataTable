namespace cfg.virtual_skeleton_point
{
	public class TbCharacterHurtVP : TableBase<CCharacterHurtVP>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CCharacterHurtVP, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CCharacterHurtVP x)
			{
				return new ValueDropdownItem(((CCharacterHurtVP)(x)).Id + " " + ((CCharacterHurtVP)(x)).DisplayName(), ((CCharacterHurtVP)(x)).Id);
			}
		}

		private readonly Dictionary<int, CCharacterHurtVP> _dataMap;

		private readonly List<CCharacterHurtVP> _dataList;

		public override string NameSpace => "virtual_skeleton_point";

		public Dictionary<int, CCharacterHurtVP> DataMap => _dataMap;

		public List<CCharacterHurtVP> DataList => _dataList;

		public CCharacterHurtVP this[int key] => _dataMap[key];

		public TbCharacterHurtVP(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (num2 <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 2;
					continue;
				default:
					base..ctor();
					_dataMap = new Dictionary<int, CCharacterHurtVP>();
					_dataList = new List<CCharacterHurtVP>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 2:
				{
					CCharacterHurtVP cCharacterHurtVP = CCharacterHurtVP.DeserializeCCharacterHurtVP((ByteBuf)(_buf));
					_dataList.Add(cCharacterHurtVP);
					_dataMap.Add(((CCharacterHurtVP)(cCharacterHurtVP)).Id, cCharacterHurtVP);
					num2 = ExprUtility.Subtract((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					break;
				}
				}
				num = 1;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 1;
			int num3 = default;
			CCharacterHurtVP cCharacterHurtVP = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((CCharacterHurtVP)(_dataMap[((CCharacterHurtVP)(cCharacterHurtVP)).Id])).ReDeserialize((ByteBuf)(_buf));
					break;
				default:
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0067;
				case 0:
					if (num2 <= 0)
					{
						return;
					}
					num = 2;
					continue;
				case 2:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cCharacterHurtVP = CCharacterHurtVP.DeserializeCCharacterHurtVP((ByteBuf)(_buf));
					if (!((TableBase<CCharacterHurtVP>)(this)).AddItem((CCharacterHurtVP)(cCharacterHurtVP)))
					{
						num = 3;
						continue;
					}
					break;
				case 4:
					{
						num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_0067;
					}
					IL_0067:
					num = 0;
					continue;
				}
				num = 4;
			}
		}

		public override bool AddItem(CCharacterHurtVP item)
		{
			int num = ((item == null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 3:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 0:
					num = (_dataMap.TryAdd(((CCharacterHurtVP)(item)).Id, item) ? 3 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CCharacterHurtVP item)
		{
			int num = ((item == null) ? 2 : 1);
			while (true)
			{
				switch (num)
				{
				case 0:
					_dataMap.Remove(((CCharacterHurtVP)(item)).Id);
					return (byte)(1) != 0;
				case 1:
					num = ((!_dataList.Remove(item)) ? 3 : 0);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			List<CCharacterHurtVP> list = default;
			Func<CCharacterHurtVP, ValueDropdownItem> func = default;
			while (true)
			{
				List<CCharacterHurtVP> list2;
				Func<CCharacterHurtVP, ValueDropdownItem> func2;
				switch (num)
				{
				case 2:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CCharacterHurtVP x) => new ValueDropdownItem(((CCharacterHurtVP)(x)).Id + " " + ((CCharacterHurtVP)(x)).DisplayName(), ((CCharacterHurtVP)(x)).Id));
					goto IL_0057;
				default:
					list2 = _dataList;
					func2 = <>c.<>9__8_0;
					if (func2 == null)
					{
						func = func2;
						list = list2;
						num = 2;
						break;
					}
					goto IL_0057;
				case 0:
					{
						return ((IEnumerable<CCharacterHurtVP>)(list)).Select((Func<CCharacterHurtVP, ValueDropdownItem>)(func));
					}
					IL_0057:
					func = func2;
					list = list2;
					num = 0;
					break;
				}
			}
		}

		public override IEnumerable GetDataList()
		{
			return _dataList;
		}

		public CCharacterHurtVP GetOrDefault(int key)
		{
			switch (0)
			{
			default:
			{
				if (!_dataMap.TryGetValue(key, out var value))
				{
					return null;
				}
				return value;
			}
			}
		}

		public CCharacterHurtVP Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CCharacterHurtVP>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CCharacterHurtVP)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CCharacterHurtVP>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CCharacterHurtVP)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
