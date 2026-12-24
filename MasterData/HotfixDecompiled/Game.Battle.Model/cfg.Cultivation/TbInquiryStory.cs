namespace cfg.Cultivation
{
	public class TbInquiryStory : TableBase<CInquiryStory>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CInquiryStory, ValueDropdownItem> <>9__6_0;

			internal ValueDropdownItem <RefTbDropDown>b__6_0(CInquiryStory x)
			{
				return new ValueDropdownItem((((cfg.Cultivation.CInquiryStory)(x)).ScriptID, ((cfg.Cultivation.CInquiryStory)(x)).ID).ToString() + " " + ((cfg.Cultivation.CInquiryStory)(x)).DisplayName(), (((cfg.Cultivation.CInquiryStory)(x)).ScriptID, ((cfg.Cultivation.CInquiryStory)(x)).ID));
			}
		}

		private readonly List<CInquiryStory> _dataList;

		private Dictionary<(int, int), CInquiryStory> _dataMapUnion;

		public override string NameSpace => "Cultivation";

		public List<CInquiryStory> DataList => _dataList;

		public TbInquiryStory(ByteBuf _buf)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					base..ctor();
					_dataList = new List<CInquiryStory>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0079;
				case 3:
				{
					CInquiryStory item = cfg.Cultivation.CInquiryStory.DeserializeCInquiryStory((ByteBuf)(_buf));
					_dataList.Add(item);
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0079;
				}
				case 0:
					num = ((num2 > 0) ? 3 : 2);
					break;
				case 2:
					{
						_dataMapUnion = new Dictionary<(int, int), CInquiryStory>();
						List<CInquiryStory>.Enumerator enumerator = _dataList.GetEnumerator();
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
								CInquiryStory current = enumerator.Current;
								_dataMapUnion.Add((((cfg.Cultivation.CInquiryStory)(current)).ScriptID, ((cfg.Cultivation.CInquiryStory)(current)).ID), current);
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
					IL_0079:
					num = 0;
					break;
				}
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
			CInquiryStory cInquiryStory = default;
						goto __obf_state_1869_default;
			__obf_state_1869_default:
				num3 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0060;
			__obf_state_1869_4:
				num3 -= 1;
				goto IL_0060;
			__obf_state_1869_0:
				num2 = ((ByteBuf)(_buf)).ReaderIndex;
				cInquiryStory = cfg.Cultivation.CInquiryStory.DeserializeCInquiryStory((ByteBuf)(_buf));
				if (!((TableBase<cfg.Cultivation.CInquiryStory>)(this)).AddItem((cfg.Cultivation.CInquiryStory)(cInquiryStory)))
				{
					goto __obf_state_1869_3;
				}
				goto IL_0040;
			__obf_state_1869_1:
				if (num3 > 0)
				{
					goto __obf_state_1869_0;
				}
				return;
			__obf_state_1869_3:
				{
					((ByteBuf)(_buf)).ReaderIndex = (num2);
					((cfg.Cultivation.CInquiryStory)(_dataMapUnion[(((cfg.Cultivation.CInquiryStory)(cInquiryStory)).ScriptID, ((cfg.Cultivation.CInquiryStory)(cInquiryStory)).ID)])).ReDeserialize((ByteBuf)(_buf));
					goto IL_0040;
				}
			IL_0060:
				goto __obf_state_1869_1;
			IL_0040:
				goto __obf_state_1869_4;


		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			Func<CInquiryStory, ValueDropdownItem> func = default;
			List<CInquiryStory> list = default;
			while (true)
			{
				List<CInquiryStory> list2;
				Func<CInquiryStory, ValueDropdownItem> func2;
				switch (num)
				{
				default:
					list2 = _dataList;
					func2 = <>c.<>9__6_0;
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
					func2 = (<>c.<>9__6_0 = (CInquiryStory x) => new ValueDropdownItem((((cfg.Cultivation.CInquiryStory)(x)).ScriptID, ((cfg.Cultivation.CInquiryStory)(x)).ID).ToString() + " " + ((cfg.Cultivation.CInquiryStory)(x)).DisplayName(), (((cfg.Cultivation.CInquiryStory)(x)).ScriptID, ((cfg.Cultivation.CInquiryStory)(x)).ID)));
					goto IL_0057;
				case 1:
					{
						return ((IEnumerable<cfg.Cultivation.CInquiryStory>)(list)).Select((Func<cfg.Cultivation.CInquiryStory, ValueDropdownItem>)(func));
					}
					IL_0057:
					func = func2;
					list = list2;
					num = 1;
					break;
				}
			}
		}

		public override bool AddItem(CInquiryStory item)
		{
			int num = ((item != null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((!_dataMapUnion.TryAdd((((cfg.Cultivation.CInquiryStory)(item)).ScriptID, ((cfg.Cultivation.CInquiryStory)(item)).ID), item)) ? 1 : 0);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CInquiryStory item)
		{
			int num = ((item == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 1:
					_dataMapUnion.Remove((((cfg.Cultivation.CInquiryStory)(item)).ScriptID, ((cfg.Cultivation.CInquiryStory)(item)).ID));
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					num = (_dataList.Remove(item) ? 1 : 2);
					break;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable GetDataList()
		{
			return _dataList;
		}

		public CInquiryStory Get(int ScriptID, int ID)
		{
			switch (0)
			{
			default:
			{
				if (!_dataMapUnion.TryGetValue((ScriptID, ID), out var value))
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
				List<CInquiryStory>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.Cultivation.CInquiryStory)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CInquiryStory>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.Cultivation.CInquiryStory)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
