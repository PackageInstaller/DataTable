namespace cfg.character
{
	public class TbVKeySkill : TableBase<CVKeySkill>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CVKeySkill, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CVKeySkill x)
			{
				return new ValueDropdownItem(((CVKeySkill)(x)).Id + " " + ((CVKeySkill)(x)).DisplayName(), ((CVKeySkill)(x)).Id);
			}
		}

		private readonly Dictionary<int, CVKeySkill> _dataMap;

		private readonly List<CVKeySkill> _dataList;

		public override string NameSpace => "character";

		public Dictionary<int, CVKeySkill> DataMap => _dataMap;

		public List<CVKeySkill> DataList => _dataList;

		public CVKeySkill this[int key] => _dataMap[key];

		public TbVKeySkill(ByteBuf _buf)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					base..ctor();
					_dataMap = new Dictionary<int, CVKeySkill>();
					_dataList = new List<CVKeySkill>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 1:
					if (num2 > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 0;
						continue;
					}
					return;
				case 0:
				{
					CVKeySkill cVKeySkill = CVKeySkill.DeserializeCVKeySkill((ByteBuf)(_buf));
					_dataList.Add(cVKeySkill);
					_dataMap.Add(((CVKeySkill)(cVKeySkill)).Id, cVKeySkill);
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				}
				}
				num = 1;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
			CVKeySkill cVKeySkill = default;
						goto __obf_state_1923_default;
			__obf_state_1923_3:
				num3 -= ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_0043;
			__obf_state_1923_4:
				num2 = ((ByteBuf)(_buf)).ReaderIndex;
				cVKeySkill = CVKeySkill.DeserializeCVKeySkill((ByteBuf)(_buf));
				if (!((TableBase<CVKeySkill>)(this)).AddItem((CVKeySkill)(cVKeySkill)))
				{
					goto __obf_state_1923_2;
				}
				goto IL_0073;
			__obf_state_1923_default:
				num3 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0043;
			__obf_state_1923_1:
				if (num3 <= 0)
				{
					return;
				}
				goto __obf_state_1923_4;
			__obf_state_1923_2:
				{
					((ByteBuf)(_buf)).ReaderIndex = (num2);
					((CVKeySkill)(_dataMap[((CVKeySkill)(cVKeySkill)).Id])).ReDeserialize((ByteBuf)(_buf));
					goto IL_0073;
				}
			IL_0043:
				goto __obf_state_1923_1;
			IL_0073:
				goto __obf_state_1923_3;


		}

		public override bool AddItem(CVKeySkill item)
		{
			int num = ((item == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((!_dataMap.TryAdd(((CVKeySkill)(item)).Id, item)) ? 2 : 1);
					break;
				case 1:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CVKeySkill item)
		{
			int num = ((item == null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((!_dataList.Remove(item)) ? 0 : 3);
					break;
				case 3:
					_dataMap.Remove(((CVKeySkill)(item)).Id);
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			Func<CVKeySkill, ValueDropdownItem> func = default;
			List<CVKeySkill> list = default;
			while (true)
			{
				List<CVKeySkill> list2;
				Func<CVKeySkill, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CVKeySkill x) => new ValueDropdownItem(((CVKeySkill)(x)).Id + " " + ((CVKeySkill)(x)).DisplayName(), ((CVKeySkill)(x)).Id));
					goto IL_0057;
				case 2:
					{
						return ((IEnumerable<CVKeySkill>)(list)).Select((Func<CVKeySkill, ValueDropdownItem>)(func));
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

		public CVKeySkill GetOrDefault(int key)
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

		public CVKeySkill Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CVKeySkill>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CVKeySkill)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CVKeySkill>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CVKeySkill)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
