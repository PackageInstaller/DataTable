namespace cfg.effect
{
	public class TbCommonEffect : TableBase<CCommonEffect>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CCommonEffect, ValueDropdownItem> <>9__7_0;

			internal ValueDropdownItem <RefTbDropDown>b__7_0(CCommonEffect x)
			{
				return new ValueDropdownItem((((CCommonEffect)(x)).VTypeId, ((CCommonEffect)(x)).Id).ToString() + " " + ((CCommonEffect)(x)).DisplayName(), (((CCommonEffect)(x)).VTypeId, ((CCommonEffect)(x)).Id));
			}
		}

		private readonly List<CCommonEffect> _dataList;

		private Dictionary<(int, int), CCommonEffect> _dataMapUnion;

		public override string NameSpace => "effect";

		public List<CCommonEffect> DataList => _dataList;

		public static bool TryGetOverride(int vTypeId, int effectId, out string prefab, out bool suppress)
		{
			int num = 3;
			CCommonEffect cCommonEffect = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					suppress = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					return (byte)(1) != 0;
				case 2:
					return (byte)(0) != 0;
				case 4:
					num = ((!string.IsNullOrEmpty(((CCommonEffect)(cCommonEffect)).EffectPrefab)) ? 1 : 0);
					continue;
				case 1:
					prefab = ((CCommonEffect)(cCommonEffect)).EffectPrefab;
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
				prefab = null;
				suppress = (byte)(0) != 0;
				cCommonEffect = ((TbCommonEffect)(((Tables)(CfgManager.tables)).TbCommonEffect)).Get((vTypeId), (effectId));
				num = ((cCommonEffect == null) ? 2 : 4);
			}
		}

		public TbCommonEffect(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((num2 <= 0) ? 2 : 1);
					break;
				case 1:
				{
					CCommonEffect item = CCommonEffect.DeserializeCCommonEffect((ByteBuf)(_buf));
					_dataList.Add(item);
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0030;
				}
				default:
					base..ctor();
					_dataList = new List<CCommonEffect>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0030;
				case 2:
					{
						_dataMapUnion = new Dictionary<(int, int), CCommonEffect>();
						List<CCommonEffect>.Enumerator enumerator = _dataList.GetEnumerator();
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
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										return;
									}
									break;
								}
								CCommonEffect current = enumerator.Current;
								_dataMapUnion.Add((((CCommonEffect)(current)).VTypeId, ((CCommonEffect)(current)).Id), current);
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
					IL_0030:
					num = 3;
					break;
				}
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
			CCommonEffect cCommonEffect = default;
						goto __obf_state_1835_default;
			__obf_state_1835_default:
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0059;
			__obf_state_1835_3:
				num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_0059;
			__obf_state_1835_1:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				cCommonEffect = CCommonEffect.DeserializeCCommonEffect((ByteBuf)(_buf));
				if (!((TableBase<CCommonEffect>)(this)).AddItem((CCommonEffect)(cCommonEffect)))
				{
					goto __obf_state_1835_4;
				}
				goto IL_0051;
			__obf_state_1835_4:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((CCommonEffect)(_dataMapUnion[(((CCommonEffect)(cCommonEffect)).VTypeId, ((CCommonEffect)(cCommonEffect)).Id)])).ReDeserialize((ByteBuf)(_buf));
				goto IL_0051;
			__obf_state_1835_2:
				{
					if (num2 <= 0)
					{
						return;
					}
					goto __obf_state_1835_1;
				}
			IL_0059:
				goto __obf_state_1835_2;
			IL_0051:
				goto __obf_state_1835_3;


		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			List<CCommonEffect> list = default;
			Func<CCommonEffect, ValueDropdownItem> func = default;
			while (true)
			{
				List<CCommonEffect> list2;
				Func<CCommonEffect, ValueDropdownItem> func2;
				switch (num)
				{
				case 1:
					list2 = list;
					func2 = (<>c.<>9__7_0 = (CCommonEffect x) => new ValueDropdownItem((((CCommonEffect)(x)).VTypeId, ((CCommonEffect)(x)).Id).ToString() + " " + ((CCommonEffect)(x)).DisplayName(), (((CCommonEffect)(x)).VTypeId, ((CCommonEffect)(x)).Id)));
					goto IL_0057;
				default:
					list2 = _dataList;
					func2 = <>c.<>9__7_0;
					if (func2 == null)
					{
						func = func2;
						list = list2;
						num = 1;
						break;
					}
					goto IL_0057;
				case 2:
					{
						return ((IEnumerable<CCommonEffect>)(list)).Select((Func<CCommonEffect, ValueDropdownItem>)(func));
					}
					IL_0057:
					func = func2;
					list = list2;
					num = 2;
					break;
				}
			}
		}

		public override bool AddItem(CCommonEffect item)
		{
			int num = ((item != null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((!_dataMapUnion.TryAdd((((CCommonEffect)(item)).VTypeId, ((CCommonEffect)(item)).Id), item)) ? 3 : 2);
					break;
				case 2:
					_dataList.Add(item);
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(CCommonEffect item)
		{
			int num = ((item != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 1:
					_dataMapUnion.Remove((((CCommonEffect)(item)).VTypeId, ((CCommonEffect)(item)).Id));
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					num = (_dataList.Remove(item) ? 1 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override IEnumerable GetDataList()
		{
			return _dataList;
		}

		public CCommonEffect Get(int vTypeId, int id)
		{
			switch (0)
			{
			default:
			{
				if (!_dataMapUnion.TryGetValue((vTypeId, id), out var value))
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
				List<CCommonEffect>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CCommonEffect)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CCommonEffect>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CCommonEffect)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
