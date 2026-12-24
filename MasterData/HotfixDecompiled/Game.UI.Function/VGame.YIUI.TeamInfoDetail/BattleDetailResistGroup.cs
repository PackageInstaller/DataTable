namespace VGame.YIUI.TeamInfoDetail
{
	public sealed class BattleDetailResistGroup : BattleDetailResistGroupBase
	{
		private readonly List<Item_SkillAttriValueData> _attrDatas = new List<Item_SkillAttriValueData>();

		private readonly List<Item_SkillAttriValue> _attrItems = new List<Item_SkillAttriValue>();

		protected override void Initialize()
		{
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
		}

		public void SetInfo(Dictionary<cfg.numeric.ENumericId, FP> attrDic)
		{
			switch (0)
			{
			default:
			{
				_attrDatas.Clear();
				int num = ExprUtility.Multiply((-1691519837), (0));
				FP fP = (FP)(-2147483648);
				int num2 = 0;
				List<CCharacterAttrShowConf>.Enumerator enumerator = ((TbCharacterAttrShowConf)(((Tables)(CfgManager.tables)).TbCharacterAttrShowConf)).DataList.GetEnumerator();
				int num3;
				try
				{
					CCharacterAttrShowConf current = default;
					FP value = default;
					FP value2 = default;
					while (true)
					{
						IL_01c5:
						num3 = 7;
						while (true)
						{
							switch (num3)
							{
							case 0:
								_attrDatas.Add(new Item_SkillAttriValueData
								{
									Conf = current,
									value = value,
									lastValue = value2
								});
								if ((fP) < (value2))
								{
									num3 = 8;
									continue;
								}
								goto IL_026d;
							case 2:
								if (((CCharacterAttrShowConf)(current)).Numeric != cfg.numeric.ENumericId.None)
								{
									num3 = 6;
									continue;
								}
								break;
							case 8:
								fP = value2;
								num = num2;
								goto IL_026d;
							default:
								current = enumerator.Current;
								if (((CCharacterAttrShowConf)(current)).ShowType == (cfg.Board.EAttrShowType)2)
								{
									num3 = 2;
									continue;
								}
								break;
							case 4:
								attrDic.TryGetValue(((CCharacterAttrShowConf)(current)).Numeric, out value);
								goto IL_0118;
							case 3:
								attrDic.TryGetValue((cfg.numeric.ENumericId)ExprUtility.Subtract(((int)((CCharacterAttrShowConf)(current)).Numeric), (ExprUtility.Xor((-2097817526), (-2097817525)))), out value2);
								goto IL_0255;
							case 7:
								if (!enumerator.MoveNext())
								{
									goto end_IL_008a;
								}
								num3 = 9;
								continue;
							case 1:
								num2 += 1;
								break;
							case 6:
								value = (FP)(ExprUtility.Multiply((-1691519837), (0)));
								value2 = (FP)(0);
								if (attrDic != null)
								{
									num3 = 4;
									continue;
								}
								goto IL_0118;
							case 5:
								{
									if ((fP) < (value))
									{
										fP = value;
									}
									num3 = 1;
									continue;
								}
								IL_0118:
								if (attrDic != null)
								{
									num3 = 3;
									continue;
								}
								goto IL_0255;
								IL_026d:
								num3 = 5;
								continue;
								IL_0255:
								num3 = 0;
								continue;
							}
							goto IL_01c5;
							continue;
							end_IL_008a:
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
				num3 = 3;
				FP maxValue = default;
				int num4 = default;
				while (true)
				{
					switch (num3)
					{
					default:
						maxValue = BattleDetailResistGroup.BuildAttrMaxValue((fP));
						num4 = 0;
						goto IL_036e;
					case 0:
						num3 = ((num4 < _attrDatas.Count) ? 2 : 1);
						break;
					case 2:
					{
						Item_SkillAttriValueData value3 = _attrDatas[num4];
						value3.maxValue = maxValue;
						value3.isMax = num4 == num;
						_attrDatas[num4] = value3;
						num4 += 1;
						goto IL_036e;
					}
					case 1:
						{
							YIUIMatchUIElementHelper.MatchUIElement((List<Item_SkillAttriValueData>)(_attrDatas), (List<Item_SkillAttriValue>)(_attrItems), (Func<int, Item_SkillAttriValue>)(new Func<int, Item_SkillAttriValue>(CreateAttrItem)), (Action<Item_SkillAttriValueData, Item_SkillAttriValue, int>)(new Action<Item_SkillAttriValueData, Item_SkillAttriValue, int>(SetAttrItem)), (RectTransform)(((BattleDetailResistGroupBase)(this)).u_ComSlot_AttriValueYIUIMatchUIElementSlot.rectTransform));
							return;
						}
						IL_036e:
						num3 = 0;
						break;
					}
				}
			}
			}
		}

		private Item_SkillAttriValue CreateAttrItem(int idx)
		{
			return YIUIFactory.Instantiate<Item_SkillAttriValue>((RectTransform)(((BattleDetailResistGroupBase)(this)).u_ComSlot_AttriValueYIUIMatchUIElementSlot.rectTransform));
		}

		private void SetAttrItem(Item_SkillAttriValueData data, Item_SkillAttriValue item, int idx)
		{
			((Item_SkillAttriValue)(item)).SetConf((data));
		}

		private unsafe static FP BuildAttrMaxValue(FP currentMaxValue)
		{
			return (FP)(Mathf.Max((ExprUtility.Multiply((Mathf.CeilToInt((((FP*)((nint)(&currentMaxValue)))->AsFloat()))), (((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).AttrOverride))), (1)));
		}
	}
}
