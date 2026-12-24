namespace cfg.MainInterface
{
	public class TbStoryAvatarPerformance : TableBase<CStoryAvatarPerformance>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CStoryAvatarPerformance, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CStoryAvatarPerformance x)
			{
				return new ValueDropdownItem(((CStoryAvatarPerformance)(x)).PerformId + " " + ((CStoryAvatarPerformance)(x)).DisplayName(), ((CStoryAvatarPerformance)(x)).PerformId);
			}
		}

		private readonly Dictionary<int, CStoryAvatarPerformance> _dataMap;

		private readonly List<CStoryAvatarPerformance> _dataList;

		public override string NameSpace => "MainInterface";

		public Dictionary<int, CStoryAvatarPerformance> DataMap => _dataMap;

		public List<CStoryAvatarPerformance> DataList => _dataList;

		public CStoryAvatarPerformance this[int key] => _dataMap[key];

		public TbStoryAvatarPerformance(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1819_default;
			__obf_state_1819_1:
				{
					CStoryAvatarPerformance cStoryAvatarPerformance = CStoryAvatarPerformance.DeserializeCStoryAvatarPerformance((ByteBuf)(_buf));
					_dataList.Add(cStoryAvatarPerformance);
					_dataMap.Add(((CStoryAvatarPerformance)(cStoryAvatarPerformance)).PerformId, cStoryAvatarPerformance);
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0062;
				}
			__obf_state_1819_0:
				if (num2 > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_1819_1;
				}
				return;
			__obf_state_1819_default:
				{
					base..ctor();
					_dataMap = new Dictionary<int, CStoryAvatarPerformance>();
					_dataList = new List<CStoryAvatarPerformance>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0062;
				}
			IL_0062:
				goto __obf_state_1819_0;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 1;
			int num3 = default;
			int num2 = default;
			CStoryAvatarPerformance cStoryAvatarPerformance = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (num3 <= 0)
					{
						return;
					}
					num = 4;
					continue;
				default:
					num3 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_004b;
				case 3:
					((ByteBuf)(_buf)).ReaderIndex = (num2);
					((CStoryAvatarPerformance)(_dataMap[((CStoryAvatarPerformance)(cStoryAvatarPerformance)).PerformId])).ReDeserialize((ByteBuf)(_buf));
					break;
				case 0:
					num3 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_004b;
				case 4:
					{
						num2 = ((ByteBuf)(_buf)).ReaderIndex;
						cStoryAvatarPerformance = CStoryAvatarPerformance.DeserializeCStoryAvatarPerformance((ByteBuf)(_buf));
						if (!((TableBase<CStoryAvatarPerformance>)(this)).AddItem((CStoryAvatarPerformance)(cStoryAvatarPerformance)))
						{
							num = 3;
							continue;
						}
						break;
					}
					IL_004b:
					num = 2;
					continue;
				}
				num = 0;
			}
		}

		public override bool AddItem(CStoryAvatarPerformance item)
		{
			int num = ((item != null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((!_dataMap.TryAdd(((CStoryAvatarPerformance)(item)).PerformId, item)) ? 1 : 0);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CStoryAvatarPerformance item)
		{
			int num = ((item == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 2:
					_dataMap.Remove(((CStoryAvatarPerformance)(item)).PerformId);
					return (byte)(1) != 0;
				case 3:
					num = (_dataList.Remove(item) ? 2 : 1);
					break;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			Func<CStoryAvatarPerformance, ValueDropdownItem> func = default;
			List<CStoryAvatarPerformance> list = default;
			while (true)
			{
				List<CStoryAvatarPerformance> list2;
				Func<CStoryAvatarPerformance, ValueDropdownItem> func2;
				switch (num)
				{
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
				case 0:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CStoryAvatarPerformance x) => new ValueDropdownItem(((CStoryAvatarPerformance)(x)).PerformId + " " + ((CStoryAvatarPerformance)(x)).DisplayName(), ((CStoryAvatarPerformance)(x)).PerformId));
					goto IL_0057;
				case 1:
					{
						return ((IEnumerable<CStoryAvatarPerformance>)(list)).Select((Func<CStoryAvatarPerformance, ValueDropdownItem>)(func));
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

		public CStoryAvatarPerformance GetOrDefault(int key)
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

		public CStoryAvatarPerformance Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CStoryAvatarPerformance>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CStoryAvatarPerformance)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CStoryAvatarPerformance>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CStoryAvatarPerformance)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
