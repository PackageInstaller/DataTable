namespace VGame.YIUI.SideHud
{
	public sealed class Item_SkillAttriValue : Item_SkillAttriValueBase
	{
		private const string AnimReduce = "UI_Item_SkillAttriValue_reduce";

		private const string AnimGrowth = "UI_Item_SkillAttriValue_Growth";

		private const string AnimBoostGrowth = "UI_Item_SkillAttriValue_BoostGrowth";

		public static readonly FP BoostGrowthRatio = ((FP)(((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).AttrBoostGrowthRatio)) / ((FP)(ExprUtility.Add((-2060908889), (2060908989))));

		private cfg.numeric.ENumericId _attrType;

		private FP _lastShownValue;

		private bool _hasLastShownValue;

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

		public void SetConf(Item_SkillAttriValueData data)
		{
			int num = 6;
			CCharacterAttrShowConf conf = default;
			while (true)
			{
				switch (num)
				{
				case 15:
					((UIStateBinder)(((Item_SkillAttriValueBase)(this)).u_ComRefName)).ApplyState((ExprUtility.Add((2018297415), (-2018297411))));
					goto IL_0153;
				case 11:
					if ((data.value) == (_lastShownValue))
					{
						return;
					}
					goto IL_0377;
				case 12:
				{
					cfg.numeric.ENumericId eNumericId = ((CCharacterAttrShowConf)(conf)).Numeric;
					num = (eNumericId - 110) switch
					{
						cfg.numeric.ENumericId.RealGuard => 1, 
						(cfg.numeric.ENumericId)6 => 14, 
						(cfg.numeric.ENumericId)4 => 10, 
						cfg.numeric.ENumericId.None => 4, 
						_ => 13, 
					};
					break;
				}
				case 14:
					((UIStateBinder)(((Item_SkillAttriValueBase)(this)).u_ComTypeUIStateBinder)).ApplyState((3));
					((UIStateBinder)(((Item_SkillAttriValueBase)(this)).u_ComRefName)).ApplyState((8));
					goto IL_036c;
				case 2:
					((UIStateBinder)(((Item_SkillAttriValueBase)(this)).u_ComRefName)).ApplyState((2));
					goto IL_0153;
				case 1:
					((UIStateBinder)(((Item_SkillAttriValueBase)(this)).u_ComTypeUIStateBinder)).ApplyState((2));
					((UIStateBinder)(((Item_SkillAttriValueBase)(this)).u_ComRefName)).ApplyState((7));
					goto IL_036c;
				case 10:
					((UIStateBinder)(((Item_SkillAttriValueBase)(this)).u_ComTypeUIStateBinder)).ApplyState((4));
					((UIStateBinder)(((Item_SkillAttriValueBase)(this)).u_ComRefName)).ApplyState((9));
					goto IL_036c;
				case 3:
				{
					cfg.numeric.ENumericId eNumericId = ((CCharacterAttrShowConf)(conf)).Numeric;
					switch (ExprUtility.Subtract(((int)eNumericId), (110)))
					{
					case 4:
						num = 15;
						goto end_IL_0007;
					case 2:
						num = 2;
						goto end_IL_0007;
					case 6:
						num = 9;
						goto end_IL_0007;
					case 0:
						num = 8;
						goto end_IL_0007;
					}
					goto IL_0153;
				}
				case 5:
					conf = data.Conf;
					_attrType = ((CCharacterAttrShowConf)(conf)).Numeric;
					((Item_SkillAttriValue)(this)).SetValue((data.value), (data.lastValue), (data.maxValue));
					num = ((!data.isMax) ? 3 : 12);
					break;
				default:
					if (_hasLastShownValue)
					{
						num = 11;
						break;
					}
					goto IL_0377;
				case 7:
					((UIStateBinder)(((Item_SkillAttriValueBase)(this)).u_ComTypeUIStateBinder)).ApplyState((ExprUtility.Multiply((-1691519837), (0))));
					goto IL_036c;
				case 8:
					((UIStateBinder)(((Item_SkillAttriValueBase)(this)).u_ComRefName)).ApplyState((ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0153;
				case 9:
					((UIStateBinder)(((Item_SkillAttriValueBase)(this)).u_ComRefName)).ApplyState((3));
					goto IL_0153;
				case 13:
					((UIStateBinder)(((Item_SkillAttriValueBase)(this)).u_ComTypeUIStateBinder)).ApplyState((0));
					goto IL_036c;
				case 4:
					((UIStateBinder)(((Item_SkillAttriValueBase)(this)).u_ComTypeUIStateBinder)).ApplyState((1));
					((UIStateBinder)(((Item_SkillAttriValueBase)(this)).u_ComRefName)).ApplyState((6));
					goto IL_036c;
				case 0:
					{
						((Item_SkillAttriValue)(this)).PlayChangeAnim((data.value));
						_lastShownValue = data.value;
						_hasLastShownValue = (byte)(1) != 0;
						return;
					}
					IL_0377:
					num = 5;
					break;
					IL_0153:
					num = 7;
					break;
					IL_036c:
					num = 0;
					break;
					end_IL_0007:
					break;
				}
			}
		}

		private unsafe void SetValue(FP value, FP lastValue, FP maxValue)
		{
			int num = 2;
			while (true)
			{
				FP fP;
				switch (num)
				{
				case 3:
				{
					Image image = ((Item_SkillAttriValueBase)(this)).u_ComImg_Prg_ValueImage;
					fP = (value) / (maxValue);
					((Image)(image)).fillAmount = (((FP*)((nint)(&fP)))->AsFloat());
					Image image2 = ((Item_SkillAttriValueBase)(this)).u_ComImg_Prg_BufferImage;
					fP = (lastValue) / (maxValue);
					((Image)(image2)).fillAmount = (((FP*)((nint)(&fP)))->AsFloat());
					goto IL_00f0;
				}
				case 1:
				{
					Image image3 = ((Item_SkillAttriValueBase)(this)).u_ComImg_Prg_ValueImage;
					fP = (lastValue) / (maxValue);
					((Image)(image3)).fillAmount = (((FP*)((nint)(&fP)))->AsFloat());
					Image image4 = ((Item_SkillAttriValueBase)(this)).u_ComImg_Prg_BufferImage;
					fP = (value) / (maxValue);
					((Image)(image4)).fillAmount = (((FP*)((nint)(&fP)))->AsFloat());
					goto IL_00f0;
				}
				default:
				{
					string text = BattleAPI.GetNumericFinalValueStr((cfg.numeric.ENumericId)((int)_attrType), (value));
					((TMP_Text)(((Item_SkillAttriValueBase)(this)).u_ComTxt_ValueTextMeshProUGUI)).text = (string)(text);
					num = ((lastValue) > (value) ? 3 : 1);
					break;
				}
				case 0:
					{
						((UIStateBinder)(((Item_SkillAttriValueBase)(this)).u_ComBuffColorUIStateBinder)).ApplyState((((lastValue) > (value) ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_00f0:
					num = 0;
					break;
				}
			}
		}

		public void ResetAnimBaseline()
		{
			_hasLastShownValue = (byte)(0) != 0;
			_lastShownValue = (FP)(0);
		}

		private void PlayChangeAnim(FP newValue)
		{
			int num = 14;
			bool flag = default;
			FP lastShownValue = default;
			UIAnimationAdapter uIAnimationAdapter5 = default;
			UIAnimationAdapter uIAnimationAdapter3 = default;
			UIAnimationAdapter uIAnimationAdapter7 = default;
			UIAnimationAdapter uIAnimationAdapter = default;
			object obj = default;
			while (true)
			{
				UIAnimationAdapter uIAnimationAdapter6;
				string text;
				switch (num)
				{
				case 7:
					flag = (((newValue) - (lastShownValue)) / (lastShownValue)) >= (BoostGrowthRatio);
					goto IL_00c4;
				case 10:
				{
					UIAnimationAdapter uIAnimationAdapter4 = ((Item_SkillAttriValueBase)(this)).u_ComUIAnimationAdapter;
					if ((object)uIAnimationAdapter4 == null)
					{
						uIAnimationAdapter5 = uIAnimationAdapter4;
						num = 12;
					}
					else
					{
						uIAnimationAdapter5 = uIAnimationAdapter4;
						num = 5;
					}
					break;
				}
				case 11:
					return;
				case 0:
					if ((newValue) > (lastShownValue))
					{
						num = 3;
						break;
					}
					return;
				case 8:
					lastShownValue = _lastShownValue;
					num = ((newValue) < (lastShownValue) ? 10 : 0);
					break;
				case 6:
				{
					UIAnimationAdapter uIAnimationAdapter8 = uIAnimationAdapter3;
					if (!flag)
					{
						uIAnimationAdapter7 = uIAnimationAdapter8;
						num = 2;
					}
					else
					{
						uIAnimationAdapter7 = uIAnimationAdapter8;
						num = 1;
					}
					break;
				}
				case 2:
					uIAnimationAdapter6 = uIAnimationAdapter7;
					text = "UI_Item_SkillAttriValue_Growth";
					goto IL_02af;
				case 9:
					flag = (byte)(1) != 0;
					goto IL_00c4;
				case 12:
					return;
				case 5:
					((ETTask)(((UIAnimationAdapter)(uIAnimationAdapter5)).Play((string)("UI_Item_SkillAttriValue_reduce"), (((byte)(0))) != 0, (0), (((byte)(0))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).Coroutine();
					return;
				case 1:
					uIAnimationAdapter6 = uIAnimationAdapter7;
					text = "UI_Item_SkillAttriValue_BoostGrowth";
					goto IL_02af;
				case 4:
				{
					UIAnimationAdapter uIAnimationAdapter2 = ((Item_SkillAttriValueBase)(this)).u_ComUIAnimationAdapter;
					if ((object)uIAnimationAdapter2 == null)
					{
						uIAnimationAdapter3 = uIAnimationAdapter2;
						num = 11;
					}
					else
					{
						uIAnimationAdapter3 = uIAnimationAdapter2;
						num = 6;
					}
					break;
				}
				default:
					if (!_hasLastShownValue)
					{
						return;
					}
					num = 8;
					break;
				case 13:
					((ETTask)(((UIAnimationAdapter)(uIAnimationAdapter)).Play((string)(obj), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (0), (((byte)(0))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).Coroutine();
					return;
				case 3:
					{
						num = ((lastShownValue) <= ((FP)(0)) ? 9 : 7);
						break;
					}
					IL_00c4:
					num = 4;
					break;
					IL_02af:
					obj = text;
					uIAnimationAdapter = uIAnimationAdapter6;
					num = 13;
					break;
				}
			}
		}
	}
}
