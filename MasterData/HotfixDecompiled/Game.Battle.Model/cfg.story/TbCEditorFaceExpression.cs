namespace cfg.story
{
	public class TbCEditorFaceExpression : TableBase<CEditorFaceExpression>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CEditorFaceExpression, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CEditorFaceExpression x)
			{
				return new ValueDropdownItem(((CEditorFaceExpression)(x)).ID + " " + ((CEditorFaceExpression)(x)).DisplayName(), ((CEditorFaceExpression)(x)).ID);
			}
		}

		private readonly Dictionary<int, CEditorFaceExpression> _dataMap;

		private readonly List<CEditorFaceExpression> _dataList;

		public override string NameSpace => "story";

		public Dictionary<int, CEditorFaceExpression> DataMap => _dataMap;

		public List<CEditorFaceExpression> DataList => _dataList;

		public CEditorFaceExpression this[int key] => _dataMap[key];

		public TbCEditorFaceExpression(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1792_default;
			__obf_state_1792_default:
				base..ctor();
				_dataMap = new Dictionary<int, CEditorFaceExpression>();
				_dataList = new List<CEditorFaceExpression>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0022;
			__obf_state_1792_0:
				if (num2 <= 0)
				{
					return;
				}
				goto __obf_state_1792_1;
			__obf_state_1792_1:
				{
					CEditorFaceExpression cEditorFaceExpression = CEditorFaceExpression.DeserializeCEditorFaceExpression((ByteBuf)(_buf));
					_dataList.Add(cEditorFaceExpression);
					_dataMap.Add(((CEditorFaceExpression)(cEditorFaceExpression)).ID, cEditorFaceExpression);
					num2 -= 1;
					goto IL_0022;
				}
			IL_0022:
				goto __obf_state_1792_0;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 3;
			int num3 = default;
			int num2 = default;
			CEditorFaceExpression cEditorFaceExpression = default;
			while (true)
			{
				switch (num)
				{
				default:
					num3 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 0:
					num2 = ((ByteBuf)(_buf)).ReaderIndex;
					cEditorFaceExpression = CEditorFaceExpression.DeserializeCEditorFaceExpression((ByteBuf)(_buf));
					if (!((TableBase<CEditorFaceExpression>)(this)).AddItem((CEditorFaceExpression)(cEditorFaceExpression)))
					{
						num = 1;
						continue;
					}
					goto IL_0080;
				case 4:
					num3 -= 1;
					break;
				case 2:
					if (num3 > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 0;
						continue;
					}
					return;
				case 1:
					{
						((ByteBuf)(_buf)).ReaderIndex = (num2);
						((CEditorFaceExpression)(_dataMap[((CEditorFaceExpression)(cEditorFaceExpression)).ID])).ReDeserialize((ByteBuf)(_buf));
						goto IL_0080;
					}
					IL_0080:
					num = 4;
					continue;
				}
				num = 2;
			}
		}

		public override bool AddItem(CEditorFaceExpression item)
		{
			int num = ((item == null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((!_dataMap.TryAdd(((CEditorFaceExpression)(item)).ID, item)) ? 0 : 3);
					break;
				case 3:
					_dataList.Add(item);
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CEditorFaceExpression item)
		{
			int num = ((item != null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((!_dataList.Remove(item)) ? 3 : 2);
					break;
				case 2:
					_dataMap.Remove(((CEditorFaceExpression)(item)).ID);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			Func<CEditorFaceExpression, ValueDropdownItem> func = default;
			List<CEditorFaceExpression> list = default;
			while (true)
			{
				List<CEditorFaceExpression> list2;
				Func<CEditorFaceExpression, ValueDropdownItem> func2;
				switch (num)
				{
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
				case 2:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CEditorFaceExpression x) => new ValueDropdownItem(((CEditorFaceExpression)(x)).ID + " " + ((CEditorFaceExpression)(x)).DisplayName(), ((CEditorFaceExpression)(x)).ID));
					goto IL_0057;
				case 0:
					{
						return ((IEnumerable<CEditorFaceExpression>)(list)).Select((Func<CEditorFaceExpression, ValueDropdownItem>)(func));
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

		public CEditorFaceExpression GetOrDefault(int key)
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

		public CEditorFaceExpression Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CEditorFaceExpression>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CEditorFaceExpression)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CEditorFaceExpression>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CEditorFaceExpression)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
