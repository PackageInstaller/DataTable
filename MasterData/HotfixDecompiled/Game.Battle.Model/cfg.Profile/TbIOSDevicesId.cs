namespace cfg.Profile
{
	public class TbIOSDevicesId : TableBase<IOSDevicesId>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<IOSDevicesId, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(IOSDevicesId x)
			{
				return new ValueDropdownItem(((IOSDevicesId)(x)).CpuId + " " + ((IOSDevicesId)(x)).DisplayName(), ((IOSDevicesId)(x)).CpuId);
			}
		}

		private readonly Dictionary<string, IOSDevicesId> _dataMap;

		private readonly List<IOSDevicesId> _dataList;

		public override string NameSpace => "Profile";

		public Dictionary<string, IOSDevicesId> DataMap => _dataMap;

		public List<IOSDevicesId> DataList => _dataList;

		public IOSDevicesId this[string key] => _dataMap[key];

		public TbIOSDevicesId(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (num2 <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 2;
					continue;
				default:
					base..ctor();
					_dataMap = new Dictionary<string, IOSDevicesId>();
					_dataList = new List<IOSDevicesId>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 2:
				{
					IOSDevicesId iOSDevicesId = IOSDevicesId.DeserializeIOSDevicesId((ByteBuf)(_buf));
					_dataList.Add(iOSDevicesId);
					_dataMap.Add(((IOSDevicesId)(iOSDevicesId)).CpuId, iOSDevicesId);
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				}
				}
				num = 1;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
			IOSDevicesId iOSDevicesId = default;
						goto __obf_state_1569_default;
			__obf_state_1569_4:
				if (num3 <= ExprUtility.Multiply((-1691519837), (0)))
				{
					return;
				}
				goto __obf_state_1569_0;
			__obf_state_1569_default:
				num3 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0022;
			__obf_state_1569_2:
				num3 = ExprUtility.Subtract((num3), (1));
				goto IL_0022;
			__obf_state_1569_0:
				num2 = ((ByteBuf)(_buf)).ReaderIndex;
				iOSDevicesId = IOSDevicesId.DeserializeIOSDevicesId((ByteBuf)(_buf));
				if (!((TableBase<IOSDevicesId>)(this)).AddItem((IOSDevicesId)(iOSDevicesId)))
				{
					goto __obf_state_1569_3;
				}
				goto IL_0032;
			__obf_state_1569_3:
				{
					((ByteBuf)(_buf)).ReaderIndex = (num2);
					((IOSDevicesId)(_dataMap[((IOSDevicesId)(iOSDevicesId)).CpuId])).ReDeserialize((ByteBuf)(_buf));
					goto IL_0032;
				}
			IL_0032:
				goto __obf_state_1569_2;
			IL_0022:
				goto __obf_state_1569_4;


		}

		public override bool AddItem(IOSDevicesId item)
		{
			int num = ((item != null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 1:
					_dataList.Add(item);
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = (_dataMap.TryAdd(((IOSDevicesId)(item)).CpuId, item) ? 1 : 2);
					break;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(IOSDevicesId item)
		{
			int num = ((item == null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = (_dataList.Remove(item) ? 3 : 0);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					_dataMap.Remove(((IOSDevicesId)(item)).CpuId);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			Func<IOSDevicesId, ValueDropdownItem> func = default;
			List<IOSDevicesId> list = default;
			while (true)
			{
				List<IOSDevicesId> list2;
				Func<IOSDevicesId, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (IOSDevicesId x) => new ValueDropdownItem(((IOSDevicesId)(x)).CpuId + " " + ((IOSDevicesId)(x)).DisplayName(), ((IOSDevicesId)(x)).CpuId));
					goto IL_0057;
				case 0:
					{
						return ((IEnumerable<IOSDevicesId>)(list)).Select((Func<IOSDevicesId, ValueDropdownItem>)(func));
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

		public IOSDevicesId GetOrDefault(string key)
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

		public IOSDevicesId Get(string key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<IOSDevicesId>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((IOSDevicesId)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<IOSDevicesId>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((IOSDevicesId)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
