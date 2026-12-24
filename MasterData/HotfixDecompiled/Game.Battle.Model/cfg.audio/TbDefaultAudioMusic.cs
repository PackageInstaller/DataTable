namespace cfg.audio
{
	public class TbDefaultAudioMusic : TableBase<CDefaultAudioMusic>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CDefaultAudioMusic, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CDefaultAudioMusic x)
			{
				return new ValueDropdownItem(((CDefaultAudioMusic)(x)).AudioSignal.ToString() + " " + ((CDefaultAudioMusic)(x)).DisplayName(), ((CDefaultAudioMusic)(x)).AudioSignal);
			}
		}

		private readonly Dictionary<AudioSignal, CDefaultAudioMusic> _dataMap;

		private readonly List<CDefaultAudioMusic> _dataList;

		public override string NameSpace => "audio";

		public Dictionary<AudioSignal, CDefaultAudioMusic> DataMap => _dataMap;

		public List<CDefaultAudioMusic> DataList => _dataList;

		public CDefaultAudioMusic this[AudioSignal key] => _dataMap[key];

		public TbDefaultAudioMusic(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1725_default;
			__obf_state_1725_1:
				{
					CDefaultAudioMusic cDefaultAudioMusic = CDefaultAudioMusic.DeserializeCDefaultAudioMusic((ByteBuf)(_buf));
					_dataList.Add(cDefaultAudioMusic);
					_dataMap.Add(((CDefaultAudioMusic)(cDefaultAudioMusic)).AudioSignal, cDefaultAudioMusic);
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_006a;
				}
			__obf_state_1725_0:
				if (num2 > 0)
				{
					goto __obf_state_1725_1;
				}
				return;
			__obf_state_1725_default:
				{
					base..ctor();
					_dataMap = new Dictionary<AudioSignal, CDefaultAudioMusic>();
					_dataList = new List<CDefaultAudioMusic>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_006a;
				}
			IL_006a:
				goto __obf_state_1725_0;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			CDefaultAudioMusic cDefaultAudioMusic = default;
			int num2 = default;
						goto __obf_state_1726_default;
			__obf_state_1726_0:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				cDefaultAudioMusic = CDefaultAudioMusic.DeserializeCDefaultAudioMusic((ByteBuf)(_buf));
				if (!((TableBase<CDefaultAudioMusic>)(this)).AddItem((CDefaultAudioMusic)(cDefaultAudioMusic)))
				{
					goto __obf_state_1726_4;
				}
				goto IL_0097;
			__obf_state_1726_4:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((CDefaultAudioMusic)(_dataMap[((CDefaultAudioMusic)(cDefaultAudioMusic)).AudioSignal])).ReDeserialize((ByteBuf)(_buf));
				goto IL_0097;
			__obf_state_1726_1:
				num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_008c;
			__obf_state_1726_default:
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_008c;
			__obf_state_1726_3:
				{
					if (num2 > 0)
					{
						goto __obf_state_1726_0;
					}
					return;
				}
			IL_0097:
				goto __obf_state_1726_1;
			IL_008c:
				goto __obf_state_1726_3;


		}

		public override bool AddItem(CDefaultAudioMusic item)
		{
			int num = ((item == null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 0:
					num = (_dataMap.TryAdd(((CDefaultAudioMusic)(item)).AudioSignal, item) ? 3 : 1);
					break;
				case 3:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CDefaultAudioMusic item)
		{
			int num = ((item == null) ? 2 : 1);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = (_dataList.Remove(item) ? 0 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
					_dataMap.Remove(((CDefaultAudioMusic)(item)).AudioSignal);
					return (byte)(1) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			Func<CDefaultAudioMusic, ValueDropdownItem> func = default;
			List<CDefaultAudioMusic> list = default;
			while (true)
			{
				List<CDefaultAudioMusic> list2;
				Func<CDefaultAudioMusic, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CDefaultAudioMusic x) => new ValueDropdownItem(((CDefaultAudioMusic)(x)).AudioSignal.ToString() + " " + ((CDefaultAudioMusic)(x)).DisplayName(), ((CDefaultAudioMusic)(x)).AudioSignal));
					goto IL_0057;
				case 0:
					{
						return ((IEnumerable<CDefaultAudioMusic>)(list)).Select((Func<CDefaultAudioMusic, ValueDropdownItem>)(func));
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

		public CDefaultAudioMusic GetOrDefault(AudioSignal key)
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

		public CDefaultAudioMusic Get(AudioSignal key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CDefaultAudioMusic>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CDefaultAudioMusic)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CDefaultAudioMusic>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CDefaultAudioMusic)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
