namespace cfg.Assist
{
	public class TbAssistEffectConf : TableBase<CAssistEffectConf>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CAssistEffectConf, ValueDropdownItem> <>9__6_0;

			internal ValueDropdownItem <RefTbDropDown>b__6_0(CAssistEffectConf x)
			{
				return new ValueDropdownItem((((cfg.Assist.CAssistEffectConf)(x)).AssistEffectId, ((cfg.Assist.CAssistEffectConf)(x)).AssistEffectLv).ToString() + " " + ((cfg.Assist.CAssistEffectConf)(x)).DisplayName(), (((cfg.Assist.CAssistEffectConf)(x)).AssistEffectId, ((cfg.Assist.CAssistEffectConf)(x)).AssistEffectLv));
			}
		}

		private readonly List<CAssistEffectConf> _dataList;

		private Dictionary<(int, int), CAssistEffectConf> _dataMapUnion;

		public override string NameSpace => "Assist";

		public List<CAssistEffectConf> DataList => _dataList;

		public TbAssistEffectConf(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					base..ctor();
					_dataList = new List<CAssistEffectConf>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0051;
				case 3:
					num = ((num2 <= 0) ? 1 : 2);
					break;
				case 2:
				{
					CAssistEffectConf item = cfg.Assist.CAssistEffectConf.DeserializeCAssistEffectConf((ByteBuf)(_buf));
					_dataList.Add(item);
					num2 = ExprUtility.Subtract((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0051;
				}
				case 1:
					{
						_dataMapUnion = new Dictionary<(int, int), CAssistEffectConf>();
						List<CAssistEffectConf>.Enumerator enumerator = _dataList.GetEnumerator();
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
										if (!enumerator.MoveNext())
										{
											return;
										}
										num = 1;
										continue;
									}
									break;
								}
								CAssistEffectConf current = enumerator.Current;
								_dataMapUnion.Add((((cfg.Assist.CAssistEffectConf)(current)).AssistEffectId, ((cfg.Assist.CAssistEffectConf)(current)).AssistEffectLv), current);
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
					IL_0051:
					num = 3;
					break;
				}
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
			CAssistEffectConf cAssistEffectConf = default;
						goto __obf_state_1743_default;
			__obf_state_1743_3:
				num2 -= 1;
				goto IL_00d6;
			__obf_state_1743_0:
				if (num2 <= 0)
				{
					return;
				}
				goto __obf_state_1743_1;
			__obf_state_1743_2:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((cfg.Assist.CAssistEffectConf)(_dataMapUnion[(((cfg.Assist.CAssistEffectConf)(cAssistEffectConf)).AssistEffectId, ((cfg.Assist.CAssistEffectConf)(cAssistEffectConf)).AssistEffectLv)])).ReDeserialize((ByteBuf)(_buf));
				goto IL_0095;
			__obf_state_1743_1:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				cAssistEffectConf = cfg.Assist.CAssistEffectConf.DeserializeCAssistEffectConf((ByteBuf)(_buf));
				if (!((TableBase<cfg.Assist.CAssistEffectConf>)(this)).AddItem((cfg.Assist.CAssistEffectConf)(cAssistEffectConf)))
				{
					goto __obf_state_1743_2;
				}
				goto IL_0095;
			__obf_state_1743_default:
				{
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_00d6;
				}
			IL_0095:
				goto __obf_state_1743_3;
			IL_00d6:
				goto __obf_state_1743_0;


		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			List<CAssistEffectConf> list = default;
			Func<CAssistEffectConf, ValueDropdownItem> func = default;
			while (true)
			{
				List<CAssistEffectConf> list2;
				Func<CAssistEffectConf, ValueDropdownItem> func2;
				switch (num)
				{
				case 1:
					list2 = list;
					func2 = (<>c.<>9__6_0 = (CAssistEffectConf x) => new ValueDropdownItem((((cfg.Assist.CAssistEffectConf)(x)).AssistEffectId, ((cfg.Assist.CAssistEffectConf)(x)).AssistEffectLv).ToString() + " " + ((cfg.Assist.CAssistEffectConf)(x)).DisplayName(), (((cfg.Assist.CAssistEffectConf)(x)).AssistEffectId, ((cfg.Assist.CAssistEffectConf)(x)).AssistEffectLv)));
					goto IL_0057;
				default:
					list2 = _dataList;
					func2 = <>c.<>9__6_0;
					if (func2 == null)
					{
						func = func2;
						list = list2;
						num = 1;
						break;
					}
					goto IL_0057;
				case 0:
					{
						return ((IEnumerable<cfg.Assist.CAssistEffectConf>)(list)).Select((Func<cfg.Assist.CAssistEffectConf, ValueDropdownItem>)(func));
					}
					IL_0057:
					func = func2;
					list = list2;
					num = 0;
					break;
				}
			}
		}

		public override bool AddItem(CAssistEffectConf item)
		{
			int num = ((item != null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 1:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 3:
					num = ((!_dataMapUnion.TryAdd((((cfg.Assist.CAssistEffectConf)(item)).AssistEffectId, ((cfg.Assist.CAssistEffectConf)(item)).AssistEffectLv), item)) ? 2 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CAssistEffectConf item)
		{
			int num = ((item == null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 3:
					_dataMapUnion.Remove((((cfg.Assist.CAssistEffectConf)(item)).AssistEffectId, ((cfg.Assist.CAssistEffectConf)(item)).AssistEffectLv));
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					num = (_dataList.Remove(item) ? 3 : 2);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable GetDataList()
		{
			return _dataList;
		}

		public CAssistEffectConf Get(int AssistEffectId, int AssistEffectLv)
		{
			switch (0)
			{
			default:
			{
				if (!_dataMapUnion.TryGetValue((AssistEffectId, AssistEffectLv), out var value))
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
				List<CAssistEffectConf>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.Assist.CAssistEffectConf)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CAssistEffectConf>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.Assist.CAssistEffectConf)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
