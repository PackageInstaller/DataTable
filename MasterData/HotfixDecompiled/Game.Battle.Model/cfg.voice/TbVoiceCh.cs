namespace cfg.voice
{
	public class TbVoiceCh : TableBase<CVoice>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CVoice, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CVoice x)
			{
				return new ValueDropdownItem(((CVoice)(x)).Id + " " + ((CVoice)(x)).DisplayName(), ((CVoice)(x)).Id);
			}
		}

		private readonly Dictionary<string, CVoice> _dataMap;

		private readonly List<CVoice> _dataList;

		public override string NameSpace => "voice";

		public Dictionary<string, CVoice> DataMap => _dataMap;

		public List<CVoice> DataList => _dataList;

		public CVoice this[string key] => _dataMap[key];

		public TbVoiceCh(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1493_default;
			__obf_state_1493_default:
				base..ctor();
				_dataMap = new Dictionary<string, CVoice>();
				_dataList = new List<CVoice>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_001a;
			__obf_state_1493_1:
				if (num2 <= ExprUtility.Multiply((-1691519837), (0)))
				{
					return;
				}
				goto __obf_state_1493_0;
			__obf_state_1493_0:
				{
					CVoice cVoice = CVoice.DeserializeCVoice((ByteBuf)(_buf));
					_dataList.Add(cVoice);
					_dataMap.Add(((CVoice)(cVoice)).Id, cVoice);
					num2 = ExprUtility.Subtract((num2), (1));
					goto IL_001a;
				}
			IL_001a:
				goto __obf_state_1493_1;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			int num3 = default;
			CVoice cVoice = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 1:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cVoice = CVoice.DeserializeCVoice((ByteBuf)(_buf));
					if (!((TableBase<CVoice>)(this)).AddItem((CVoice)(cVoice)))
					{
						num = 4;
						continue;
					}
					goto IL_00bb;
				case 2:
					if (num2 > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 1;
						continue;
					}
					return;
				case 4:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((CVoice)(_dataMap[((CVoice)(cVoice)).Id])).ReDeserialize((ByteBuf)(_buf));
					goto IL_00bb;
				case 3:
					{
						num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
						break;
					}
					IL_00bb:
					num = 3;
					continue;
				}
				num = 2;
			}
		}

		public override bool AddItem(CVoice item)
		{
			int num = ((item == null) ? 2 : 1);
			while (true)
			{
				switch (num)
				{
				case 0:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 1:
					num = ((!_dataMap.TryAdd(((CVoice)(item)).Id, item)) ? 3 : 0);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CVoice item)
		{
			int num = ((item != null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((!_dataList.Remove(item)) ? 1 : 0);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					_dataMap.Remove(((CVoice)(item)).Id);
					return (byte)(1) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			List<CVoice> list = default;
			Func<CVoice, ValueDropdownItem> func = default;
			while (true)
			{
				List<CVoice> list2;
				Func<CVoice, ValueDropdownItem> func2;
				switch (num)
				{
				case 2:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CVoice x) => new ValueDropdownItem(((CVoice)(x)).Id + " " + ((CVoice)(x)).DisplayName(), ((CVoice)(x)).Id));
					goto IL_0057;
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
				case 1:
					{
						return ((IEnumerable<CVoice>)(list)).Select((Func<CVoice, ValueDropdownItem>)(func));
					}
					IL_0057:
					func = func2;
					list = list2;
					num = 1;
					break;
				}
			}
		}

		public override IEnumerable GetDataList()
		{
			return _dataList;
		}

		public CVoice GetOrDefault(string key)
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

		public CVoice Get(string key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CVoice>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CVoice)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CVoice>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CVoice)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
