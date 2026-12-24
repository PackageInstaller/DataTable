namespace cfg.Phone
{
	public class TbPhoneDirectory : TableBase<PhoneDirectory>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<PhoneDirectory, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(PhoneDirectory x)
			{
				return new ValueDropdownItem(((PhoneDirectory)(x)).ID + " " + ((PhoneDirectory)(x)).DisplayName(), ((PhoneDirectory)(x)).ID);
			}
		}

		private readonly Dictionary<int, PhoneDirectory> _dataMap;

		private readonly List<PhoneDirectory> _dataList;

		public override string NameSpace => "Phone";

		public Dictionary<int, PhoneDirectory> DataMap => _dataMap;

		public List<PhoneDirectory> DataList => _dataList;

		public PhoneDirectory this[int key] => _dataMap[key];

		public TbPhoneDirectory(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1590_default;
			__obf_state_1590_0:
				if (num2 > 0)
				{
					goto __obf_state_1590_2;
				}
				return;
			__obf_state_1590_2:
				{
					PhoneDirectory phoneDirectory = PhoneDirectory.DeserializePhoneDirectory((ByteBuf)(_buf));
					_dataList.Add(phoneDirectory);
					_dataMap.Add(((PhoneDirectory)(phoneDirectory)).ID, phoneDirectory);
					num2 -= 1;
					goto IL_001a;
				}
			__obf_state_1590_default:
				{
					base..ctor();
					_dataMap = new Dictionary<int, PhoneDirectory>();
					_dataList = new List<PhoneDirectory>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_001a;
				}
			IL_001a:
				goto __obf_state_1590_0;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 0;
			int num3 = default;
			int num2 = default;
			PhoneDirectory phoneDirectory = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (num3 > 0)
					{
						num = 4;
						continue;
					}
					return;
				default:
					num3 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 1:
					num3 -= 1;
					break;
				case 2:
					((ByteBuf)(_buf)).ReaderIndex = (num2);
					((PhoneDirectory)(_dataMap[((PhoneDirectory)(phoneDirectory)).ID])).ReDeserialize((ByteBuf)(_buf));
					goto IL_0095;
				case 4:
					{
						num2 = ((ByteBuf)(_buf)).ReaderIndex;
						phoneDirectory = PhoneDirectory.DeserializePhoneDirectory((ByteBuf)(_buf));
						if (!((TableBase<PhoneDirectory>)(this)).AddItem((PhoneDirectory)(phoneDirectory)))
						{
							num = 2;
							continue;
						}
						goto IL_0095;
					}
					IL_0095:
					num = 1;
					continue;
				}
				num = 3;
			}
		}

		public override bool AddItem(PhoneDirectory item)
		{
			int num = ((item != null) ? 2 : 1);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = (_dataMap.TryAdd(((PhoneDirectory)(item)).ID, item) ? 3 : 0);
					break;
				case 3:
					_dataList.Add(item);
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(PhoneDirectory item)
		{
			int num = ((item == null) ? 0 : 1);
			while (true)
			{
				switch (num)
				{
				case 2:
					_dataMap.Remove(((PhoneDirectory)(item)).ID);
					return (byte)(1) != 0;
				case 1:
					num = (_dataList.Remove(item) ? 2 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			List<PhoneDirectory> list = default;
			Func<PhoneDirectory, ValueDropdownItem> func = default;
			while (true)
			{
				List<PhoneDirectory> list2;
				Func<PhoneDirectory, ValueDropdownItem> func2;
				switch (num)
				{
				case 1:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (PhoneDirectory x) => new ValueDropdownItem(((PhoneDirectory)(x)).ID + " " + ((PhoneDirectory)(x)).DisplayName(), ((PhoneDirectory)(x)).ID));
					goto IL_0057;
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
				case 0:
					{
						return ((IEnumerable<PhoneDirectory>)(list)).Select((Func<PhoneDirectory, ValueDropdownItem>)(func));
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

		public PhoneDirectory GetOrDefault(int key)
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

		public PhoneDirectory Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<PhoneDirectory>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((PhoneDirectory)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<PhoneDirectory>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((PhoneDirectory)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
