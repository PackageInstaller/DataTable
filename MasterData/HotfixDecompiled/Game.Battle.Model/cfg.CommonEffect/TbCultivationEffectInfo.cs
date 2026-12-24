namespace cfg.CommonEffect
{
	public class TbCultivationEffectInfo : TableBase<CCultivationEffectInfo>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CCultivationEffectInfo, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CCultivationEffectInfo x)
			{
				return new ValueDropdownItem(((cfg.CommonEffect.CCultivationEffectInfo)(x)).Id + " " + ((cfg.CommonEffect.CCultivationEffectInfo)(x)).DisplayName(), ((cfg.CommonEffect.CCultivationEffectInfo)(x)).Id);
			}
		}

		private readonly Dictionary<int, CCultivationEffectInfo> _dataMap;

		private readonly List<CCultivationEffectInfo> _dataList;

		public override string NameSpace => "CommonEffect";

		public Dictionary<int, CCultivationEffectInfo> DataMap => _dataMap;

		public List<CCultivationEffectInfo> DataList => _dataList;

		public CCultivationEffectInfo this[int key] => _dataMap[key];

		public TbCultivationEffectInfo(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1658_default;
			__obf_state_1658_0:
				{
					CCultivationEffectInfo cCultivationEffectInfo = cfg.CommonEffect.CCultivationEffectInfo.DeserializeCCultivationEffectInfo((ByteBuf)(_buf));
					_dataList.Add(cCultivationEffectInfo);
					_dataMap.Add(((cfg.CommonEffect.CCultivationEffectInfo)(cCultivationEffectInfo)).Id, cCultivationEffectInfo);
					num2 = ExprUtility.Subtract((num2), (1));
					goto IL_0062;
				}
			__obf_state_1658_1:
				if (num2 > 0)
				{
					goto __obf_state_1658_0;
				}
				return;
			__obf_state_1658_default:
				{
					base..ctor();
					_dataMap = new Dictionary<int, CCultivationEffectInfo>();
					_dataList = new List<CCultivationEffectInfo>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0062;
				}
			IL_0062:
				goto __obf_state_1658_1;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			int num3 = default;
			CCultivationEffectInfo cCultivationEffectInfo = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (num2 <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 3;
					continue;
				default:
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 2:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((cfg.CommonEffect.CCultivationEffectInfo)(_dataMap[((cfg.CommonEffect.CCultivationEffectInfo)(cCultivationEffectInfo)).Id])).ReDeserialize((ByteBuf)(_buf));
					goto IL_0046;
				case 3:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cCultivationEffectInfo = cfg.CommonEffect.CCultivationEffectInfo.DeserializeCCultivationEffectInfo((ByteBuf)(_buf));
					if (!((TableBase<cfg.CommonEffect.CCultivationEffectInfo>)(this)).AddItem((cfg.CommonEffect.CCultivationEffectInfo)(cCultivationEffectInfo)))
					{
						num = 2;
						continue;
					}
					goto IL_0046;
				case 4:
					{
						num2 -= 1;
						break;
					}
					IL_0046:
					num = 4;
					continue;
				}
				num = 1;
			}
		}

		public override bool AddItem(CCultivationEffectInfo item)
		{
			int num = ((item != null) ? 3 : 2);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 0:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					num = ((!_dataMap.TryAdd(((cfg.CommonEffect.CCultivationEffectInfo)(item)).Id, item)) ? 1 : 0);
					break;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CCultivationEffectInfo item)
		{
			int num = ((item != null) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					_dataMap.Remove(((cfg.CommonEffect.CCultivationEffectInfo)(item)).Id);
					return (byte)(1) != 0;
				case 0:
					num = (_dataList.Remove(item) ? 3 : 1);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			List<CCultivationEffectInfo> list = default;
			Func<CCultivationEffectInfo, ValueDropdownItem> func = default;
			while (true)
			{
				List<CCultivationEffectInfo> list2;
				Func<CCultivationEffectInfo, ValueDropdownItem> func2;
				switch (num)
				{
				case 1:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CCultivationEffectInfo x) => new ValueDropdownItem(((cfg.CommonEffect.CCultivationEffectInfo)(x)).Id + " " + ((cfg.CommonEffect.CCultivationEffectInfo)(x)).DisplayName(), ((cfg.CommonEffect.CCultivationEffectInfo)(x)).Id));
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
				case 2:
					{
						return ((IEnumerable<cfg.CommonEffect.CCultivationEffectInfo>)(list)).Select((Func<cfg.CommonEffect.CCultivationEffectInfo, ValueDropdownItem>)(func));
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

		public CCultivationEffectInfo GetOrDefault(int key)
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

		public CCultivationEffectInfo Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CCultivationEffectInfo>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.CommonEffect.CCultivationEffectInfo)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CCultivationEffectInfo>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.CommonEffect.CCultivationEffectInfo)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
