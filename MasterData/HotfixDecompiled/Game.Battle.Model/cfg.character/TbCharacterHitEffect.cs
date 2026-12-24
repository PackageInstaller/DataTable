namespace cfg.character
{
	public class TbCharacterHitEffect : TableBase<CCharacterHitEffect>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CCharacterHitEffect, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CCharacterHitEffect x)
			{
				return new ValueDropdownItem(((CCharacterHitEffect)(x)).Id + " " + ((CCharacterHitEffect)(x)).DisplayName(), ((CCharacterHitEffect)(x)).Id);
			}
		}

		private readonly Dictionary<int, CCharacterHitEffect> _dataMap;

		private readonly List<CCharacterHitEffect> _dataList;

		public override string NameSpace => "character";

		public Dictionary<int, CCharacterHitEffect> DataMap => _dataMap;

		public List<CCharacterHitEffect> DataList => _dataList;

		public CCharacterHitEffect this[int key] => _dataMap[key];

		public TbCharacterHitEffect(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1918_default;
			__obf_state_1918_1:
				{
					CCharacterHitEffect cCharacterHitEffect = CCharacterHitEffect.DeserializeCCharacterHitEffect((ByteBuf)(_buf));
					_dataList.Add(cCharacterHitEffect);
					_dataMap.Add(((CCharacterHitEffect)(cCharacterHitEffect)).Id, cCharacterHitEffect);
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0062;
				}
			__obf_state_1918_0:
				if (num2 <= ExprUtility.Multiply((-1691519837), (0)))
				{
					return;
				}
				goto __obf_state_1918_1;
			__obf_state_1918_default:
				{
					base..ctor();
					_dataMap = new Dictionary<int, CCharacterHitEffect>();
					_dataList = new List<CCharacterHitEffect>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0062;
				}
			IL_0062:
				goto __obf_state_1918_0;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 3;
			int num2 = default;
			int num3 = default;
			CCharacterHitEffect cCharacterHitEffect = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 1:
					if (num2 > 0)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cCharacterHitEffect = CCharacterHitEffect.DeserializeCCharacterHitEffect((ByteBuf)(_buf));
					if (!((TableBase<CCharacterHitEffect>)(this)).AddItem((CCharacterHitEffect)(cCharacterHitEffect)))
					{
						num = 2;
						continue;
					}
					goto IL_004b;
				case 2:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((CCharacterHitEffect)(_dataMap[((CCharacterHitEffect)(cCharacterHitEffect)).Id])).ReDeserialize((ByteBuf)(_buf));
					goto IL_004b;
				case 4:
					{
						num2 = ExprUtility.Subtract((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
						break;
					}
					IL_004b:
					num = 4;
					continue;
				}
				num = 1;
			}
		}

		public override bool AddItem(CCharacterHitEffect item)
		{
			int num = ((item != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 1:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((!_dataMap.TryAdd(((CCharacterHitEffect)(item)).Id, item)) ? 2 : 1);
					break;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CCharacterHitEffect item)
		{
			int num = ((item != null) ? 3 : 2);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					_dataMap.Remove(((CCharacterHitEffect)(item)).Id);
					return (byte)(1) != 0;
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
			int num = 1;
			Func<CCharacterHitEffect, ValueDropdownItem> func = default;
			List<CCharacterHitEffect> list = default;
			while (true)
			{
				List<CCharacterHitEffect> list2;
				Func<CCharacterHitEffect, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CCharacterHitEffect x) => new ValueDropdownItem(((CCharacterHitEffect)(x)).Id + " " + ((CCharacterHitEffect)(x)).DisplayName(), ((CCharacterHitEffect)(x)).Id));
					goto IL_0057;
				case 0:
					{
						return ((IEnumerable<CCharacterHitEffect>)(list)).Select((Func<CCharacterHitEffect, ValueDropdownItem>)(func));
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

		public CCharacterHitEffect GetOrDefault(int key)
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

		public CCharacterHitEffect Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CCharacterHitEffect>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CCharacterHitEffect)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CCharacterHitEffect>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CCharacterHitEffect)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
