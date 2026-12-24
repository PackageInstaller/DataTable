namespace cfg.Cultivation
{
	public class TbCultivationActionRule : TableBase<CCultivationActionRule>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CCultivationActionRule, ValueDropdownItem> <>9__12_0;

			internal ValueDropdownItem <RefTbDropDown>b__12_0(CCultivationActionRule x)
			{
				return new ValueDropdownItem(((CCultivationActionRule)(x)).RuleID + " " + ((CCultivationActionRule)(x)).DisplayName(), ((CCultivationActionRule)(x)).RuleID);
			}
		}

		private readonly Dictionary<(int stateID, int camTemplateID, cfg.ip_character.IPCharacterEnum character), CCultivationActionRule> _ruleIndex;

		private readonly Dictionary<int, CCultivationActionRule> _dataMap;

		private readonly List<CCultivationActionRule> _dataList;

		public override string NameSpace => "Cultivation";

		public Dictionary<int, CCultivationActionRule> DataMap => _dataMap;

		public List<CCultivationActionRule> DataList => _dataList;

		public CCultivationActionRule this[int key] => _dataMap[key];

		public bool TryGetActionGroup(int stateID, int camTemplateID, cfg.ip_character.IPCharacterEnum character, int positionID, out CCultivationActionRule rule, out CCultivationActionGroup group)
		{
			int num;
			if (character != cfg.ip_character.IPCharacterEnum.None)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0050;
			IL_0050:
			num = 3;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				default:
					if (_ruleIndex.TryGetValue((stateID, camTemplateID, character), out rule))
					{
						num = 5;
						continue;
					}
					break;
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					if (_ruleIndex.TryGetValue((stateID, camTemplateID, (cfg.ip_character.IPCharacterEnum)(0)), out rule))
					{
						num = 6;
						continue;
					}
					goto IL_00a8;
				case 6:
					group = TbCultivationActionRule.GetGroup((CCultivationActionRule)(rule), (positionID));
					if (group != null)
					{
						num = 4;
						continue;
					}
					goto IL_00a8;
				case 5:
					group = TbCultivationActionRule.GetGroup((CCultivationActionRule)(rule), (positionID));
					if (group != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					{
						rule = null;
						group = null;
						return (byte)(0) != 0;
					}
					IL_00a8:
					num = 0;
					continue;
				}
				break;
			}
			goto IL_0050;
		}

		public unsafe CCultivationActionGroup GetActionGroup(int stateID, int camTemplateID, cfg.ip_character.IPCharacterEnum character, int positionID)
		{
			switch (0)
			{
			default:
			{
				CCultivationActionRule cCultivationActionRule = default;
				CCultivationActionGroup result = default;
				if (!((TbCultivationActionRule)(this)).TryGetActionGroup((stateID), (camTemplateID), (cfg.ip_character.IPCharacterEnum)((int)character), (positionID), out cCultivationActionRule, out result))
				{
					return null;
				}
				return result;
			}
			}
		}

		private static CCultivationActionGroup GetGroup(CCultivationActionRule rule, int positionID)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 4:
					return ((CCultivationActionRule)(rule)).GroupP2_Ref;
				case 1:
					return ((CCultivationActionRule)(rule)).GroupP4_Ref;
				case 2:
					return ((CCultivationActionRule)(rule)).GroupP3_Ref;
				case 3:
					return ((CCultivationActionRule)(rule)).GroupP1_Ref;
				}
				switch (ExprUtility.Subtract((positionID), (1)))
				{
				default:
					return null;
				case 3:
					num = 1;
					break;
				case 1:
					num = 4;
					break;
				case 0:
					num = 3;
					break;
				case 2:
					num = 2;
					break;
				}
			}
		}

		public TbCultivationActionRule(ByteBuf _buf)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					CCultivationActionRule cCultivationActionRule = CCultivationActionRule.DeserializeCCultivationActionRule((ByteBuf)(_buf));
					_dataList.Add(cCultivationActionRule);
					_dataMap.Add(((CCultivationActionRule)(cCultivationActionRule)).RuleID, cCultivationActionRule);
					num2 -= 1;
					goto IL_00b6;
				}
				default:
					_ruleIndex = new Dictionary<(int, int, cfg.ip_character.IPCharacterEnum), CCultivationActionRule>();
					base..ctor();
					_dataMap = new Dictionary<int, CCultivationActionRule>();
					_dataList = new List<CCultivationActionRule>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_00b6;
				case 0:
					num = ((num2 > ExprUtility.Multiply((-1691519837), (0))) ? 2 : 3);
					break;
				case 3:
					{
						((TbCultivationActionRule)(this)).PostInit();
						return;
					}
					IL_00b6:
					num = 0;
					break;
				}
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 4;
			int num3 = default;
			int num2 = default;
			CCultivationActionRule cCultivationActionRule = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num3 = ExprUtility.Subtract((num3), (1));
					goto IL_008a;
				case 0:
					num2 = ((ByteBuf)(_buf)).ReaderIndex;
					cCultivationActionRule = CCultivationActionRule.DeserializeCCultivationActionRule((ByteBuf)(_buf));
					if (!((TableBase<CCultivationActionRule>)(this)).AddItem((CCultivationActionRule)(cCultivationActionRule)))
					{
						num = 5;
						break;
					}
					goto IL_002e;
				default:
					num3 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_008a;
				case 2:
					num = ((num3 <= ExprUtility.Multiply((-1691519837), (0))) ? 3 : 0);
					break;
				case 5:
					((ByteBuf)(_buf)).ReaderIndex = (num2);
					((CCultivationActionRule)(_dataMap[((CCultivationActionRule)(cCultivationActionRule)).RuleID])).ReDeserialize((ByteBuf)(_buf));
					goto IL_002e;
				case 3:
					{
						((TbCultivationActionRule)(this)).PostInit();
						return;
					}
					IL_002e:
					num = 1;
					break;
					IL_008a:
					num = 2;
					break;
				}
			}
		}

		public override bool AddItem(CCultivationActionRule item)
		{
			int num = ((item != null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((!_dataMap.TryAdd(((CCultivationActionRule)(item)).RuleID, item)) ? 2 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CCultivationActionRule item)
		{
			int num = ((item == null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((!_dataList.Remove(item)) ? 0 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					_dataMap.Remove(((CCultivationActionRule)(item)).RuleID);
					return (byte)(1) != 0;
				case 0:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			Func<CCultivationActionRule, ValueDropdownItem> func = default;
			List<CCultivationActionRule> list = default;
			while (true)
			{
				List<CCultivationActionRule> list2;
				Func<CCultivationActionRule, ValueDropdownItem> func2;
				switch (num)
				{
				default:
					list2 = _dataList;
					func2 = <>c.<>9__12_0;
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
					func2 = (<>c.<>9__12_0 = (CCultivationActionRule x) => new ValueDropdownItem(((CCultivationActionRule)(x)).RuleID + " " + ((CCultivationActionRule)(x)).DisplayName(), ((CCultivationActionRule)(x)).RuleID));
					goto IL_0057;
				case 0:
					{
						return ((IEnumerable<CCultivationActionRule>)(list)).Select((Func<CCultivationActionRule, ValueDropdownItem>)(func));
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

		public CCultivationActionRule GetOrDefault(int key)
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

		public CCultivationActionRule Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CCultivationActionRule>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CCultivationActionRule)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CCultivationActionRule>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CCultivationActionRule)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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

		private void PostInit()
		{
			switch (0)
			{
			default:
			{
				_ruleIndex.Clear();
				List<CCultivationActionRule>.Enumerator enumerator = _dataList.GetEnumerator();
				try
				{
					CCultivationActionRule current = default;
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							default:
							{
								current = enumerator.Current;
								(int, int, cfg.ip_character.IPCharacterEnum) key = (((CCultivationActionRule)(current)).StateID, ((CCultivationActionRule)(current)).CamTemplateID, ((CCultivationActionRule)(current)).Character);
								if (!_ruleIndex.TryAdd(key, current))
								{
									num = 1;
									continue;
								}
								break;
							}
							case 0:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 2;
								continue;
							case 1:
								Log.Error((string)(ZString.Format((string)("[TbCultivationActionRule] 状态 {0} 镜头模板 {1} 角色 {2} 存在重复规则，RuleID {3} 被忽略"), (((CCultivationActionRule)(current)).StateID), (((CCultivationActionRule)(current)).CamTemplateID), (cfg.ip_character.IPCharacterEnum)((int)((CCultivationActionRule)(current)).Character), (((CCultivationActionRule)(current)).RuleID))));
								break;
							}
							break;
						}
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
