namespace cfg.audio
{
	public class TbCommonAudioSignal : TableBase<CCommonAudioSignal>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CCommonAudioSignal, ValueDropdownItem> <>9__6_0;

			internal ValueDropdownItem <RefTbDropDown>b__6_0(CCommonAudioSignal x)
			{
				return new ValueDropdownItem((((CCommonAudioSignal)(x)).Name, ((CCommonAudioSignal)(x)).State).ToString() + " " + ((CCommonAudioSignal)(x)).DisplayName(), (((CCommonAudioSignal)(x)).Name, ((CCommonAudioSignal)(x)).State));
			}
		}

		private readonly List<CCommonAudioSignal> _dataList;

		private Dictionary<(CommonState, SignalStateType), CCommonAudioSignal> _dataMapUnion;

		public override string NameSpace => "audio";

		public List<CCommonAudioSignal> DataList => _dataList;

		public TbCommonAudioSignal(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					CCommonAudioSignal item = CCommonAudioSignal.DeserializeCCommonAudioSignal((ByteBuf)(_buf));
					_dataList.Add(item);
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_003b;
				}
				case 3:
					num = ((num2 > ExprUtility.Multiply((-1691519837), (0))) ? 2 : 1);
					break;
				default:
					base..ctor();
					_dataList = new List<CCommonAudioSignal>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_003b;
				case 1:
					{
						_dataMapUnion = new Dictionary<(CommonState, SignalStateType), CCommonAudioSignal>();
						List<CCommonAudioSignal>.Enumerator enumerator = _dataList.GetEnumerator();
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
								CCommonAudioSignal current = enumerator.Current;
								_dataMapUnion.Add((((CCommonAudioSignal)(current)).Name, ((CCommonAudioSignal)(current)).State), current);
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
					IL_003b:
					num = 3;
					break;
				}
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
			CCommonAudioSignal cCommonAudioSignal = default;
						goto __obf_state_1722_default;
			__obf_state_1722_default:
				num3 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0038;
			__obf_state_1722_3:
				num3 = ExprUtility.Subtract((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
				goto IL_0038;
			__obf_state_1722_2:
				if (num3 > 0)
				{
					goto __obf_state_1722_4;
				}
				return;
			__obf_state_1722_1:
				((ByteBuf)(_buf)).ReaderIndex = (num2);
				((CCommonAudioSignal)(_dataMapUnion[(((CCommonAudioSignal)(cCommonAudioSignal)).Name, ((CCommonAudioSignal)(cCommonAudioSignal)).State)])).ReDeserialize((ByteBuf)(_buf));
				goto IL_00dc;
			__obf_state_1722_4:
				{
					num2 = ((ByteBuf)(_buf)).ReaderIndex;
					cCommonAudioSignal = CCommonAudioSignal.DeserializeCCommonAudioSignal((ByteBuf)(_buf));
					if (!((TableBase<CCommonAudioSignal>)(this)).AddItem((CCommonAudioSignal)(cCommonAudioSignal)))
					{
						goto __obf_state_1722_1;
					}
					goto IL_00dc;
				}
			IL_00dc:
				goto __obf_state_1722_3;
			IL_0038:
				goto __obf_state_1722_2;


		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			List<CCommonAudioSignal> list = default;
			Func<CCommonAudioSignal, ValueDropdownItem> func = default;
			while (true)
			{
				List<CCommonAudioSignal> list2;
				Func<CCommonAudioSignal, ValueDropdownItem> func2;
				switch (num)
				{
				case 1:
					list2 = list;
					func2 = (<>c.<>9__6_0 = (CCommonAudioSignal x) => new ValueDropdownItem((((CCommonAudioSignal)(x)).Name, ((CCommonAudioSignal)(x)).State).ToString() + " " + ((CCommonAudioSignal)(x)).DisplayName(), (((CCommonAudioSignal)(x)).Name, ((CCommonAudioSignal)(x)).State)));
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
				case 2:
					{
						return ((IEnumerable<CCommonAudioSignal>)(list)).Select((Func<CCommonAudioSignal, ValueDropdownItem>)(func));
					}
					IL_0057:
					func = func2;
					list = list2;
					num = 2;
					break;
				}
			}
		}

		public override bool AddItem(CCommonAudioSignal item)
		{
			int num = ((item == null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 3:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 0:
					num = ((!_dataMapUnion.TryAdd((((CCommonAudioSignal)(item)).Name, ((CCommonAudioSignal)(item)).State), item)) ? 1 : 3);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(CCommonAudioSignal item)
		{
			int num = ((item == null) ? 0 : 1);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((!_dataList.Remove(item)) ? 3 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
					_dataMapUnion.Remove((((CCommonAudioSignal)(item)).Name, ((CCommonAudioSignal)(item)).State));
					return (byte)(1) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override IEnumerable GetDataList()
		{
			return _dataList;
		}

		public CCommonAudioSignal Get(CommonState Name, SignalStateType State)
		{
			switch (0)
			{
			default:
			{
				if (!_dataMapUnion.TryGetValue((Name, State), out var value))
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
				List<CCommonAudioSignal>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CCommonAudioSignal)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CCommonAudioSignal>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CCommonAudioSignal)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
