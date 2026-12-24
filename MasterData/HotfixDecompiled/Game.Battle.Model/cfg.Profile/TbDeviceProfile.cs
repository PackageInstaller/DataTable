namespace cfg.Profile
{
	public class TbDeviceProfile : TableBase<DeviceProfile>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<DeviceProfile, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(DeviceProfile x)
			{
				return new ValueDropdownItem(((DeviceProfile)(x)).Id + " " + ((DeviceProfile)(x)).DisplayName(), ((DeviceProfile)(x)).Id);
			}
		}

		private readonly Dictionary<int, DeviceProfile> _dataMap;

		private readonly List<DeviceProfile> _dataList;

		public override string NameSpace => "Profile";

		public Dictionary<int, DeviceProfile> DataMap => _dataMap;

		public List<DeviceProfile> DataList => _dataList;

		public DeviceProfile this[int key] => _dataMap[key];

		public TbDeviceProfile(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1567_default;
			__obf_state_1567_1:
				{
					DeviceProfile deviceProfile = DeviceProfile.DeserializeDeviceProfile((ByteBuf)(_buf));
					_dataList.Add(deviceProfile);
					_dataMap.Add(((DeviceProfile)(deviceProfile)).Id, deviceProfile);
					num2 = ExprUtility.Subtract((num2), (1));
					goto IL_00b0;
				}
			__obf_state_1567_0:
				if (num2 <= ExprUtility.Multiply((-1691519837), (0)))
				{
					return;
				}
				goto __obf_state_1567_1;
			__obf_state_1567_default:
				{
					base..ctor();
					_dataMap = new Dictionary<int, DeviceProfile>();
					_dataList = new List<DeviceProfile>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_00b0;
				}
			IL_00b0:
				goto __obf_state_1567_0;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			DeviceProfile deviceProfile = default;
			int num2 = default;
						goto __obf_state_1568_default;
			__obf_state_1568_3:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((DeviceProfile)(_dataMap[((DeviceProfile)(deviceProfile)).Id])).ReDeserialize((ByteBuf)(_buf));
				goto IL_00ba;
			__obf_state_1568_default:
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0022;
			__obf_state_1568_0:
				num2 -= 1;
				goto IL_0022;
			__obf_state_1568_4:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				deviceProfile = DeviceProfile.DeserializeDeviceProfile((ByteBuf)(_buf));
				if (!((TableBase<DeviceProfile>)(this)).AddItem((DeviceProfile)(deviceProfile)))
				{
					goto __obf_state_1568_3;
				}
				goto IL_00ba;
			__obf_state_1568_2:
				{
					if (num2 > 0)
					{
						goto __obf_state_1568_4;
					}
					return;
				}
			IL_00ba:
				goto __obf_state_1568_0;
			IL_0022:
				goto __obf_state_1568_2;


		}

		public override bool AddItem(DeviceProfile item)
		{
			int num = ((item == null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 3:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 0:
					num = (_dataMap.TryAdd(((DeviceProfile)(item)).Id, item) ? 3 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(DeviceProfile item)
		{
			int num = ((item != null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((!_dataList.Remove(item)) ? 3 : 0);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					_dataMap.Remove(((DeviceProfile)(item)).Id);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			List<DeviceProfile> list = default;
			Func<DeviceProfile, ValueDropdownItem> func = default;
			while (true)
			{
				List<DeviceProfile> list2;
				Func<DeviceProfile, ValueDropdownItem> func2;
				switch (num)
				{
				case 0:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (DeviceProfile x) => new ValueDropdownItem(((DeviceProfile)(x)).Id + " " + ((DeviceProfile)(x)).DisplayName(), ((DeviceProfile)(x)).Id));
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
				case 1:
					{
						return ((IEnumerable<DeviceProfile>)(list)).Select((Func<DeviceProfile, ValueDropdownItem>)(func));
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

		public DeviceProfile GetOrDefault(int key)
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

		public DeviceProfile Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<DeviceProfile>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((DeviceProfile)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<DeviceProfile>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((DeviceProfile)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
