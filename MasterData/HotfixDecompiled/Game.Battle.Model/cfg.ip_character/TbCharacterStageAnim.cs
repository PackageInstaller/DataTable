namespace cfg.ip_character
{
	public class TbCharacterStageAnim : TableBase<CCharacterStageAnim>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CCharacterStageAnim, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CCharacterStageAnim x)
			{
				return new ValueDropdownItem(((CCharacterStageAnim)(x)).CharacterID + " " + ((CCharacterStageAnim)(x)).DisplayName(), ((CCharacterStageAnim)(x)).CharacterID);
			}
		}

		private readonly Dictionary<int, CCharacterStageAnim> _dataMap;

		private readonly List<CCharacterStageAnim> _dataList;

		public override string NameSpace => "ip_character";

		public Dictionary<int, CCharacterStageAnim> DataMap => _dataMap;

		public List<CCharacterStageAnim> DataList => _dataList;

		public CCharacterStageAnim this[int key] => _dataMap[key];

		public TbCharacterStageAnim(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1767_default;
			__obf_state_1767_default:
				base..ctor();
				_dataMap = new Dictionary<int, CCharacterStageAnim>();
				_dataList = new List<CCharacterStageAnim>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_001a;
			__obf_state_1767_0:
				{
					CCharacterStageAnim cCharacterStageAnim = CCharacterStageAnim.DeserializeCCharacterStageAnim((ByteBuf)(_buf));
					_dataList.Add(cCharacterStageAnim);
					_dataMap.Add(((CCharacterStageAnim)(cCharacterStageAnim)).CharacterID, cCharacterStageAnim);
					num2 -= 1;
					goto IL_001a;
				}
			__obf_state_1767_2:
				{
					if (num2 > 0)
					{
						goto __obf_state_1767_0;
					}
					return;
				}
			IL_001a:
				goto __obf_state_1767_2;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
			CCharacterStageAnim cCharacterStageAnim = default;
						goto __obf_state_1768_default;
			__obf_state_1768_1:
				num3 -= 1;
				goto IL_0092;
			__obf_state_1768_4:
				if (num3 <= 0)
				{
					return;
				}
				goto __obf_state_1768_3;
			__obf_state_1768_0:
				((ByteBuf)(_buf)).ReaderIndex = (num2);
				((CCharacterStageAnim)(_dataMap[((CCharacterStageAnim)(cCharacterStageAnim)).CharacterID])).ReDeserialize((ByteBuf)(_buf));
				goto IL_0022;
			__obf_state_1768_default:
				num3 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0092;
			__obf_state_1768_3:
				{
					num2 = ((ByteBuf)(_buf)).ReaderIndex;
					cCharacterStageAnim = CCharacterStageAnim.DeserializeCCharacterStageAnim((ByteBuf)(_buf));
					if (!((TableBase<CCharacterStageAnim>)(this)).AddItem((CCharacterStageAnim)(cCharacterStageAnim)))
					{
						goto __obf_state_1768_0;
					}
					goto IL_0022;
				}
			IL_0022:
				goto __obf_state_1768_1;
			IL_0092:
				goto __obf_state_1768_4;


		}

		public override bool AddItem(CCharacterStageAnim item)
		{
			int num = ((item != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 1:
					_dataList.Add(item);
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((!_dataMap.TryAdd(((CCharacterStageAnim)(item)).CharacterID, item)) ? 2 : 1);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(CCharacterStageAnim item)
		{
			int num = ((item == null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 0:
					_dataMap.Remove(((CCharacterStageAnim)(item)).CharacterID);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					num = ((!_dataList.Remove(item)) ? 1 : 0);
					break;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			Func<CCharacterStageAnim, ValueDropdownItem> func = default;
			List<CCharacterStageAnim> list = default;
			while (true)
			{
				List<CCharacterStageAnim> list2;
				Func<CCharacterStageAnim, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CCharacterStageAnim x) => new ValueDropdownItem(((CCharacterStageAnim)(x)).CharacterID + " " + ((CCharacterStageAnim)(x)).DisplayName(), ((CCharacterStageAnim)(x)).CharacterID));
					goto IL_0057;
				case 2:
					{
						return ((IEnumerable<CCharacterStageAnim>)(list)).Select((Func<CCharacterStageAnim, ValueDropdownItem>)(func));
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

		public CCharacterStageAnim GetOrDefault(int key)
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

		public CCharacterStageAnim Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CCharacterStageAnim>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CCharacterStageAnim)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CCharacterStageAnim>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CCharacterStageAnim)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
