namespace cfg.Profile
{
	public class TbSpecialDevices : TableBase<SpecialDevices>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<SpecialDevices, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(SpecialDevices x)
			{
				return new ValueDropdownItem(((SpecialDevices)(x)).Id + " " + ((SpecialDevices)(x)).DisplayName(), ((SpecialDevices)(x)).Id);
			}
		}

		private readonly Dictionary<int, SpecialDevices> _dataMap;

		private readonly List<SpecialDevices> _dataList;

		public override string NameSpace => "Profile";

		public Dictionary<int, SpecialDevices> DataMap => _dataMap;

		public List<SpecialDevices> DataList => _dataList;

		public SpecialDevices this[int key] => _dataMap[key];

		public TbSpecialDevices(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1574_default;
			__obf_state_1574_2:
				{
					SpecialDevices specialDevices = SpecialDevices.DeserializeSpecialDevices((ByteBuf)(_buf));
					_dataList.Add(specialDevices);
					_dataMap.Add(((SpecialDevices)(specialDevices)).Id, specialDevices);
					num2 = ExprUtility.Subtract((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_006b;
				}
			__obf_state_1574_0:
				if (num2 <= 0)
				{
					return;
				}
				goto __obf_state_1574_2;
			__obf_state_1574_default:
				{
					base..ctor();
					_dataMap = new Dictionary<int, SpecialDevices>();
					_dataList = new List<SpecialDevices>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_006b;
				}
			IL_006b:
				goto __obf_state_1574_0;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 0;
			int num3 = default;
			int num2 = default;
			SpecialDevices specialDevices = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (num3 > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 3;
						continue;
					}
					return;
				case 1:
					((ByteBuf)(_buf)).ReaderIndex = (num2);
					((SpecialDevices)(_dataMap[((SpecialDevices)(specialDevices)).Id])).ReDeserialize((ByteBuf)(_buf));
					goto IL_002a;
				case 4:
					num3 -= ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				default:
					num3 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 3:
					{
						num2 = ((ByteBuf)(_buf)).ReaderIndex;
						specialDevices = SpecialDevices.DeserializeSpecialDevices((ByteBuf)(_buf));
						if (!((TableBase<SpecialDevices>)(this)).AddItem((SpecialDevices)(specialDevices)))
						{
							num = 1;
							continue;
						}
						goto IL_002a;
					}
					IL_002a:
					num = 4;
					continue;
				}
				num = 2;
			}
		}

		public override bool AddItem(SpecialDevices item)
		{
			int num = ((item != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = (_dataMap.TryAdd(((SpecialDevices)(item)).Id, item) ? 1 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(SpecialDevices item)
		{
			int num = ((item == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 2:
					_dataMap.Remove(((SpecialDevices)(item)).Id);
					return (byte)(1) != 0;
				case 3:
					num = (_dataList.Remove(item) ? 2 : 1);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			Func<SpecialDevices, ValueDropdownItem> func = default;
			List<SpecialDevices> list = default;
			while (true)
			{
				List<SpecialDevices> list2;
				Func<SpecialDevices, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (SpecialDevices x) => new ValueDropdownItem(((SpecialDevices)(x)).Id + " " + ((SpecialDevices)(x)).DisplayName(), ((SpecialDevices)(x)).Id));
					goto IL_0057;
				case 0:
					{
						return ((IEnumerable<SpecialDevices>)(list)).Select((Func<SpecialDevices, ValueDropdownItem>)(func));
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

		public SpecialDevices GetOrDefault(int key)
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

		public SpecialDevices Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<SpecialDevices>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((SpecialDevices)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<SpecialDevices>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((SpecialDevices)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
