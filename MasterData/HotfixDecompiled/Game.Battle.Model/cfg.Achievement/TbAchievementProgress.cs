namespace cfg.Achievement
{
	public class TbAchievementProgress : TableBase<CAchievementProgress>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CAchievementProgress, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CAchievementProgress x)
			{
				return new ValueDropdownItem(((cfg.Achievement.CAchievementProgress)(x)).Progress + " " + ((cfg.Achievement.CAchievementProgress)(x)).DisplayName(), ((cfg.Achievement.CAchievementProgress)(x)).Progress);
			}
		}

		private readonly Dictionary<int, CAchievementProgress> _dataMap;

		private readonly List<CAchievementProgress> _dataList;

		public override string NameSpace => "Achievement";

		public Dictionary<int, CAchievementProgress> DataMap => _dataMap;

		public List<CAchievementProgress> DataList => _dataList;

		public CAchievementProgress this[int key] => _dataMap[key];

		public TbAchievementProgress(ByteBuf _buf)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					base..ctor();
					_dataMap = new Dictionary<int, CAchievementProgress>();
					_dataList = new List<CAchievementProgress>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 2:
					if (num2 > 0)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
				{
					CAchievementProgress cAchievementProgress = cfg.Achievement.CAchievementProgress.DeserializeCAchievementProgress((ByteBuf)(_buf));
					_dataList.Add(cAchievementProgress);
					_dataMap.Add(((cfg.Achievement.CAchievementProgress)(cAchievementProgress)).Progress, cAchievementProgress);
					num2 = ExprUtility.Subtract((num2), (1));
					break;
				}
				}
				num = 2;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
			CAchievementProgress cAchievementProgress = default;
						goto __obf_state_1752_default;
			__obf_state_1752_3:
				num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_0025;
			__obf_state_1752_2:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((cfg.Achievement.CAchievementProgress)(_dataMap[((cfg.Achievement.CAchievementProgress)(cAchievementProgress)).Progress])).ReDeserialize((ByteBuf)(_buf));
				goto IL_00bd;
			__obf_state_1752_1:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				cAchievementProgress = cfg.Achievement.CAchievementProgress.DeserializeCAchievementProgress((ByteBuf)(_buf));
				if (!((TableBase<cfg.Achievement.CAchievementProgress>)(this)).AddItem((cfg.Achievement.CAchievementProgress)(cAchievementProgress)))
				{
					goto __obf_state_1752_2;
				}
				goto IL_00bd;
			__obf_state_1752_4:
				if (num2 <= 0)
				{
					return;
				}
				goto __obf_state_1752_1;
			__obf_state_1752_default:
				{
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0025;
				}
			IL_0025:
				goto __obf_state_1752_4;
			IL_00bd:
				goto __obf_state_1752_3;


		}

		public override bool AddItem(CAchievementProgress item)
		{
			int num = ((item == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 3:
					num = ((!_dataMap.TryAdd(((cfg.Achievement.CAchievementProgress)(item)).Progress, item)) ? 2 : 1);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(CAchievementProgress item)
		{
			int num = ((item == null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((!_dataList.Remove(item)) ? 1 : 3);
					break;
				case 3:
					_dataMap.Remove(((cfg.Achievement.CAchievementProgress)(item)).Progress);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			Func<CAchievementProgress, ValueDropdownItem> func = default;
			List<CAchievementProgress> list = default;
			while (true)
			{
				List<CAchievementProgress> list2;
				Func<CAchievementProgress, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CAchievementProgress x) => new ValueDropdownItem(((cfg.Achievement.CAchievementProgress)(x)).Progress + " " + ((cfg.Achievement.CAchievementProgress)(x)).DisplayName(), ((cfg.Achievement.CAchievementProgress)(x)).Progress));
					goto IL_0057;
				case 1:
					{
						return ((IEnumerable<cfg.Achievement.CAchievementProgress>)(list)).Select((Func<cfg.Achievement.CAchievementProgress, ValueDropdownItem>)(func));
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

		public CAchievementProgress GetOrDefault(int key)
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

		public CAchievementProgress Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CAchievementProgress>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.Achievement.CAchievementProgress)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CAchievementProgress>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.Achievement.CAchievementProgress)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
