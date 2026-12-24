namespace cfg.numeric
{
	public class TbExpression : TableBase<CExpression>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CExpression, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CExpression x)
			{
				return new ValueDropdownItem(((cfg.numeric.CExpression)(x)).ExpressionType.ToString() + " " + ((cfg.numeric.CExpression)(x)).DisplayName(), ((cfg.numeric.CExpression)(x)).ExpressionType);
			}
		}

		private readonly Dictionary<EExpression, CExpression> _dataMap;

		private readonly List<CExpression> _dataList;

		public override string NameSpace => "numeric";

		public Dictionary<EExpression, CExpression> DataMap => _dataMap;

		public List<CExpression> DataList => _dataList;

		public CExpression this[EExpression key] => _dataMap[key];

		public TbExpression(ByteBuf _buf)
		{
			int num = 1;
			int num2 = default;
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
				default:
					base..ctor();
					_dataMap = new Dictionary<EExpression, CExpression>();
					_dataList = new List<CExpression>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 2:
				{
					CExpression cExpression = cfg.numeric.CExpression.DeserializeCExpression((ByteBuf)(_buf));
					_dataList.Add(cExpression);
					_dataMap.Add(((cfg.numeric.CExpression)(cExpression)).ExpressionType, cExpression);
					num2 -= 1;
					break;
				}
				}
				num = 0;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			int num3 = default;
			CExpression cExpression = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 2:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((cfg.numeric.CExpression)(_dataMap[((cfg.numeric.CExpression)(cExpression)).ExpressionType])).ReDeserialize((ByteBuf)(_buf));
					goto IL_0022;
				case 4:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cExpression = cfg.numeric.CExpression.DeserializeCExpression((ByteBuf)(_buf));
					if (!((TableBase<cfg.numeric.CExpression>)(this)).AddItem((cfg.numeric.CExpression)(cExpression)))
					{
						num = 2;
						continue;
					}
					goto IL_0022;
				case 3:
					if (num2 > 0)
					{
						num = 4;
						continue;
					}
					return;
				case 1:
					{
						num2 -= 1;
						break;
					}
					IL_0022:
					num = 1;
					continue;
				}
				num = 3;
			}
		}

		public override bool AddItem(CExpression item)
		{
			int num = ((item == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = (_dataMap.TryAdd(((cfg.numeric.CExpression)(item)).ExpressionType, item) ? 2 : 1);
					break;
				case 2:
					_dataList.Add(item);
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CExpression item)
		{
			int num = ((item == null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 3:
					_dataMap.Remove(((cfg.numeric.CExpression)(item)).ExpressionType);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((!_dataList.Remove(item)) ? 1 : 3);
					break;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			Func<CExpression, ValueDropdownItem> func = default;
			List<CExpression> list = default;
			while (true)
			{
				List<CExpression> list2;
				Func<CExpression, ValueDropdownItem> func2;
				switch (num)
				{
				default:
					list2 = _dataList;
					func2 = <>c.<>9__8_0;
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
					func2 = (<>c.<>9__8_0 = (CExpression x) => new ValueDropdownItem(((cfg.numeric.CExpression)(x)).ExpressionType.ToString() + " " + ((cfg.numeric.CExpression)(x)).DisplayName(), ((cfg.numeric.CExpression)(x)).ExpressionType));
					goto IL_0057;
				case 2:
					{
						return ((IEnumerable<cfg.numeric.CExpression>)(list)).Select((Func<cfg.numeric.CExpression, ValueDropdownItem>)(func));
					}
					IL_0057:
					func = func2;
					list = list2;
					num = 2;
					break;
				}
			}
		}

		public override IEnumerable GetDataList()
		{
			return _dataList;
		}

		public CExpression GetOrDefault(EExpression key)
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

		public CExpression Get(EExpression key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CExpression>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.numeric.CExpression)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CExpression>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.numeric.CExpression)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
