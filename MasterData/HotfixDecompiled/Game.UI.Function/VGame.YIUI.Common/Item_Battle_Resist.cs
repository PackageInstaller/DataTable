namespace VGame.YIUI.Common
{
	public sealed class Item_Battle_Resist : Item_Battle_ResistBase
	{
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

		public void SetData(Item_Battle_ResistData data)
		{
			int num = 1;
			cfg.numeric.ENumericId eNumericId = default;
			int num4 = default;
			Item_Battle_Resist item_Battle_Resist3 = default;
			Item_Battle_Resist item_Battle_Resist = default;
			int num2 = default;
			while (true)
			{
				Item_Battle_Resist item_Battle_Resist2;
				int num3;
				int num5;
				switch (num)
				{
				case 4:
					eNumericId = (cfg.numeric.ENumericId)num4;
					((Item_Battle_ResistBase)(this)).ApplyStateIcon((Item_Battle_ResistBase.EIcon)((int)Item_Battle_Resist.GetIcon((cfg.numeric.ENumericId)((int)eNumericId))));
					if (!data.IsMax)
					{
						item_Battle_Resist3 = this;
						num = 0;
					}
					else
					{
						item_Battle_Resist3 = this;
						num = 2;
					}
					break;
				case 0:
					item_Battle_Resist2 = item_Battle_Resist3;
					num3 = 0;
					goto IL_00da;
				case 6:
					num5 = (int)((CCharacterAttrShowConf)(data.Conf)).Numeric;
					goto IL_00b6;
				case 3:
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00b6;
				case 2:
					item_Battle_Resist2 = item_Battle_Resist3;
					num3 = (int)Item_Battle_Resist.GetTxtColor((cfg.numeric.ENumericId)((int)eNumericId));
					goto IL_00da;
				default:
					num = ((data.Conf != null) ? 6 : 3);
					break;
				case 5:
					{
						((Item_Battle_ResistBase)(item_Battle_Resist)).ApplyStateTxtColor((Item_Battle_ResistBase.ETxtColor)(num2));
						((TMP_Text)(((Item_Battle_ResistBase)(this)).u_ComTxt_NumTextMeshProUGUI)).SetText((string)(BattleAPI.GetNumericFinalValueStr((cfg.numeric.ENumericId)((int)eNumericId), (data.Value))), (((byte)(1))) != 0);
						((UnityEngine.UI.Slider)(((Item_Battle_ResistBase)(this)).u_ComSliderSlider)).value = (Item_Battle_Resist.GetSliderValue((CCharacterAttrShowConf)(data.Conf), (data.Value)));
						return;
					}
					IL_00da:
					num2 = num3;
					item_Battle_Resist = item_Battle_Resist2;
					num = 5;
					break;
					IL_00b6:
					num4 = num5;
					num = 4;
					break;
				}
			}
		}

		private static EIcon GetIcon(cfg.numeric.ENumericId numericId)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 4:
					return (EIcon)(1);
				case 1:
					num = ((numericId == (cfg.numeric.ENumericId)(114)) ? 3 : 0);
					break;
				default:
					if (numericId == (cfg.numeric.ENumericId)110)
					{
						return (EIcon)2;
					}
					num = 1;
					break;
				case 0:
					if (numericId == (cfg.numeric.ENumericId)(116))
					{
						num = 4;
						break;
					}
					return (EIcon)3;
				case 3:
					return (EIcon)(0);
				}
			}
		}

		private static ETxtColor GetTxtColor(cfg.numeric.ENumericId numericId)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (numericId == (cfg.numeric.ENumericId)(116))
					{
						return (ETxtColor)2;
					}
					num = 3;
					break;
				case 1:
					num = ((numericId != (cfg.numeric.ENumericId)ExprUtility.Add((1108619749), (-1108619635))) ? 0 : 4);
					break;
				default:
					if (numericId == (cfg.numeric.ENumericId)110)
					{
						return (ETxtColor)3;
					}
					num = 1;
					break;
				case 4:
					return (ETxtColor)(1);
				case 3:
					return (ETxtColor)(4);
				}
			}
		}

		private unsafe static float GetSliderValue(CCharacterAttrShowConf conf, FP value)
		{
			if (conf != null)
			{
				int num = 0;
				float num2 = default;
				while (true)
				{
					switch (num)
					{
					case 2:
					{
						FP fP = (value) / (((CCharacterAttrShowConf)(conf)).SPluslimit);
						num2 = ((FP*)((nint)(&fP)))->AsFloat();
						if (num2 > 1908845755)
						{
							return 1908845755;
						}
						num = 1;
						continue;
					}
					case 1:
						if (num2 < 1913848805)
						{
							return 1913848805;
						}
						return num2;
					}
					if (!(((CCharacterAttrShowConf)(conf)).SPluslimit) <= ((FP)(0)))
					{
						num = 2;
						continue;
					}
					break;
				}
			}
			return 1913848805;
		}
	}
}
