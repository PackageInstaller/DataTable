namespace cfg.character
{
	public class TbSkillBind : TableBase<CSkillBind>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CSkillBind, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CSkillBind x)
			{
				return new ValueDropdownItem(((CSkillBind)(x)).Id + " " + ((CSkillBind)(x)).DisplayName(), ((CSkillBind)(x)).Id);
			}
		}

		private readonly Dictionary<int, CSkillBind> _dataMap;

		private readonly List<CSkillBind> _dataList;

		public override string NameSpace => "character";

		public Dictionary<int, CSkillBind> DataMap => _dataMap;

		public List<CSkillBind> DataList => _dataList;

		public CSkillBind this[int key] => _dataMap[key];

		public TbSkillBind(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1922_default;
			__obf_state_1922_0:
				{
					CSkillBind cSkillBind = CSkillBind.DeserializeCSkillBind((ByteBuf)(_buf));
					_dataList.Add(cSkillBind);
					_dataMap.Add(((CSkillBind)(cSkillBind)).Id, cSkillBind);
					num2 = ExprUtility.Subtract((num2), (1));
					goto IL_001a;
				}
			__obf_state_1922_1:
				if (num2 > 0)
				{
					goto __obf_state_1922_0;
				}
				return;
			__obf_state_1922_default:
				{
					base..ctor();
					_dataMap = new Dictionary<int, CSkillBind>();
					_dataList = new List<CSkillBind>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_001a;
				}
			IL_001a:
				goto __obf_state_1922_1;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 2;
			int num3 = default;
			int num2 = default;
			CSkillBind cSkillBind = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num3 -= 1;
					goto IL_007a;
				case 4:
					num2 = ((ByteBuf)(_buf)).ReaderIndex;
					cSkillBind = CSkillBind.DeserializeCSkillBind((ByteBuf)(_buf));
					if (!((TableBase<CSkillBind>)(this)).AddItem((CSkillBind)(cSkillBind)))
					{
						num = 0;
						continue;
					}
					break;
				case 1:
					if (num3 <= 0)
					{
						return;
					}
					num = 4;
					continue;
				default:
					num3 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_007a;
				case 0:
					{
						((ByteBuf)(_buf)).ReaderIndex = (num2);
						((CSkillBind)(_dataMap[((CSkillBind)(cSkillBind)).Id])).ReDeserialize((ByteBuf)(_buf));
						break;
					}
					IL_007a:
					num = 1;
					continue;
				}
				num = 3;
			}
		}

		public override bool AddItem(CSkillBind item)
		{
			int num = ((item != null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = (_dataMap.TryAdd(((CSkillBind)(item)).Id, item) ? 2 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CSkillBind item)
		{
			int num = ((item == null) ? 3 : 2);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((!_dataList.Remove(item)) ? 1 : 0);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
					_dataMap.Remove(((CSkillBind)(item)).Id);
					return (byte)(1) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			List<CSkillBind> list = default;
			Func<CSkillBind, ValueDropdownItem> func = default;
			while (true)
			{
				List<CSkillBind> list2;
				Func<CSkillBind, ValueDropdownItem> func2;
				switch (num)
				{
				case 1:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CSkillBind x) => new ValueDropdownItem(((CSkillBind)(x)).Id + " " + ((CSkillBind)(x)).DisplayName(), ((CSkillBind)(x)).Id));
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
						return ((IEnumerable<CSkillBind>)(list)).Select((Func<CSkillBind, ValueDropdownItem>)(func));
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

		public CSkillBind GetOrDefault(int key)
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

		public CSkillBind Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CSkillBind>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CSkillBind)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CSkillBind>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CSkillBind)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
