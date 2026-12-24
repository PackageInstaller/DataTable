namespace cfg.MainInterface
{
	public class TbLobbyLivePerformance : TableBase<CLobbyLivePerformance>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CLobbyLivePerformance, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CLobbyLivePerformance x)
			{
				return new ValueDropdownItem(((CLobbyLivePerformance)(x)).Id.ToString() + " " + ((CLobbyLivePerformance)(x)).DisplayName(), ((CLobbyLivePerformance)(x)).Id);
			}
		}

		private readonly Dictionary<cfg.ip_character.IPCharacterEnum, CLobbyLivePerformance> _dataMap;

		private readonly List<CLobbyLivePerformance> _dataList;

		public override string NameSpace => "MainInterface";

		public Dictionary<cfg.ip_character.IPCharacterEnum, CLobbyLivePerformance> DataMap => _dataMap;

		public List<CLobbyLivePerformance> DataList => _dataList;

		public CLobbyLivePerformance this[cfg.ip_character.IPCharacterEnum key] => _dataMap[key];

		public TbLobbyLivePerformance(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					base..ctor();
					_dataMap = new Dictionary<cfg.ip_character.IPCharacterEnum, CLobbyLivePerformance>();
					_dataList = new List<CLobbyLivePerformance>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 2:
				{
					CLobbyLivePerformance cLobbyLivePerformance = CLobbyLivePerformance.DeserializeCLobbyLivePerformance((ByteBuf)(_buf));
					_dataList.Add(cLobbyLivePerformance);
					_dataMap.Add(((CLobbyLivePerformance)(cLobbyLivePerformance)).Id, cLobbyLivePerformance);
					num2 -= 1;
					break;
				}
				case 1:
					if (num2 <= 0)
					{
						return;
					}
					num = 2;
					continue;
				}
				num = 1;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
			CLobbyLivePerformance cLobbyLivePerformance = default;
						goto __obf_state_1815_default;
			__obf_state_1815_4:
				if (num2 > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_1815_0;
				}
				return;
			__obf_state_1815_1:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((CLobbyLivePerformance)(_dataMap[((CLobbyLivePerformance)(cLobbyLivePerformance)).Id])).ReDeserialize((ByteBuf)(_buf));
				goto IL_00a8;
			__obf_state_1815_0:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				cLobbyLivePerformance = CLobbyLivePerformance.DeserializeCLobbyLivePerformance((ByteBuf)(_buf));
				if (!((TableBase<CLobbyLivePerformance>)(this)).AddItem((CLobbyLivePerformance)(cLobbyLivePerformance)))
				{
					goto __obf_state_1815_1;
				}
				goto IL_00a8;
			__obf_state_1815_default:
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0078;
			__obf_state_1815_2:
				{
					num2 -= 1;
					goto IL_0078;
				}
			IL_0078:
				goto __obf_state_1815_4;
			IL_00a8:
				goto __obf_state_1815_2;


		}

		public override bool AddItem(CLobbyLivePerformance item)
		{
			int num = ((item == null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((!_dataMap.TryAdd(((CLobbyLivePerformance)(item)).Id, item)) ? 2 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(CLobbyLivePerformance item)
		{
			int num = ((item == null) ? 0 : 1);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((!_dataList.Remove(item)) ? 3 : 2);
					break;
				case 2:
					_dataMap.Remove(((CLobbyLivePerformance)(item)).Id);
					return (byte)(1) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			List<CLobbyLivePerformance> list = default;
			Func<CLobbyLivePerformance, ValueDropdownItem> func = default;
			while (true)
			{
				List<CLobbyLivePerformance> list2;
				Func<CLobbyLivePerformance, ValueDropdownItem> func2;
				switch (num)
				{
				case 0:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CLobbyLivePerformance x) => new ValueDropdownItem(((CLobbyLivePerformance)(x)).Id.ToString() + " " + ((CLobbyLivePerformance)(x)).DisplayName(), ((CLobbyLivePerformance)(x)).Id));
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
						return ((IEnumerable<CLobbyLivePerformance>)(list)).Select((Func<CLobbyLivePerformance, ValueDropdownItem>)(func));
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

		public CLobbyLivePerformance GetOrDefault(cfg.ip_character.IPCharacterEnum key)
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

		public CLobbyLivePerformance Get(cfg.ip_character.IPCharacterEnum key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CLobbyLivePerformance>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CLobbyLivePerformance)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CLobbyLivePerformance>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CLobbyLivePerformance)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
