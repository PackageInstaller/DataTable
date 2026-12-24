namespace cfg.passiveSkill
{
	public class TBPsDefaultParam : TableBase<cfg.common.BParam>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<cfg.common.BParam, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(cfg.common.BParam x)
			{
				return new ValueDropdownItem(((cfg.common.BParam)(x)).Name + " " + ((cfg.common.BParam)(x)).DisplayName(), ((cfg.common.BParam)(x)).Name);
			}
		}

		private readonly Dictionary<string, cfg.common.BParam> _dataMap;

		private readonly List<cfg.common.BParam> _dataList;

		public override string NameSpace => "passiveSkill";

		public Dictionary<string, cfg.common.BParam> DataMap => _dataMap;

		public List<cfg.common.BParam> DataList => _dataList;

		public cfg.common.BParam this[string key] => _dataMap[key];

		public TBPsDefaultParam(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1975_default;
			__obf_state_1975_0:
				{
					cfg.common.BParam bParam = cfg.common.BParam.DeserializeBParam((ByteBuf)(_buf));
					_dataList.Add(bParam);
					_dataMap.Add(((cfg.common.BParam)(bParam)).Name, bParam);
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0072;
				}
			__obf_state_1975_default:
				base..ctor();
				_dataMap = new Dictionary<string, cfg.common.BParam>();
				_dataList = new List<cfg.common.BParam>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0072;
			__obf_state_1975_2:
				{
					if (num2 > ExprUtility.Multiply((-1691519837), (0)))
					{
						goto __obf_state_1975_0;
					}
					return;
				}
			IL_0072:
				goto __obf_state_1975_2;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 5;
			int num2 = default;
			cfg.common.BParam bParam2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (num2 >= _dataList.Count)
					{
						return;
					}
					num = 6;
					break;
				case 4:
					bParam2 = cfg.common.BParam.DeserializeBParam((ByteBuf)(_buf));
					if (!((TableBase<cfg.common.BParam>)(this)).AddItem((cfg.common.BParam)(bParam2)))
					{
						num = 2;
						break;
					}
					goto IL_00a5;
				case 2:
					_dataMap[((cfg.common.BParam)(bParam2)).Name] = bParam2;
					goto IL_00a5;
				case 7:
					num3 = ExprUtility.Subtract((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0105;
				case 1:
					num = ((num3 > 0) ? 4 : 0);
					break;
				case 0:
					num2 = 0;
					goto IL_0046;
				default:
					num3 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0105;
				case 6:
					{
						cfg.common.BParam bParam = _dataList[num2];
						_dataList[num2] = _dataMap[((cfg.common.BParam)(bParam)).Name];
						num2 += 1;
						goto IL_0046;
					}
					IL_0046:
					num = 3;
					break;
					IL_00a5:
					num = 7;
					break;
					IL_0105:
					num = 1;
					break;
				}
			}
		}

		public override bool AddItem(cfg.common.BParam item)
		{
			int num = ((item == null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 2:
					num = (_dataMap.TryAdd(((cfg.common.BParam)(item)).Name, item) ? 3 : 0);
					break;
				case 3:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(cfg.common.BParam item)
		{
			int num = ((item == null) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 2:
					num = (_dataList.Remove(item) ? 1 : 3);
					break;
				case 1:
					_dataMap.Remove(((cfg.common.BParam)(item)).Name);
					return (byte)(1) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			List<cfg.common.BParam> list = default;
			Func<cfg.common.BParam, ValueDropdownItem> func = default;
			while (true)
			{
				List<cfg.common.BParam> list2;
				Func<cfg.common.BParam, ValueDropdownItem> func2;
				switch (num)
				{
				case 1:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (cfg.common.BParam x) => new ValueDropdownItem(((cfg.common.BParam)(x)).Name + " " + ((cfg.common.BParam)(x)).DisplayName(), ((cfg.common.BParam)(x)).Name));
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
						return ((IEnumerable<cfg.common.BParam>)(list)).Select((Func<cfg.common.BParam, ValueDropdownItem>)(func));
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

		public T GetOrDefaultAs<T>(string key) where T : cfg.common.BParam
		{
			if (!_dataMap.TryGetValue(key, out var value))
			{
				return null;
			}
			return (T)value;
		}

		public T GetAs<T>(string key) where T : cfg.common.BParam
		{
			return (T)_dataMap[key];
		}

		public cfg.common.BParam GetOrDefault(string key)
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

		public cfg.common.BParam Get(string key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<cfg.common.BParam>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.common.BParam)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<cfg.common.BParam>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.common.BParam)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
