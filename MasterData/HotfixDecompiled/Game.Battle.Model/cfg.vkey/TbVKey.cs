namespace cfg.vkey
{
	public class TbVKey : TableBase<CVKey>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CVKey, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CVKey x)
			{
				return new ValueDropdownItem(((CVKey)(x)).Id.ToString() + " " + ((CVKey)(x)).DisplayName(), ((CVKey)(x)).Id);
			}
		}

		private readonly Dictionary<EVKeyType, CVKey> _dataMap;

		private readonly List<CVKey> _dataList;

		public override string NameSpace => "vkey";

		public Dictionary<EVKeyType, CVKey> DataMap => _dataMap;

		public List<CVKey> DataList => _dataList;

		public CVKey this[EVKeyType key] => _dataMap[key];

		public TbVKey(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1830_default;
			__obf_state_1830_1:
				{
					CVKey cVKey = CVKey.DeserializeCVKey((ByteBuf)(_buf));
					_dataList.Add(cVKey);
					_dataMap.Add(((CVKey)(cVKey)).Id, cVKey);
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0022;
				}
			__obf_state_1830_2:
				if (num2 > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_1830_1;
				}
				return;
			__obf_state_1830_default:
				{
					base..ctor();
					_dataMap = new Dictionary<EVKeyType, CVKey>();
					_dataList = new List<CVKey>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0022;
				}
			IL_0022:
				goto __obf_state_1830_2;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
			CVKey cVKey = default;
						goto __obf_state_1831_default;
			__obf_state_1831_default:
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0097;
			__obf_state_1831_2:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				cVKey = CVKey.DeserializeCVKey((ByteBuf)(_buf));
				if (!((TableBase<CVKey>)(this)).AddItem((CVKey)(cVKey)))
				{
					goto __obf_state_1831_4;
				}
				goto IL_00a2;
			__obf_state_1831_4:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((CVKey)(_dataMap[((CVKey)(cVKey)).Id])).ReDeserialize((ByteBuf)(_buf));
				goto IL_00a2;
			__obf_state_1831_0:
				num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_0097;
			__obf_state_1831_3:
				{
					if (num2 > ExprUtility.Multiply((-1691519837), (0)))
					{
						goto __obf_state_1831_2;
					}
					return;
				}
			IL_0097:
				goto __obf_state_1831_3;
			IL_00a2:
				goto __obf_state_1831_0;


		}

		public override bool AddItem(CVKey item)
		{
			int num = ((item != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((!_dataMap.TryAdd(((CVKey)(item)).Id, item)) ? 2 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CVKey item)
		{
			int num = ((item == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 2:
					_dataMap.Remove(((CVKey)(item)).Id);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					num = ((!_dataList.Remove(item)) ? 1 : 2);
					break;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			Func<CVKey, ValueDropdownItem> func = default;
			List<CVKey> list = default;
			while (true)
			{
				List<CVKey> list2;
				Func<CVKey, ValueDropdownItem> func2;
				switch (num)
				{
				default:
					list2 = _dataList;
					func2 = <>c.<>9__8_0;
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
					func2 = (<>c.<>9__8_0 = (CVKey x) => new ValueDropdownItem(((CVKey)(x)).Id.ToString() + " " + ((CVKey)(x)).DisplayName(), ((CVKey)(x)).Id));
					goto IL_0057;
				case 2:
					{
						return ((IEnumerable<CVKey>)(list)).Select((Func<CVKey, ValueDropdownItem>)(func));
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

		public CVKey GetOrDefault(EVKeyType key)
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

		public CVKey Get(EVKeyType key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CVKey>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CVKey)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CVKey>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CVKey)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
