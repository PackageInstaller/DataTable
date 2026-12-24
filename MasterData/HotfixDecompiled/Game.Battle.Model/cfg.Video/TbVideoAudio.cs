namespace cfg.Video
{
	public class TbVideoAudio : TableBase<CVideoAudio>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CVideoAudio, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CVideoAudio x)
			{
				return new ValueDropdownItem(((CVideoAudio)(x)).Url + " " + ((CVideoAudio)(x)).DisplayName(), ((CVideoAudio)(x)).Url);
			}
		}

		private readonly Dictionary<string, CVideoAudio> _dataMap;

		private readonly List<CVideoAudio> _dataList;

		public override string NameSpace => "Video";

		public Dictionary<string, CVideoAudio> DataMap => _dataMap;

		public List<CVideoAudio> DataList => _dataList;

		public CVideoAudio this[string key] => _dataMap[key];

		public TbVideoAudio(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1499_default;
			__obf_state_1499_1:
				{
					CVideoAudio cVideoAudio = CVideoAudio.DeserializeCVideoAudio((ByteBuf)(_buf));
					_dataList.Add(cVideoAudio);
					_dataMap.Add(((CVideoAudio)(cVideoAudio)).Url, cVideoAudio);
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0062;
				}
			__obf_state_1499_0:
				if (num2 <= 0)
				{
					return;
				}
				goto __obf_state_1499_1;
			__obf_state_1499_default:
				{
					base..ctor();
					_dataMap = new Dictionary<string, CVideoAudio>();
					_dataList = new List<CVideoAudio>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0062;
				}
			IL_0062:
				goto __obf_state_1499_0;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
			CVideoAudio cVideoAudio = default;
						goto __obf_state_1500_default;
			__obf_state_1500_2:
				num2 = ExprUtility.Subtract((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
				goto IL_0095;
			__obf_state_1500_default:
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0095;
			__obf_state_1500_0:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				cVideoAudio = CVideoAudio.DeserializeCVideoAudio((ByteBuf)(_buf));
				if (!((TableBase<CVideoAudio>)(this)).AddItem((CVideoAudio)(cVideoAudio)))
				{
					goto __obf_state_1500_4;
				}
				goto IL_0052;
			__obf_state_1500_4:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((CVideoAudio)(_dataMap[((CVideoAudio)(cVideoAudio)).Url])).ReDeserialize((ByteBuf)(_buf));
				goto IL_0052;
			__obf_state_1500_1:
				{
					if (num2 > 0)
					{
						goto __obf_state_1500_0;
					}
					return;
				}
			IL_0095:
				goto __obf_state_1500_1;
			IL_0052:
				goto __obf_state_1500_2;


		}

		public override bool AddItem(CVideoAudio item)
		{
			int num = ((item != null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)(0) != 0;
				case 2:
					num = ((!_dataMap.TryAdd(((CVideoAudio)(item)).Url, item)) ? 1 : 0);
					break;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CVideoAudio item)
		{
			int num = ((item != null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					_dataMap.Remove(((CVideoAudio)(item)).Url);
					return (byte)(1) != 0;
				case 3:
					num = ((!_dataList.Remove(item)) ? 2 : 1);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			List<CVideoAudio> list = default;
			Func<CVideoAudio, ValueDropdownItem> func = default;
			while (true)
			{
				List<CVideoAudio> list2;
				Func<CVideoAudio, ValueDropdownItem> func2;
				switch (num)
				{
				case 0:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CVideoAudio x) => new ValueDropdownItem(((CVideoAudio)(x)).Url + " " + ((CVideoAudio)(x)).DisplayName(), ((CVideoAudio)(x)).Url));
					goto IL_0057;
				default:
					list2 = _dataList;
					func2 = <>c.<>9__8_0;
					if (func2 == null)
					{
						func = func2;
						list = list2;
						num = 0;
						break;
					}
					goto IL_0057;
				case 2:
					{
						return ((IEnumerable<CVideoAudio>)(list)).Select((Func<CVideoAudio, ValueDropdownItem>)(func));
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

		public CVideoAudio GetOrDefault(string key)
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

		public CVideoAudio Get(string key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CVideoAudio>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CVideoAudio)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CVideoAudio>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CVideoAudio)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
