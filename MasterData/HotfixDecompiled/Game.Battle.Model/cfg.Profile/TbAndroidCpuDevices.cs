namespace cfg.Profile
{
	public class TbAndroidCpuDevices : TableBase<AndroidCpuDevices>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<AndroidCpuDevices, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(AndroidCpuDevices x)
			{
				return new ValueDropdownItem(((AndroidCpuDevices)(x)).Id + " " + ((AndroidCpuDevices)(x)).DisplayName(), ((AndroidCpuDevices)(x)).Id);
			}
		}

		private readonly Dictionary<int, AndroidCpuDevices> _dataMap;

		private readonly List<AndroidCpuDevices> _dataList;

		public override string NameSpace => "Profile";

		public Dictionary<int, AndroidCpuDevices> DataMap => _dataMap;

		public List<AndroidCpuDevices> DataList => _dataList;

		public AndroidCpuDevices this[int key] => _dataMap[key];

		public TbAndroidCpuDevices(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1564_default;
			__obf_state_1564_0:
				{
					AndroidCpuDevices androidCpuDevices = AndroidCpuDevices.DeserializeAndroidCpuDevices((ByteBuf)(_buf));
					_dataList.Add(androidCpuDevices);
					_dataMap.Add(((AndroidCpuDevices)(androidCpuDevices)).Id, androidCpuDevices);
					num2 -= 1;
					goto IL_0069;
				}
			__obf_state_1564_1:
				if (num2 > 0)
				{
					goto __obf_state_1564_0;
				}
				return;
			__obf_state_1564_default:
				{
					base..ctor();
					_dataMap = new Dictionary<int, AndroidCpuDevices>();
					_dataList = new List<AndroidCpuDevices>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0069;
				}
			IL_0069:
				goto __obf_state_1564_1;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num2 = default;
			AndroidCpuDevices androidCpuDevices = default;
			int num3 = default;
						goto __obf_state_1565_default;
			__obf_state_1565_3:
				num2 = ((ByteBuf)(_buf)).ReaderIndex;
				androidCpuDevices = AndroidCpuDevices.DeserializeAndroidCpuDevices((ByteBuf)(_buf));
				if (!((TableBase<AndroidCpuDevices>)(this)).AddItem((AndroidCpuDevices)(androidCpuDevices)))
				{
					goto __obf_state_1565_2;
				}
				goto IL_004a;
			__obf_state_1565_1:
				num3 = ExprUtility.Subtract((num3), (1));
				goto IL_0073;
			__obf_state_1565_default:
				num3 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0073;
			__obf_state_1565_4:
				if (num3 > 0)
				{
					goto __obf_state_1565_3;
				}
				return;
			__obf_state_1565_2:
				{
					((ByteBuf)(_buf)).ReaderIndex = (num2);
					((AndroidCpuDevices)(_dataMap[((AndroidCpuDevices)(androidCpuDevices)).Id])).ReDeserialize((ByteBuf)(_buf));
					goto IL_004a;
				}
			IL_004a:
				goto __obf_state_1565_1;
			IL_0073:
				goto __obf_state_1565_4;


		}

		public override bool AddItem(AndroidCpuDevices item)
		{
			int num = ((item == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = (_dataMap.TryAdd(((AndroidCpuDevices)(item)).Id, item) ? 1 : 2);
					break;
				case 1:
					_dataList.Add(item);
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(AndroidCpuDevices item)
		{
			int num = ((item == null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				case 3:
					_dataMap.Remove(((AndroidCpuDevices)(item)).Id);
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 2:
					num = ((!_dataList.Remove(item)) ? 0 : 3);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			Func<AndroidCpuDevices, ValueDropdownItem> func = default;
			List<AndroidCpuDevices> list = default;
			while (true)
			{
				List<AndroidCpuDevices> list2;
				Func<AndroidCpuDevices, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (AndroidCpuDevices x) => new ValueDropdownItem(((AndroidCpuDevices)(x)).Id + " " + ((AndroidCpuDevices)(x)).DisplayName(), ((AndroidCpuDevices)(x)).Id));
					goto IL_0057;
				case 1:
					{
						return ((IEnumerable<AndroidCpuDevices>)(list)).Select((Func<AndroidCpuDevices, ValueDropdownItem>)(func));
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

		public AndroidCpuDevices GetOrDefault(int key)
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

		public AndroidCpuDevices Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<AndroidCpuDevices>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((AndroidCpuDevices)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<AndroidCpuDevices>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((AndroidCpuDevices)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
