namespace cfg.ai
{
	public class TbAIWeight : TableBase<AIWeight>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<AIWeight, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(AIWeight x)
			{
				return new ValueDropdownItem(((AIWeight)(x)).Id.ToString() + " " + ((AIWeight)(x)).DisplayName(), ((AIWeight)(x)).Id);
			}
		}

		private readonly Dictionary<EBehaviourType, AIWeight> _dataMap;

		private readonly List<AIWeight> _dataList;

		public override string NameSpace => "ai";

		public Dictionary<EBehaviourType, AIWeight> DataMap => _dataMap;

		public List<AIWeight> DataList => _dataList;

		public AIWeight this[EBehaviourType key] => _dataMap[key];

		public TbAIWeight(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1748_default;
			__obf_state_1748_default:
				base..ctor();
				_dataMap = new Dictionary<EBehaviourType, AIWeight>();
				_dataList = new List<AIWeight>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_001a;
			__obf_state_1748_1:
				if (num2 <= 0)
				{
					return;
				}
				goto __obf_state_1748_2;
			__obf_state_1748_2:
				{
					AIWeight aIWeight = AIWeight.DeserializeAIWeight((ByteBuf)(_buf));
					_dataList.Add(aIWeight);
					_dataMap.Add(((AIWeight)(aIWeight)).Id, aIWeight);
					num2 -= 1;
					goto IL_001a;
				}
			IL_001a:
				goto __obf_state_1748_1;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 3;
			int num2 = default;
			AIWeight aIWeight = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					((ByteBuf)(_buf)).ReaderIndex = (num2);
					((AIWeight)(_dataMap[((AIWeight)(aIWeight)).Id])).ReDeserialize((ByteBuf)(_buf));
					goto IL_008d;
				case 1:
					num3 -= 1;
					break;
				case 2:
					if (num3 <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 0;
					continue;
				default:
					num3 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 0:
					{
						num2 = ((ByteBuf)(_buf)).ReaderIndex;
						aIWeight = AIWeight.DeserializeAIWeight((ByteBuf)(_buf));
						if (!((TableBase<AIWeight>)(this)).AddItem((AIWeight)(aIWeight)))
						{
							num = 4;
							continue;
						}
						goto IL_008d;
					}
					IL_008d:
					num = 1;
					continue;
				}
				num = 2;
			}
		}

		public override bool AddItem(AIWeight item)
		{
			int num = ((item != null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 1:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 2:
					num = ((!_dataMap.TryAdd(((AIWeight)(item)).Id, item)) ? 3 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(AIWeight item)
		{
			int num = ((item != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 2:
					_dataMap.Remove(((AIWeight)(item)).Id);
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					num = (_dataList.Remove(item) ? 2 : 1);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			Func<AIWeight, ValueDropdownItem> func = default;
			List<AIWeight> list = default;
			while (true)
			{
				List<AIWeight> list2;
				Func<AIWeight, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (AIWeight x) => new ValueDropdownItem(((AIWeight)(x)).Id.ToString() + " " + ((AIWeight)(x)).DisplayName(), ((AIWeight)(x)).Id));
					goto IL_0057;
				case 2:
					{
						return ((IEnumerable<AIWeight>)(list)).Select((Func<AIWeight, ValueDropdownItem>)(func));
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

		public AIWeight GetOrDefault(EBehaviourType key)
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

		public AIWeight Get(EBehaviourType key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<AIWeight>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((AIWeight)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<AIWeight>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((AIWeight)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
