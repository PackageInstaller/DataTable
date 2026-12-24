namespace cfg.SystemJump
{
	public class TbSystemJump : TableBase<CSystemJumpConf>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CSystemJumpConf, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CSystemJumpConf x)
			{
				return new ValueDropdownItem(((cfg.SystemJump.CSystemJumpConf)(x)).JumpId + " " + ((cfg.SystemJump.CSystemJumpConf)(x)).DisplayName(), ((cfg.SystemJump.CSystemJumpConf)(x)).JumpId);
			}
		}

		private readonly Dictionary<int, CSystemJumpConf> _dataMap;

		private readonly List<CSystemJumpConf> _dataList;

		public override string NameSpace => "SystemJump";

		public Dictionary<int, CSystemJumpConf> DataMap => _dataMap;

		public List<CSystemJumpConf> DataList => _dataList;

		public CSystemJumpConf this[int key] => _dataMap[key];

		public TbSystemJump(ByteBuf _buf)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					CSystemJumpConf cSystemJumpConf = cfg.SystemJump.CSystemJumpConf.DeserializeCSystemJumpConf((ByteBuf)(_buf));
					_dataList.Add(cSystemJumpConf);
					_dataMap.Add(((cfg.SystemJump.CSystemJumpConf)(cSystemJumpConf)).JumpId, cSystemJumpConf);
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				}
				default:
					base..ctor();
					_dataMap = new Dictionary<int, CSystemJumpConf>();
					_dataList = new List<CSystemJumpConf>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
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
			int num3 = default;
			CSystemJumpConf cSystemJumpConf = default;
			int num2 = default;
						goto __obf_state_1512_default;
			__obf_state_1512_0:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				cSystemJumpConf = cfg.SystemJump.CSystemJumpConf.DeserializeCSystemJumpConf((ByteBuf)(_buf));
				if (!((TableBase<cfg.SystemJump.CSystemJumpConf>)(this)).AddItem((cfg.SystemJump.CSystemJumpConf)(cSystemJumpConf)))
				{
					goto __obf_state_1512_4;
				}
				goto IL_0055;
			__obf_state_1512_4:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((cfg.SystemJump.CSystemJumpConf)(_dataMap[((cfg.SystemJump.CSystemJumpConf)(cSystemJumpConf)).JumpId])).ReDeserialize((ByteBuf)(_buf));
				goto IL_0055;
			__obf_state_1512_3:
				if (num2 > 0)
				{
					goto __obf_state_1512_0;
				}
				return;
			__obf_state_1512_2:
				num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_0025;
			__obf_state_1512_default:
				{
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0025;
				}
			IL_0025:
				goto __obf_state_1512_3;
			IL_0055:
				goto __obf_state_1512_2;


		}

		public override bool AddItem(CSystemJumpConf item)
		{
			int num = ((item != null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 1:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					num = ((!_dataMap.TryAdd(((cfg.SystemJump.CSystemJumpConf)(item)).JumpId, item)) ? 2 : 1);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(CSystemJumpConf item)
		{
			int num = ((item == null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = (_dataList.Remove(item) ? 3 : 2);
					break;
				case 3:
					_dataMap.Remove(((cfg.SystemJump.CSystemJumpConf)(item)).JumpId);
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			Func<CSystemJumpConf, ValueDropdownItem> func = default;
			List<CSystemJumpConf> list = default;
			while (true)
			{
				List<CSystemJumpConf> list2;
				Func<CSystemJumpConf, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CSystemJumpConf x) => new ValueDropdownItem(((cfg.SystemJump.CSystemJumpConf)(x)).JumpId + " " + ((cfg.SystemJump.CSystemJumpConf)(x)).DisplayName(), ((cfg.SystemJump.CSystemJumpConf)(x)).JumpId));
					goto IL_0057;
				case 0:
					{
						return ((IEnumerable<cfg.SystemJump.CSystemJumpConf>)(list)).Select((Func<cfg.SystemJump.CSystemJumpConf, ValueDropdownItem>)(func));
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

		public CSystemJumpConf GetOrDefault(int key)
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

		public CSystemJumpConf Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CSystemJumpConf>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.SystemJump.CSystemJumpConf)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CSystemJumpConf>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.SystemJump.CSystemJumpConf)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
