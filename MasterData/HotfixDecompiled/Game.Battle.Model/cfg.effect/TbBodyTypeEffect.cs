namespace cfg.effect
{
	public class TbBodyTypeEffect : TableBase<CBodyTypeEffect>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CBodyTypeEffect, ValueDropdownItem> <>9__7_0;

			internal ValueDropdownItem <RefTbDropDown>b__7_0(CBodyTypeEffect x)
			{
				return new ValueDropdownItem((((CBodyTypeEffect)(x)).BattleBodyType, ((CBodyTypeEffect)(x)).Id).ToString() + " " + ((CBodyTypeEffect)(x)).DisplayName(), (((CBodyTypeEffect)(x)).BattleBodyType, ((CBodyTypeEffect)(x)).Id));
			}
		}

		private readonly List<CBodyTypeEffect> _dataList;

		private Dictionary<(cfg.character.EBattleBodyType, int), CBodyTypeEffect> _dataMapUnion;

		public override string NameSpace => "effect";

		public List<CBodyTypeEffect> DataList => _dataList;

		public static bool TryGetOverride(cfg.character.EBattleBodyType bodyType, int effectId, out string prefab, out bool suppress)
		{
			int num = 6;
			CBodyTypeEffect cBodyTypeEffect = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				case 5:
					cBodyTypeEffect = ((TbBodyTypeEffect)(((Tables)(CfgManager.tables)).TbBodyTypeEffect)).Get((cfg.character.EBattleBodyType)((int)bodyType), (effectId));
					num = ((cBodyTypeEffect != null) ? 3 : 0);
					break;
				default:
					prefab = null;
					suppress = (byte)(0) != 0;
					num = ((bodyType == cfg.character.EBattleBodyType.None) ? 2 : 5);
					break;
				case 0:
					return (byte)(0) != 0;
				case 3:
					num = ((!string.IsNullOrEmpty(((CBodyTypeEffect)(cBodyTypeEffect)).EffectPrefab)) ? 4 : 1);
					break;
				case 1:
					suppress = (byte)(1) != 0;
					return (byte)(1) != 0;
				case 4:
					prefab = ((CBodyTypeEffect)(cBodyTypeEffect)).EffectPrefab;
					return (byte)(1) != 0;
				}
			}
		}

		public TbBodyTypeEffect(ByteBuf _buf)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((num2 <= ExprUtility.Multiply((-1691519837), (0))) ? 0 : 3);
					break;
				default:
					base..ctor();
					_dataList = new List<CBodyTypeEffect>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0039;
				case 3:
				{
					CBodyTypeEffect item = CBodyTypeEffect.DeserializeCBodyTypeEffect((ByteBuf)(_buf));
					_dataList.Add(item);
					num2 -= 1;
					goto IL_0039;
				}
				case 0:
					{
						_dataMapUnion = new Dictionary<(cfg.character.EBattleBodyType, int), CBodyTypeEffect>();
						List<CBodyTypeEffect>.Enumerator enumerator = _dataList.GetEnumerator();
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
								CBodyTypeEffect current = enumerator.Current;
								_dataMapUnion.Add((((CBodyTypeEffect)(current)).BattleBodyType, ((CBodyTypeEffect)(current)).Id), current);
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
					IL_0039:
					num = 2;
					break;
				}
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
			CBodyTypeEffect cBodyTypeEffect = default;
						goto __obf_state_1834_default;
			__obf_state_1834_default:
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0038;
			__obf_state_1834_3:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((CBodyTypeEffect)(_dataMapUnion[(((CBodyTypeEffect)(cBodyTypeEffect)).BattleBodyType, ((CBodyTypeEffect)(cBodyTypeEffect)).Id)])).ReDeserialize((ByteBuf)(_buf));
				goto IL_0040;
			__obf_state_1834_2:
				num2 = ExprUtility.Subtract((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
				goto IL_0038;
			__obf_state_1834_4:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				cBodyTypeEffect = CBodyTypeEffect.DeserializeCBodyTypeEffect((ByteBuf)(_buf));
				if (!((TableBase<CBodyTypeEffect>)(this)).AddItem((CBodyTypeEffect)(cBodyTypeEffect)))
				{
					goto __obf_state_1834_3;
				}
				goto IL_0040;
			__obf_state_1834_0:
				{
					if (num2 > ExprUtility.Multiply((-1691519837), (0)))
					{
						goto __obf_state_1834_4;
					}
					return;
				}
			IL_0038:
				goto __obf_state_1834_0;
			IL_0040:
				goto __obf_state_1834_2;


		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			List<CBodyTypeEffect> list = default;
			Func<CBodyTypeEffect, ValueDropdownItem> func = default;
			while (true)
			{
				List<CBodyTypeEffect> list2;
				Func<CBodyTypeEffect, ValueDropdownItem> func2;
				switch (num)
				{
				case 2:
					list2 = list;
					func2 = (<>c.<>9__7_0 = (CBodyTypeEffect x) => new ValueDropdownItem((((CBodyTypeEffect)(x)).BattleBodyType, ((CBodyTypeEffect)(x)).Id).ToString() + " " + ((CBodyTypeEffect)(x)).DisplayName(), (((CBodyTypeEffect)(x)).BattleBodyType, ((CBodyTypeEffect)(x)).Id)));
					goto IL_0057;
				default:
					list2 = _dataList;
					func2 = <>c.<>9__7_0;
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
						return ((IEnumerable<CBodyTypeEffect>)(list)).Select((Func<CBodyTypeEffect, ValueDropdownItem>)(func));
					}
					IL_0057:
					func = func2;
					list = list2;
					num = 0;
					break;
				}
			}
		}

		public override bool AddItem(CBodyTypeEffect item)
		{
			int num = ((item == null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = (_dataMapUnion.TryAdd((((CBodyTypeEffect)(item)).BattleBodyType, ((CBodyTypeEffect)(item)).Id), item) ? 3 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CBodyTypeEffect item)
		{
			int num = ((item != null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((!_dataList.Remove(item)) ? 3 : 2);
					break;
				case 2:
					_dataMapUnion.Remove((((CBodyTypeEffect)(item)).BattleBodyType, ((CBodyTypeEffect)(item)).Id));
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable GetDataList()
		{
			return _dataList;
		}

		public CBodyTypeEffect Get(cfg.character.EBattleBodyType BattleBodyType, int id)
		{
			switch (0)
			{
			default:
			{
				if (!_dataMapUnion.TryGetValue((BattleBodyType, id), out var value))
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
				List<CBodyTypeEffect>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CBodyTypeEffect)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CBodyTypeEffect>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CBodyTypeEffect)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
