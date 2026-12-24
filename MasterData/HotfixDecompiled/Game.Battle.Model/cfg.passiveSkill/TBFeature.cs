namespace cfg.passiveSkill
{
	public class TBFeature : TableBase<CFeature>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CFeature, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CFeature x)
			{
				return new ValueDropdownItem(((cfg.passiveSkill.CFeature)(x)).Id + " " + ((cfg.passiveSkill.CFeature)(x)).DisplayName(), ((cfg.passiveSkill.CFeature)(x)).Id);
			}
		}

		private readonly Dictionary<int, CFeature> _dataMap;

		private readonly List<CFeature> _dataList;

		public override string NameSpace => "passiveSkill";

		public Dictionary<int, CFeature> DataMap => _dataMap;

		public List<CFeature> DataList => _dataList;

		public CFeature this[int key] => _dataMap[key];

		public TBFeature(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1968_default;
			__obf_state_1968_default:
				base..ctor();
				_dataMap = new Dictionary<int, CFeature>();
				_dataList = new List<CFeature>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_001a;
			__obf_state_1968_1:
				{
					CFeature cFeature = cfg.passiveSkill.CFeature.DeserializeCFeature((ByteBuf)(_buf));
					_dataList.Add(cFeature);
					_dataMap.Add(((cfg.passiveSkill.CFeature)(cFeature)).Id, cFeature);
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_001a;
				}
			__obf_state_1968_0:
				{
					if (num2 <= 0)
					{
						return;
					}
					goto __obf_state_1968_1;
				}
			IL_001a:
				goto __obf_state_1968_0;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num2 = default;
			CFeature cFeature = default;
			int num3 = default;
						goto __obf_state_1969_default;
			__obf_state_1969_0:
				num2 = ((ByteBuf)(_buf)).ReaderIndex;
				cFeature = cfg.passiveSkill.CFeature.DeserializeCFeature((ByteBuf)(_buf));
				if (!((TableBase<cfg.passiveSkill.CFeature>)(this)).AddItem((cfg.passiveSkill.CFeature)(cFeature)))
				{
					goto __obf_state_1969_4;
				}
				goto IL_007a;
			__obf_state_1969_1:
				num3 -= 1;
				goto IL_004a;
			__obf_state_1969_2:
				if (num3 > 0)
				{
					goto __obf_state_1969_0;
				}
				return;
			__obf_state_1969_default:
				num3 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_004a;
			__obf_state_1969_4:
				{
					((ByteBuf)(_buf)).ReaderIndex = (num2);
					((cfg.passiveSkill.CFeature)(_dataMap[((cfg.passiveSkill.CFeature)(cFeature)).Id])).ReDeserialize((ByteBuf)(_buf));
					goto IL_007a;
				}
			IL_007a:
				goto __obf_state_1969_1;
			IL_004a:
				goto __obf_state_1969_2;


		}

		public override bool AddItem(CFeature item)
		{
			int num = ((item == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = (_dataMap.TryAdd(((cfg.passiveSkill.CFeature)(item)).Id, item) ? 2 : 1);
					break;
				case 2:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(CFeature item)
		{
			int num = ((item == null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 3:
					_dataMap.Remove(((cfg.passiveSkill.CFeature)(item)).Id);
					return (byte)(1) != 0;
				case 0:
					num = ((!_dataList.Remove(item)) ? 2 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			List<CFeature> list = default;
			Func<CFeature, ValueDropdownItem> func = default;
			while (true)
			{
				List<CFeature> list2;
				Func<CFeature, ValueDropdownItem> func2;
				switch (num)
				{
				case 0:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CFeature x) => new ValueDropdownItem(((cfg.passiveSkill.CFeature)(x)).Id + " " + ((cfg.passiveSkill.CFeature)(x)).DisplayName(), ((cfg.passiveSkill.CFeature)(x)).Id));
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
						return ((IEnumerable<cfg.passiveSkill.CFeature>)(list)).Select((Func<cfg.passiveSkill.CFeature, ValueDropdownItem>)(func));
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

		public CFeature GetOrDefault(int key)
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

		public CFeature Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			}
			List<CFeature>.Enumerator enumerator = _dataList.GetEnumerator();
			try
			{
				while (true)
				{
					IL_0067:
					int num = 0;
					while (true)
					{
						switch (num)
						{
						case 0:
							if (!enumerator.MoveNext())
							{
								goto end_IL_002e;
							}
							num = 1;
							continue;
						}
						((cfg.passiveSkill.CFeature)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
						goto IL_0067;
						continue;
						end_IL_002e:
						break;
					}
					break;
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
			switch (0)
			{
			}
			((cfg.passiveSkill.TBFeature)(this)).PostResolve((TbText)((TbText)_tables["common.TbText"]));
		}

		public void TranslateText(Func<string, string, string> translator)
		{
			switch (0)
			{
			default:
			{
				List<CFeature>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.passiveSkill.CFeature)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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

		private void PostResolve(TbText table)
		{
			switch (0)
			{
			default:
			{
				string text = ((Text)(((TbText)(table)).Get((201008)))).Zh;
				List<CFeature>.Enumerator enumerator = ((cfg.passiveSkill.TBFeature)(this)).DataList.GetEnumerator();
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
						((cfg.passiveSkill.CFeature)(enumerator.Current)).ResolveDesc((string)(text));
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
