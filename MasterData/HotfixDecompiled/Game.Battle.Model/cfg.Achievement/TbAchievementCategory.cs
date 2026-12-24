namespace cfg.Achievement
{
	public class TbAchievementCategory : TableBase<CAchievementCategory>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CAchievementCategory, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CAchievementCategory x)
			{
				return new ValueDropdownItem(((CAchievementCategory)(x)).ShowType.ToString() + " " + ((CAchievementCategory)(x)).DisplayName(), ((CAchievementCategory)(x)).ShowType);
			}
		}

		private readonly Dictionary<EShowType, CAchievementCategory> _dataMap;

		private readonly List<CAchievementCategory> _dataList;

		public override string NameSpace => "Achievement";

		public Dictionary<EShowType, CAchievementCategory> DataMap => _dataMap;

		public List<CAchievementCategory> DataList => _dataList;

		public CAchievementCategory this[EShowType key] => _dataMap[key];

		public TbAchievementCategory(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (num2 <= 0)
					{
						return;
					}
					num = 1;
					continue;
				default:
					base..ctor();
					_dataMap = new Dictionary<EShowType, CAchievementCategory>();
					_dataList = new List<CAchievementCategory>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 1:
				{
					CAchievementCategory cAchievementCategory = CAchievementCategory.DeserializeCAchievementCategory((ByteBuf)(_buf));
					_dataList.Add(cAchievementCategory);
					_dataMap.Add(((CAchievementCategory)(cAchievementCategory)).ShowType, cAchievementCategory);
					num2 -= 1;
					break;
				}
				}
				num = 2;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 2;
			int num3 = default;
			CAchievementCategory cAchievementCategory = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cAchievementCategory = CAchievementCategory.DeserializeCAchievementCategory((ByteBuf)(_buf));
					if (!((TableBase<CAchievementCategory>)(this)).AddItem((CAchievementCategory)(cAchievementCategory)))
					{
						num = 3;
						continue;
					}
					goto IL_009a;
				case 3:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((CAchievementCategory)(_dataMap[((CAchievementCategory)(cAchievementCategory)).ShowType])).ReDeserialize((ByteBuf)(_buf));
					goto IL_009a;
				default:
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 4:
					if (num2 > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 0;
						continue;
					}
					return;
				case 1:
					{
						num2 = ExprUtility.Subtract((num2), (1));
						break;
					}
					IL_009a:
					num = 1;
					continue;
				}
				num = 4;
			}
		}

		public override bool AddItem(CAchievementCategory item)
		{
			int num = ((item != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 2:
					_dataList.Add(item);
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((!_dataMap.TryAdd(((CAchievementCategory)(item)).ShowType, item)) ? 1 : 2);
					break;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CAchievementCategory item)
		{
			int num = ((item == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 2:
					_dataMap.Remove(((CAchievementCategory)(item)).ShowType);
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((!_dataList.Remove(item)) ? 1 : 2);
					break;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			List<CAchievementCategory> list = default;
			Func<CAchievementCategory, ValueDropdownItem> func = default;
			while (true)
			{
				List<CAchievementCategory> list2;
				Func<CAchievementCategory, ValueDropdownItem> func2;
				switch (num)
				{
				case 2:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CAchievementCategory x) => new ValueDropdownItem(((CAchievementCategory)(x)).ShowType.ToString() + " " + ((CAchievementCategory)(x)).DisplayName(), ((CAchievementCategory)(x)).ShowType));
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
				case 0:
					{
						return ((IEnumerable<CAchievementCategory>)(list)).Select((Func<CAchievementCategory, ValueDropdownItem>)(func));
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

		public CAchievementCategory GetOrDefault(EShowType key)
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

		public CAchievementCategory Get(EShowType key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CAchievementCategory>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CAchievementCategory)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CAchievementCategory>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CAchievementCategory)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
