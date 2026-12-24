namespace cfg.VoiceBattle
{
	public class TbVoiceBattleCommon : TableBase<VoiceBattleCommon>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<VoiceBattleCommon, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(VoiceBattleCommon x)
			{
				return new ValueDropdownItem(((VoiceBattleCommon)(x)).ID + " " + ((VoiceBattleCommon)(x)).DisplayName(), ((VoiceBattleCommon)(x)).ID);
			}
		}

		private readonly Dictionary<int, VoiceBattleCommon> _dataMap;

		private readonly List<VoiceBattleCommon> _dataList;

		public override string NameSpace => "VoiceBattle";

		public Dictionary<int, VoiceBattleCommon> DataMap => _dataMap;

		public List<VoiceBattleCommon> DataList => _dataList;

		public VoiceBattleCommon this[int key] => _dataMap[key];

		public TbVoiceBattleCommon(ByteBuf _buf)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (num2 > 0)
					{
						num = 0;
						continue;
					}
					return;
				default:
					base..ctor();
					_dataMap = new Dictionary<int, VoiceBattleCommon>();
					_dataList = new List<VoiceBattleCommon>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 0:
				{
					VoiceBattleCommon voiceBattleCommon = VoiceBattleCommon.DeserializeVoiceBattleCommon((ByteBuf)(_buf));
					_dataList.Add(voiceBattleCommon);
					_dataMap.Add(((VoiceBattleCommon)(voiceBattleCommon)).ID, voiceBattleCommon);
					num2 -= 1;
					break;
				}
				}
				num = 2;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			VoiceBattleCommon voiceBattleCommon = default;
			int num2 = default;
						goto __obf_state_1490_default;
			__obf_state_1490_0:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((VoiceBattleCommon)(_dataMap[((VoiceBattleCommon)(voiceBattleCommon)).ID])).ReDeserialize((ByteBuf)(_buf));
				goto IL_0085;
			__obf_state_1490_1:
				num2 = ExprUtility.Subtract((num2), (1));
				goto IL_007d;
			__obf_state_1490_3:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				voiceBattleCommon = VoiceBattleCommon.DeserializeVoiceBattleCommon((ByteBuf)(_buf));
				if (!((TableBase<VoiceBattleCommon>)(this)).AddItem((VoiceBattleCommon)(voiceBattleCommon)))
				{
					goto __obf_state_1490_0;
				}
				goto IL_0085;
			__obf_state_1490_4:
				if (num2 > 0)
				{
					goto __obf_state_1490_3;
				}
				return;
			__obf_state_1490_default:
				{
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_007d;
				}
			IL_0085:
				goto __obf_state_1490_1;
			IL_007d:
				goto __obf_state_1490_4;


		}

		public override bool AddItem(VoiceBattleCommon item)
		{
			int num = ((item == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 2:
					_dataList.Add(item);
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((!_dataMap.TryAdd(((VoiceBattleCommon)(item)).ID, item)) ? 1 : 2);
					break;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(VoiceBattleCommon item)
		{
			int num = ((item == null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((!_dataList.Remove(item)) ? 2 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					_dataMap.Remove(((VoiceBattleCommon)(item)).ID);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			Func<VoiceBattleCommon, ValueDropdownItem> func = default;
			List<VoiceBattleCommon> list = default;
			while (true)
			{
				List<VoiceBattleCommon> list2;
				Func<VoiceBattleCommon, ValueDropdownItem> func2;
				switch (num)
				{
				default:
					list2 = _dataList;
					func2 = <>c.<>9__8_0;
					if (func2 == null)
					{
						func = func2;
						list = list2;
						num = 1;
						break;
					}
					goto IL_0057;
				case 1:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (VoiceBattleCommon x) => new ValueDropdownItem(((VoiceBattleCommon)(x)).ID + " " + ((VoiceBattleCommon)(x)).DisplayName(), ((VoiceBattleCommon)(x)).ID));
					goto IL_0057;
				case 2:
					{
						return ((IEnumerable<VoiceBattleCommon>)(list)).Select((Func<VoiceBattleCommon, ValueDropdownItem>)(func));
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

		public VoiceBattleCommon GetOrDefault(int key)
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

		public VoiceBattleCommon Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<VoiceBattleCommon>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((VoiceBattleCommon)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<VoiceBattleCommon>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((VoiceBattleCommon)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
