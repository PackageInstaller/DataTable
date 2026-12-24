namespace cfg.Profile
{
	public class TbAndroidCpuIds : TableBase<AndroidCpuIds>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<AndroidCpuIds, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(AndroidCpuIds x)
			{
				return new ValueDropdownItem(((AndroidCpuIds)(x)).Id + " " + ((AndroidCpuIds)(x)).DisplayName(), ((AndroidCpuIds)(x)).Id);
			}
		}

		private readonly Dictionary<int, AndroidCpuIds> _dataMap;

		private readonly List<AndroidCpuIds> _dataList;

		public override string NameSpace => "Profile";

		public Dictionary<int, AndroidCpuIds> DataMap => _dataMap;

		public List<AndroidCpuIds> DataList => _dataList;

		public AndroidCpuIds this[int key] => _dataMap[key];

		public TbAndroidCpuIds(ByteBuf _buf)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					base..ctor();
					_dataMap = new Dictionary<int, AndroidCpuIds>();
					_dataList = new List<AndroidCpuIds>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 1:
				{
					AndroidCpuIds androidCpuIds = AndroidCpuIds.DeserializeAndroidCpuIds((ByteBuf)(_buf));
					_dataList.Add(androidCpuIds);
					_dataMap.Add(((AndroidCpuIds)(androidCpuIds)).Id, androidCpuIds);
					num2 -= 1;
					break;
				}
				case 0:
					if (num2 > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 1;
						continue;
					}
					return;
				}
				num = 0;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num2 = default;
			AndroidCpuIds androidCpuIds = default;
			int num3 = default;
						goto __obf_state_1566_default;
			__obf_state_1566_4:
				num2 = ((ByteBuf)(_buf)).ReaderIndex;
				androidCpuIds = AndroidCpuIds.DeserializeAndroidCpuIds((ByteBuf)(_buf));
				if (!((TableBase<AndroidCpuIds>)(this)).AddItem((AndroidCpuIds)(androidCpuIds)))
				{
					goto __obf_state_1566_3;
				}
				goto IL_005a;
			__obf_state_1566_default:
				num3 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_002a;
			__obf_state_1566_2:
				num3 = ExprUtility.Subtract((num3), (1));
				goto IL_002a;
			__obf_state_1566_0:
				if (num3 > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_1566_4;
				}
				return;
			__obf_state_1566_3:
				{
					((ByteBuf)(_buf)).ReaderIndex = (num2);
					((AndroidCpuIds)(_dataMap[((AndroidCpuIds)(androidCpuIds)).Id])).ReDeserialize((ByteBuf)(_buf));
					goto IL_005a;
				}
			IL_005a:
				goto __obf_state_1566_2;
			IL_002a:
				goto __obf_state_1566_0;


		}

		public override bool AddItem(AndroidCpuIds item)
		{
			int num = ((item != null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 2:
					num = ((!_dataMap.TryAdd(((AndroidCpuIds)(item)).Id, item)) ? 3 : 1);
					break;
				case 1:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(AndroidCpuIds item)
		{
			int num = ((item == null) ? 3 : 2);
			while (true)
			{
				switch (num)
				{
				case 0:
					_dataMap.Remove(((AndroidCpuIds)(item)).Id);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
					num = ((!_dataList.Remove(item)) ? 1 : 0);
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
			int num = 1;
			Func<AndroidCpuIds, ValueDropdownItem> func = default;
			List<AndroidCpuIds> list = default;
			while (true)
			{
				List<AndroidCpuIds> list2;
				Func<AndroidCpuIds, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (AndroidCpuIds x) => new ValueDropdownItem(((AndroidCpuIds)(x)).Id + " " + ((AndroidCpuIds)(x)).DisplayName(), ((AndroidCpuIds)(x)).Id));
					goto IL_0057;
				case 2:
					{
						return ((IEnumerable<AndroidCpuIds>)(list)).Select((Func<AndroidCpuIds, ValueDropdownItem>)(func));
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

		public AndroidCpuIds GetOrDefault(int key)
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

		public AndroidCpuIds Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<AndroidCpuIds>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((AndroidCpuIds)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<AndroidCpuIds>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((AndroidCpuIds)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
