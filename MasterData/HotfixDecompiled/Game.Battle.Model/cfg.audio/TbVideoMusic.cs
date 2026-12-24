namespace cfg.audio
{
	public class TbVideoMusic : TableBase<CVideoMusic>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CVideoMusic, ValueDropdownItem> <>9__6_0;

			internal ValueDropdownItem <RefTbDropDown>b__6_0(CVideoMusic x)
			{
				return new ValueDropdownItem((((CVideoMusic)(x)).VideoURL, ((CVideoMusic)(x)).State).ToString() + " " + ((CVideoMusic)(x)).DisplayName(), (((CVideoMusic)(x)).VideoURL, ((CVideoMusic)(x)).State));
			}
		}

		private readonly List<CVideoMusic> _dataList;

		private Dictionary<(string, SignalStateType), CVideoMusic> _dataMapUnion;

		public override string NameSpace => "audio";

		public List<CVideoMusic> DataList => _dataList;

		public TbVideoMusic(ByteBuf _buf)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((num2 <= ExprUtility.Multiply((-1691519837), (0))) ? 3 : 0);
					break;
				case 0:
				{
					CVideoMusic item = CVideoMusic.DeserializeCVideoMusic((ByteBuf)(_buf));
					_dataList.Add(item);
					num2 -= 1;
					goto IL_007c;
				}
				default:
					base..ctor();
					_dataList = new List<CVideoMusic>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_007c;
				case 3:
					{
						_dataMapUnion = new Dictionary<(string, SignalStateType), CVideoMusic>();
						List<CVideoMusic>.Enumerator enumerator = _dataList.GetEnumerator();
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
										if (!enumerator.MoveNext())
										{
											return;
										}
										num = 0;
										continue;
									}
									break;
								}
								CVideoMusic current = enumerator.Current;
								_dataMapUnion.Add((((CVideoMusic)(current)).VideoURL, ((CVideoMusic)(current)).State), current);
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
					IL_007c:
					num = 2;
					break;
				}
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			CVideoMusic cVideoMusic = default;
			int num2 = default;
						goto __obf_state_1732_default;
			__obf_state_1732_4:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				cVideoMusic = CVideoMusic.DeserializeCVideoMusic((ByteBuf)(_buf));
				if (!((TableBase<CVideoMusic>)(this)).AddItem((CVideoMusic)(cVideoMusic)))
				{
					goto __obf_state_1732_0;
				}
				goto IL_0079;
			__obf_state_1732_2:
				if (num2 <= ExprUtility.Multiply((-1691519837), (0)))
				{
					return;
				}
				goto __obf_state_1732_4;
			__obf_state_1732_1:
				num2 -= 1;
				goto IL_004d;
			__obf_state_1732_0:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((CVideoMusic)(_dataMapUnion[(((CVideoMusic)(cVideoMusic)).VideoURL, ((CVideoMusic)(cVideoMusic)).State)])).ReDeserialize((ByteBuf)(_buf));
				goto IL_0079;
			__obf_state_1732_default:
				{
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_004d;
				}
			IL_004d:
				goto __obf_state_1732_2;
			IL_0079:
				goto __obf_state_1732_1;


		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			Func<CVideoMusic, ValueDropdownItem> func = default;
			List<CVideoMusic> list = default;
			while (true)
			{
				List<CVideoMusic> list2;
				Func<CVideoMusic, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__6_0 = (CVideoMusic x) => new ValueDropdownItem((((CVideoMusic)(x)).VideoURL, ((CVideoMusic)(x)).State).ToString() + " " + ((CVideoMusic)(x)).DisplayName(), (((CVideoMusic)(x)).VideoURL, ((CVideoMusic)(x)).State)));
					goto IL_0057;
				case 2:
					{
						return ((IEnumerable<CVideoMusic>)(list)).Select((Func<CVideoMusic, ValueDropdownItem>)(func));
					}
					IL_0057:
					func = func2;
					list = list2;
					num = 2;
					break;
				}
			}
		}

		public override bool AddItem(CVideoMusic item)
		{
			int num = ((item == null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((!_dataMapUnion.TryAdd((((CVideoMusic)(item)).VideoURL, ((CVideoMusic)(item)).State), item)) ? 2 : 1);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(CVideoMusic item)
		{
			int num = ((item != null) ? 3 : 2);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 0:
					_dataMapUnion.Remove((((CVideoMusic)(item)).VideoURL, ((CVideoMusic)(item)).State));
					return (byte)(1) != 0;
				case 3:
					num = ((!_dataList.Remove(item)) ? 1 : 0);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override IEnumerable GetDataList()
		{
			return _dataList;
		}

		public CVideoMusic Get(string VideoURL, SignalStateType State)
		{
			switch (0)
			{
			default:
			{
				if (!_dataMapUnion.TryGetValue((VideoURL, State), out var value))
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
				List<CVideoMusic>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CVideoMusic)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CVideoMusic>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CVideoMusic)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
