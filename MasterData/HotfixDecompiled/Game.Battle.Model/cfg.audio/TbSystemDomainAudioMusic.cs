namespace cfg.audio
{
	public class TbSystemDomainAudioMusic : TableBase<CSystemDomainAudioMusic>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CSystemDomainAudioMusic, ValueDropdownItem> <>9__6_0;

			internal ValueDropdownItem <RefTbDropDown>b__6_0(CSystemDomainAudioMusic x)
			{
				return new ValueDropdownItem((((CSystemDomainAudioMusic)(x)).PrevSystemDomain, ((CSystemDomainAudioMusic)(x)).NextSystemDomain, ((CSystemDomainAudioMusic)(x)).AudioSignal).ToString() + " " + ((CSystemDomainAudioMusic)(x)).DisplayName(), (((CSystemDomainAudioMusic)(x)).PrevSystemDomain, ((CSystemDomainAudioMusic)(x)).NextSystemDomain, ((CSystemDomainAudioMusic)(x)).AudioSignal));
			}
		}

		private readonly List<CSystemDomainAudioMusic> _dataList;

		private Dictionary<(cfg.SysCommon.ESystemDomainType, cfg.SysCommon.ESystemDomainType, AudioSignal), CSystemDomainAudioMusic> _dataMapUnion;

		public override string NameSpace => "audio";

		public List<CSystemDomainAudioMusic> DataList => _dataList;

		public TbSystemDomainAudioMusic(ByteBuf _buf)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					base..ctor();
					_dataList = new List<CSystemDomainAudioMusic>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_006a;
				case 1:
					num = ((num2 > 0) ? 3 : 0);
					break;
				case 3:
				{
					CSystemDomainAudioMusic item = CSystemDomainAudioMusic.DeserializeCSystemDomainAudioMusic((ByteBuf)(_buf));
					_dataList.Add(item);
					num2 -= 1;
					goto IL_006a;
				}
				case 0:
					{
						_dataMapUnion = new Dictionary<(cfg.SysCommon.ESystemDomainType, cfg.SysCommon.ESystemDomainType, AudioSignal), CSystemDomainAudioMusic>();
						List<CSystemDomainAudioMusic>.Enumerator enumerator = _dataList.GetEnumerator();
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
								CSystemDomainAudioMusic current = enumerator.Current;
								_dataMapUnion.Add((((CSystemDomainAudioMusic)(current)).PrevSystemDomain, ((CSystemDomainAudioMusic)(current)).NextSystemDomain, ((CSystemDomainAudioMusic)(current)).AudioSignal), current);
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
					IL_006a:
					num = 1;
					break;
				}
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			CSystemDomainAudioMusic cSystemDomainAudioMusic = default;
			int num2 = default;
						goto __obf_state_1731_default;
			__obf_state_1731_0:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				cSystemDomainAudioMusic = CSystemDomainAudioMusic.DeserializeCSystemDomainAudioMusic((ByteBuf)(_buf));
				if (!((TableBase<CSystemDomainAudioMusic>)(this)).AddItem((CSystemDomainAudioMusic)(cSystemDomainAudioMusic)))
				{
					goto __obf_state_1731_4;
				}
				goto IL_006b;
			__obf_state_1731_default:
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0063;
			__obf_state_1731_4:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((CSystemDomainAudioMusic)(_dataMapUnion[(((CSystemDomainAudioMusic)(cSystemDomainAudioMusic)).PrevSystemDomain, ((CSystemDomainAudioMusic)(cSystemDomainAudioMusic)).NextSystemDomain, ((CSystemDomainAudioMusic)(cSystemDomainAudioMusic)).AudioSignal)])).ReDeserialize((ByteBuf)(_buf));
				goto IL_006b;
			__obf_state_1731_1:
				num2 = ExprUtility.Subtract((num2), (1));
				goto IL_0063;
			__obf_state_1731_3:
				{
					if (num2 > 0)
					{
						goto __obf_state_1731_0;
					}
					return;
				}
			IL_006b:
				goto __obf_state_1731_1;
			IL_0063:
				goto __obf_state_1731_3;


		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			List<CSystemDomainAudioMusic> list = default;
			Func<CSystemDomainAudioMusic, ValueDropdownItem> func = default;
			while (true)
			{
				List<CSystemDomainAudioMusic> list2;
				Func<CSystemDomainAudioMusic, ValueDropdownItem> func2;
				switch (num)
				{
				case 0:
					list2 = list;
					func2 = (<>c.<>9__6_0 = (CSystemDomainAudioMusic x) => new ValueDropdownItem((((CSystemDomainAudioMusic)(x)).PrevSystemDomain, ((CSystemDomainAudioMusic)(x)).NextSystemDomain, ((CSystemDomainAudioMusic)(x)).AudioSignal).ToString() + " " + ((CSystemDomainAudioMusic)(x)).DisplayName(), (((CSystemDomainAudioMusic)(x)).PrevSystemDomain, ((CSystemDomainAudioMusic)(x)).NextSystemDomain, ((CSystemDomainAudioMusic)(x)).AudioSignal)));
					goto IL_0057;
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
				case 1:
					{
						return ((IEnumerable<CSystemDomainAudioMusic>)(list)).Select((Func<CSystemDomainAudioMusic, ValueDropdownItem>)(func));
					}
					IL_0057:
					func = func2;
					list = list2;
					num = 1;
					break;
				}
			}
		}

		public override bool AddItem(CSystemDomainAudioMusic item)
		{
			int num = ((item != null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 2:
					num = ((!_dataMapUnion.TryAdd((((CSystemDomainAudioMusic)(item)).PrevSystemDomain, ((CSystemDomainAudioMusic)(item)).NextSystemDomain, ((CSystemDomainAudioMusic)(item)).AudioSignal), item)) ? 1 : 0);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CSystemDomainAudioMusic item)
		{
			int num = ((item == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 1:
					_dataMapUnion.Remove((((CSystemDomainAudioMusic)(item)).PrevSystemDomain, ((CSystemDomainAudioMusic)(item)).NextSystemDomain, ((CSystemDomainAudioMusic)(item)).AudioSignal));
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					num = (_dataList.Remove(item) ? 1 : 2);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override IEnumerable GetDataList()
		{
			return _dataList;
		}

		public CSystemDomainAudioMusic Get(cfg.SysCommon.ESystemDomainType PrevSystemDomain, cfg.SysCommon.ESystemDomainType NextSystemDomain, AudioSignal AudioSignal)
		{
			switch (0)
			{
			default:
			{
				if (!_dataMapUnion.TryGetValue((PrevSystemDomain, NextSystemDomain, AudioSignal), out var value))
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
				List<CSystemDomainAudioMusic>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CSystemDomainAudioMusic)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CSystemDomainAudioMusic>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CSystemDomainAudioMusic)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
