namespace cfg.story
{
	public class TbGlobalStoryField : TableBase<GlobalStoryField>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<GlobalStoryField, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(GlobalStoryField x)
			{
				return new ValueDropdownItem(((cfg.story.GlobalStoryField)(x)).GlobalStoryVarName.ToString() + " " + ((cfg.story.GlobalStoryField)(x)).DisplayName(), ((cfg.story.GlobalStoryField)(x)).GlobalStoryVarName);
			}
		}

		private readonly Dictionary<cfg.dialogue.GlobalStoryFieldType, GlobalStoryField> _dataMap;

		private readonly List<GlobalStoryField> _dataList;

		public override string NameSpace => "story";

		public Dictionary<cfg.dialogue.GlobalStoryFieldType, GlobalStoryField> DataMap => _dataMap;

		public List<GlobalStoryField> DataList => _dataList;

		public GlobalStoryField this[cfg.dialogue.GlobalStoryFieldType key] => _dataMap[key];

		public TbGlobalStoryField(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1805_default;
			__obf_state_1805_0:
				{
					GlobalStoryField globalStoryField = cfg.story.GlobalStoryField.DeserializeGlobalStoryField((ByteBuf)(_buf));
					_dataList.Add(globalStoryField);
					_dataMap.Add(((cfg.story.GlobalStoryField)(globalStoryField)).GlobalStoryVarName, globalStoryField);
					num2 -= 1;
					goto IL_002a;
				}
			__obf_state_1805_1:
				if (num2 > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_1805_0;
				}
				return;
			__obf_state_1805_default:
				{
					base..ctor();
					_dataMap = new Dictionary<cfg.dialogue.GlobalStoryFieldType, GlobalStoryField>();
					_dataList = new List<GlobalStoryField>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_002a;
				}
			IL_002a:
				goto __obf_state_1805_1;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
			GlobalStoryField globalStoryField = default;
						goto __obf_state_1806_default;
			__obf_state_1806_3:
				num2 -= 1;
				goto IL_006d;
			__obf_state_1806_4:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				globalStoryField = cfg.story.GlobalStoryField.DeserializeGlobalStoryField((ByteBuf)(_buf));
				if (!((TableBase<cfg.story.GlobalStoryField>)(this)).AddItem((cfg.story.GlobalStoryField)(globalStoryField)))
				{
					goto __obf_state_1806_1;
				}
				goto IL_0075;
			__obf_state_1806_1:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((cfg.story.GlobalStoryField)(_dataMap[((cfg.story.GlobalStoryField)(globalStoryField)).GlobalStoryVarName])).ReDeserialize((ByteBuf)(_buf));
				goto IL_0075;
			__obf_state_1806_2:
				if (num2 <= ExprUtility.Multiply((-1691519837), (0)))
				{
					return;
				}
				goto __obf_state_1806_4;
			__obf_state_1806_default:
				{
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_006d;
				}
			IL_006d:
				goto __obf_state_1806_2;
			IL_0075:
				goto __obf_state_1806_3;


		}

		public override bool AddItem(GlobalStoryField item)
		{
			int num = ((item == null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 3:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 2:
					num = ((!_dataMap.TryAdd(((cfg.story.GlobalStoryField)(item)).GlobalStoryVarName, item)) ? 0 : 3);
					break;
				case 0:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(GlobalStoryField item)
		{
			int num = ((item != null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = (_dataList.Remove(item) ? 1 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					_dataMap.Remove(((cfg.story.GlobalStoryField)(item)).GlobalStoryVarName);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			List<GlobalStoryField> list = default;
			Func<GlobalStoryField, ValueDropdownItem> func = default;
			while (true)
			{
				List<GlobalStoryField> list2;
				Func<GlobalStoryField, ValueDropdownItem> func2;
				switch (num)
				{
				case 1:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (GlobalStoryField x) => new ValueDropdownItem(((cfg.story.GlobalStoryField)(x)).GlobalStoryVarName.ToString() + " " + ((cfg.story.GlobalStoryField)(x)).DisplayName(), ((cfg.story.GlobalStoryField)(x)).GlobalStoryVarName));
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
						return ((IEnumerable<cfg.story.GlobalStoryField>)(list)).Select((Func<cfg.story.GlobalStoryField, ValueDropdownItem>)(func));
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

		public GlobalStoryField GetOrDefault(cfg.dialogue.GlobalStoryFieldType key)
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

		public GlobalStoryField Get(cfg.dialogue.GlobalStoryFieldType key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<GlobalStoryField>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.story.GlobalStoryField)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<GlobalStoryField>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.story.GlobalStoryField)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
