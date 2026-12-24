namespace cfg.Achievement
{
	public class TbAchievement : TableBase<CAchievement>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CAchievement, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CAchievement x)
			{
				return new ValueDropdownItem(((cfg.Achievement.CAchievement)(x)).Id + " " + ((cfg.Achievement.CAchievement)(x)).DisplayName(), ((cfg.Achievement.CAchievement)(x)).Id);
			}
		}

		private readonly Dictionary<int, CAchievement> _dataMap;

		private readonly List<CAchievement> _dataList;

		public override string NameSpace => "Achievement";

		public Dictionary<int, CAchievement> DataMap => _dataMap;

		public List<CAchievement> DataList => _dataList;

		public CAchievement this[int key] => _dataMap[key];

		public TbAchievement(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					CAchievement cAchievement = cfg.Achievement.CAchievement.DeserializeCAchievement((ByteBuf)(_buf));
					_dataList.Add(cAchievement);
					_dataMap.Add(((cfg.Achievement.CAchievement)(cAchievement)).Id, cAchievement);
					num2 = ExprUtility.Subtract((num2), (1));
					break;
				}
				default:
					base..ctor();
					_dataMap = new Dictionary<int, CAchievement>();
					_dataList = new List<CAchievement>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 2:
					if (num2 <= 0)
					{
						return;
					}
					num = 1;
					continue;
				}
				num = 2;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
			CAchievement cAchievement = default;
						goto __obf_state_1751_default;
			__obf_state_1751_4:
				num2 -= 1;
				goto IL_0084;
			__obf_state_1751_3:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((cfg.Achievement.CAchievement)(_dataMap[((cfg.Achievement.CAchievement)(cAchievement)).Id])).ReDeserialize((ByteBuf)(_buf));
				goto IL_008f;
			__obf_state_1751_0:
				if (num2 > 0)
				{
					goto __obf_state_1751_2;
				}
				return;
			__obf_state_1751_2:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				cAchievement = cfg.Achievement.CAchievement.DeserializeCAchievement((ByteBuf)(_buf));
				if (!((TableBase<cfg.Achievement.CAchievement>)(this)).AddItem((cfg.Achievement.CAchievement)(cAchievement)))
				{
					goto __obf_state_1751_3;
				}
				goto IL_008f;
			__obf_state_1751_default:
				{
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0084;
				}
			IL_0084:
				goto __obf_state_1751_0;
			IL_008f:
				goto __obf_state_1751_4;


		}

		public override bool AddItem(CAchievement item)
		{
			int num = ((item == null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = (_dataMap.TryAdd(((cfg.Achievement.CAchievement)(item)).Id, item) ? 3 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(CAchievement item)
		{
			int num = ((item != null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = (_dataList.Remove(item) ? 0 : 3);
					break;
				case 0:
					_dataMap.Remove(((cfg.Achievement.CAchievement)(item)).Id);
					return (byte)(1) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			Func<CAchievement, ValueDropdownItem> func = default;
			List<CAchievement> list = default;
			while (true)
			{
				List<CAchievement> list2;
				Func<CAchievement, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CAchievement x) => new ValueDropdownItem(((cfg.Achievement.CAchievement)(x)).Id + " " + ((cfg.Achievement.CAchievement)(x)).DisplayName(), ((cfg.Achievement.CAchievement)(x)).Id));
					goto IL_0057;
				case 1:
					{
						return ((IEnumerable<cfg.Achievement.CAchievement>)(list)).Select((Func<cfg.Achievement.CAchievement, ValueDropdownItem>)(func));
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

		public CAchievement GetOrDefault(int key)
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

		public CAchievement Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CAchievement>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.Achievement.CAchievement)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CAchievement>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.Achievement.CAchievement)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
