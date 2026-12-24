namespace cfg.character
{
	public class TbPuppetFollowInfo : TableBase<CPuppetFollowInfo>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CPuppetFollowInfo, ValueDropdownItem> <>9__6_0;

			internal ValueDropdownItem <RefTbDropDown>b__6_0(CPuppetFollowInfo x)
			{
				return new ValueDropdownItem((((CPuppetFollowInfo)(x)).Id, ((CPuppetFollowInfo)(x)).CharacterId).ToString() + " " + ((CPuppetFollowInfo)(x)).DisplayName(), (((CPuppetFollowInfo)(x)).Id, ((CPuppetFollowInfo)(x)).CharacterId));
			}
		}

		private readonly List<CPuppetFollowInfo> _dataList;

		private Dictionary<(int, int), CPuppetFollowInfo> _dataMapUnion;

		public override string NameSpace => "character";

		public List<CPuppetFollowInfo> DataList => _dataList;

		public TbPuppetFollowInfo(ByteBuf _buf)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					CPuppetFollowInfo item = CPuppetFollowInfo.DeserializeCPuppetFollowInfo((ByteBuf)(_buf));
					_dataList.Add(item);
					num2 -= 1;
					goto IL_0020;
				}
				case 2:
					num = ((num2 > 0) ? 0 : 3);
					break;
				default:
					base..ctor();
					_dataList = new List<CPuppetFollowInfo>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0020;
				case 3:
					{
						_dataMapUnion = new Dictionary<(int, int), CPuppetFollowInfo>();
						List<CPuppetFollowInfo>.Enumerator enumerator = _dataList.GetEnumerator();
						try
						{
							while (true)
							{
								num = 1;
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
								CPuppetFollowInfo current = enumerator.Current;
								_dataMapUnion.Add((((CPuppetFollowInfo)(current)).Id, ((CPuppetFollowInfo)(current)).CharacterId), current);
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
					IL_0020:
					num = 2;
					break;
				}
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
			CPuppetFollowInfo cPuppetFollowInfo = default;
						goto __obf_state_1920_default;
			__obf_state_1920_default:
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0022;
			__obf_state_1920_2:
				num2 -= 1;
				goto IL_0022;
			__obf_state_1920_1:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((CPuppetFollowInfo)(_dataMapUnion[(((CPuppetFollowInfo)(cPuppetFollowInfo)).Id, ((CPuppetFollowInfo)(cPuppetFollowInfo)).CharacterId)])).ReDeserialize((ByteBuf)(_buf));
				goto IL_002a;
			__obf_state_1920_0:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				cPuppetFollowInfo = CPuppetFollowInfo.DeserializeCPuppetFollowInfo((ByteBuf)(_buf));
				if (!((TableBase<CPuppetFollowInfo>)(this)).AddItem((CPuppetFollowInfo)(cPuppetFollowInfo)))
				{
					goto __obf_state_1920_1;
				}
				goto IL_002a;
			__obf_state_1920_4:
				{
					if (num2 > ExprUtility.Multiply((-1691519837), (0)))
					{
						goto __obf_state_1920_0;
					}
					return;
				}
			IL_0022:
				goto __obf_state_1920_4;
			IL_002a:
				goto __obf_state_1920_2;


		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			Func<CPuppetFollowInfo, ValueDropdownItem> func = default;
			List<CPuppetFollowInfo> list = default;
			while (true)
			{
				List<CPuppetFollowInfo> list2;
				Func<CPuppetFollowInfo, ValueDropdownItem> func2;
				switch (num)
				{
				default:
					list2 = _dataList;
					func2 = <>c.<>9__6_0;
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
					func2 = (<>c.<>9__6_0 = (CPuppetFollowInfo x) => new ValueDropdownItem((((CPuppetFollowInfo)(x)).Id, ((CPuppetFollowInfo)(x)).CharacterId).ToString() + " " + ((CPuppetFollowInfo)(x)).DisplayName(), (((CPuppetFollowInfo)(x)).Id, ((CPuppetFollowInfo)(x)).CharacterId)));
					goto IL_0057;
				case 2:
					{
						return ((IEnumerable<CPuppetFollowInfo>)(list)).Select((Func<CPuppetFollowInfo, ValueDropdownItem>)(func));
					}
					IL_0057:
					func = func2;
					list = list2;
					num = 2;
					break;
				}
			}
		}

		public override bool AddItem(CPuppetFollowInfo item)
		{
			int num = ((item != null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 2:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					num = ((!_dataMapUnion.TryAdd((((CPuppetFollowInfo)(item)).Id, ((CPuppetFollowInfo)(item)).CharacterId), item)) ? 3 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(CPuppetFollowInfo item)
		{
			int num = ((item != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((!_dataList.Remove(item)) ? 2 : 1);
					break;
				case 1:
					_dataMapUnion.Remove((((CPuppetFollowInfo)(item)).Id, ((CPuppetFollowInfo)(item)).CharacterId));
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable GetDataList()
		{
			return _dataList;
		}

		public CPuppetFollowInfo Get(int id, int character_id)
		{
			switch (0)
			{
			default:
			{
				if (!_dataMapUnion.TryGetValue((id, character_id), out var value))
				{
					return null;
				}
				return value;
			}
			}
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CPuppetFollowInfo>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CPuppetFollowInfo)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CPuppetFollowInfo>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CPuppetFollowInfo)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
