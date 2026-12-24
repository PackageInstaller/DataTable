namespace cfg.action
{
	public class TbSkillPhoto : TableBase<CSkillPhoto>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CSkillPhoto, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CSkillPhoto x)
			{
				return new ValueDropdownItem(((CSkillPhoto)(x)).Id + " " + ((CSkillPhoto)(x)).DisplayName(), ((CSkillPhoto)(x)).Id);
			}
		}

		private readonly Dictionary<int, CSkillPhoto> _dataMap;

		private readonly List<CSkillPhoto> _dataList;

		public override string NameSpace => "action";

		public Dictionary<int, CSkillPhoto> DataMap => _dataMap;

		public List<CSkillPhoto> DataList => _dataList;

		public CSkillPhoto this[int key] => _dataMap[key];

		public TbSkillPhoto(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1908_default;
			__obf_state_1908_1:
				if (num2 > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_1908_0;
				}
				return;
			__obf_state_1908_default:
				base..ctor();
				_dataMap = new Dictionary<int, CSkillPhoto>();
				_dataList = new List<CSkillPhoto>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_002a;
			__obf_state_1908_0:
				{
					CSkillPhoto cSkillPhoto = CSkillPhoto.DeserializeCSkillPhoto((ByteBuf)(_buf));
					_dataList.Add(cSkillPhoto);
					_dataMap.Add(((CSkillPhoto)(cSkillPhoto)).Id, cSkillPhoto);
					num2 -= 1;
					goto IL_002a;
				}
			IL_002a:
				goto __obf_state_1908_1;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num2 = default;
			CSkillPhoto cSkillPhoto = default;
			int num3 = default;
						goto __obf_state_1909_default;
			__obf_state_1909_1:
				((ByteBuf)(_buf)).ReaderIndex = (num2);
				((CSkillPhoto)(_dataMap[((CSkillPhoto)(cSkillPhoto)).Id])).ReDeserialize((ByteBuf)(_buf));
				goto IL_00a0;
			__obf_state_1909_3:
				num3 -= 1;
				goto IL_0071;
			__obf_state_1909_default:
				num3 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0071;
			__obf_state_1909_2:
				if (num3 > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_1909_4;
				}
				return;
			__obf_state_1909_4:
				{
					num2 = ((ByteBuf)(_buf)).ReaderIndex;
					cSkillPhoto = CSkillPhoto.DeserializeCSkillPhoto((ByteBuf)(_buf));
					if (!((TableBase<CSkillPhoto>)(this)).AddItem((CSkillPhoto)(cSkillPhoto)))
					{
						goto __obf_state_1909_1;
					}
					goto IL_00a0;
				}
			IL_00a0:
				goto __obf_state_1909_3;
			IL_0071:
				goto __obf_state_1909_2;


		}

		public override bool AddItem(CSkillPhoto item)
		{
			int num = ((item == null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 1:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 0:
					num = ((!_dataMap.TryAdd(((CSkillPhoto)(item)).Id, item)) ? 2 : 1);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CSkillPhoto item)
		{
			int num = ((item == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 1:
					_dataMap.Remove(((CSkillPhoto)(item)).Id);
					return (byte)(1) != 0;
				case 3:
					num = ((!_dataList.Remove(item)) ? 2 : 1);
					break;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			List<CSkillPhoto> list = default;
			Func<CSkillPhoto, ValueDropdownItem> func = default;
			while (true)
			{
				List<CSkillPhoto> list2;
				Func<CSkillPhoto, ValueDropdownItem> func2;
				switch (num)
				{
				case 2:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CSkillPhoto x) => new ValueDropdownItem(((CSkillPhoto)(x)).Id + " " + ((CSkillPhoto)(x)).DisplayName(), ((CSkillPhoto)(x)).Id));
					goto IL_0057;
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
				case 1:
					{
						return ((IEnumerable<CSkillPhoto>)(list)).Select((Func<CSkillPhoto, ValueDropdownItem>)(func));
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

		public CSkillPhoto GetOrDefault(int key)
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

		public CSkillPhoto Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CSkillPhoto>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CSkillPhoto)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CSkillPhoto>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CSkillPhoto)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
