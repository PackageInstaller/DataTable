namespace VGame.YIUI.SideHud
{
	public sealed class Item_SkillAttriValueRight : Item_SkillAttriValueRightBase
	{
		private const string AnimReduce = "UI_Item_SkillAttriValue_reduce";

		private const string AnimGrowth = "UI_Item_SkillAttriValue_Growth";

		private const string AnimBoostGrowth = "UI_Item_SkillAttriValue_BoostGrowth";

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
			int num = 7;
			CCharacterAttrShowConf conf = default;
			while (true)
			{
				switch (num)
				{
				case 11:
				{
					cfg.numeric.ENumericId eNumericId = ((CCharacterAttrShowConf)(conf)).Numeric;
					num = (eNumericId - 110) switch
					{
						cfg.numeric.ENumericId.RealGuard => 9, 
						(cfg.numeric.ENumericId)4 => 15, 
						cfg.numeric.ENumericId.None => 1, 
						(cfg.numeric.ENumericId)6 => 10, 
						_ => 12, 
					};
					break;
				}
				case 1:
					((UIStateBinder)(((Item_SkillAttriValueRightBase)(this)).u_ComType)).ApplyState((1));
					((UIStateBinder)(((Item_SkillAttriValueRightBase)(this)).u_ComRefName)).ApplyState((6));
					goto IL_0304;
				default:
					if (_hasLastShownValue)
					{
						num = 3;
						break;
					}
					goto IL_0267;
				case 8:
					((UIStateBinder)(((Item_SkillAttriValueRightBase)(this)).u_ComType)).ApplyState((ExprUtility.Multiply((-1691519837), (0))));
					goto IL_0304;
				case 12:
					((UIStateBinder)(((Item_SkillAttriValueRightBase)(this)).u_ComType)).ApplyState((0));
					goto IL_0304;
				case 4:
					conf = data.Conf;
					_attrType = ((CCharacterAttrShowConf)(conf)).Numeric;
					((Item_SkillAttriValueRight)(this)).SetValue((data.value), (data.lastValue), (data.maxValue));
					num = ((!data.isMax) ? 2 : 11);
					break;
				case 2:
				{
					cfg.numeric.ENumericId eNumericId = ((CCharacterAttrShowConf)(conf)).Numeric;
					switch (eNumericId - 110)
					{
					case cfg.numeric.ENumericId.None:
						num = 0;
						goto end_IL_0007;
					case (cfg.numeric.ENumericId)4:
						num = 5;
						goto end_IL_0007;
					case cfg.numeric.ENumericId.RealGuard:
						num = 6;
						goto end_IL_0007;
					case (cfg.numeric.ENumericId)6:
						num = 13;
						goto end_IL_0007;
					}
					goto IL_0104;
				}
				case 3:
					if ((data.value) == (_lastShownValue))
					{
						return;
					}
					goto IL_0267;
				case 5:
					((UIStateBinder)(((Item_SkillAttriValueRightBase)(this)).u_ComRefName)).ApplyState((4));
					goto IL_0104;
				case 0:
					((UIStateBinder)(((Item_SkillAttriValueRightBase)(this)).u_ComRefName)).ApplyState((ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0104;
				case 9:
					((UIStateBinder)(((Item_SkillAttriValueRightBase)(this)).u_ComType)).ApplyState((2));
					((UIStateBinder)(((Item_SkillAttriValueRightBase)(this)).u_ComRefName)).ApplyState((7));
					goto IL_0304;
				case 15:
					((UIStateBinder)(((Item_SkillAttriValueRightBase)(this)).u_ComType)).ApplyState((ExprUtility.Add((2018297415), (-2018297411))));
					((UIStateBinder)(((Item_SkillAttriValueRightBase)(this)).u_ComRefName)).ApplyState((9));
					goto IL_0304;
				case 6:
					((UIStateBinder)(((Item_SkillAttriValueRightBase)(this)).u_ComRefName)).ApplyState((2));
					goto IL_0104;
				case 10:
					((UIStateBinder)(((Item_SkillAttriValueRightBase)(this)).u_ComType)).ApplyState((3));
					((UIStateBinder)(((Item_SkillAttriValueRightBase)(this)).u_ComRefName)).ApplyState((8));
					goto IL_0304;
				case 13:
					((UIStateBinder)(((Item_SkillAttriValueRightBase)(this)).u_ComRefName)).ApplyState((3));
					goto IL_0104;
				case 14:
					{
						((Item_SkillAttriValueRight)(this)).PlayChangeAnim((data.value));
						_lastShownValue = data.value;
						_hasLastShownValue = (byte)(1) != 0;
						return;
					}
					IL_0104:
					num = 8;
					break;
					IL_0304:
					num = 14;
					break;
					IL_0267:
					num = 4;
					break;
					end_IL_0007:
					break;
				}
			}
		}

		private unsafe void SetValue(FP value, FP lastValue, FP maxValue)
		{
			int num = 1;
			while (true)
			{
				FP fP;
				switch (num)
				{
				case 2:
				{
					Image image3 = ((Item_SkillAttriValueRightBase)(this)).u_ComImg_Prg_ValueImage;
					fP = (lastValue) / (maxValue);
					((Image)(image3)).fillAmount = (((FP*)((nint)(&fP)))->AsFloat());
					Image image4 = ((Item_SkillAttriValueRightBase)(this)).u_ComImg_Prg_BufferImage;
					fP = (value) / (maxValue);
					((Image)(image4)).fillAmount = (((FP*)((nint)(&fP)))->AsFloat());
					goto IL_0136;
				}
				default:
				{
					string text = BattleAPI.GetNumericFinalValueStr((cfg.numeric.ENumericId)((int)_attrType), (value));
					((TMP_Text)(((Item_SkillAttriValueRightBase)(this)).u_ComTxt_ValueTextMeshProUGUI)).text = (string)(text);
					num = ((lastValue) > (value) ? 0 : 2);
					break;
				}
				case 0:
				{
					Image image = ((Item_SkillAttriValueRightBase)(this)).u_ComImg_Prg_ValueImage;
					fP = (value) / (maxValue);
					((Image)(image)).fillAmount = (((FP*)((nint)(&fP)))->AsFloat());
					Image image2 = ((Item_SkillAttriValueRightBase)(this)).u_ComImg_Prg_BufferImage;
					fP = (lastValue) / (maxValue);
					((Image)(image2)).fillAmount = (((FP*)((nint)(&fP)))->AsFloat());
					goto IL_0136;
				}
				case 3:
					{
						((UIStateBinder)(((Item_SkillAttriValueRightBase)(this)).u_ComBufferColor)).ApplyState((((lastValue) > (value) ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_0136:
					num = 3;
					break;
				}
			}
		}

		public void ResetAnimBaseline()
		{
			_hasLastShownValue = (byte)(0) != 0;
			_lastShownValue = (FP)(ExprUtility.Multiply((-1691519837), (0)));
		}

		private void PlayChangeAnim(FP newValue)
		{
			int num = 6;
			UIAnimationAdapter uIAnimationAdapter6 = default;
			UIAnimationAdapter uIAnimationAdapter5 = default;
			UIAnimationAdapter uIAnimationAdapter3 = default;
			object obj = default;
			FP lastShownValue = default;
			UIAnimationAdapter uIAnimationAdapter2 = default;
			bool flag = default;
			while (true)
			{
				UIAnimationAdapter uIAnimationAdapter;
				string text;
				switch (num)
				{
				case 4:
					return;
				case 0:
				{
					UIAnimationAdapter uIAnimationAdapter8 = ((Item_SkillAttriValueRightBase)(this)).u_ComUIAnimationAdapter;
					if ((object)uIAnimationAdapter8 == null)
					{
						uIAnimationAdapter6 = uIAnimationAdapter8;
						num = 7;
					}
					else
					{
						uIAnimationAdapter6 = uIAnimationAdapter8;
						num = 11;
					}
					break;
				}
				case 7:
					return;
				case 9:
				{
					UIAnimationAdapter uIAnimationAdapter4 = ((Item_SkillAttriValueRightBase)(this)).u_ComUIAnimationAdapter;
					if ((object)uIAnimationAdapter4 == null)
					{
						uIAnimationAdapter5 = uIAnimationAdapter4;
						num = 4;
					}
					else
					{
						uIAnimationAdapter5 = uIAnimationAdapter4;
						num = 5;
					}
					break;
				}
				case 13:
					((ETTask)(((UIAnimationAdapter)(uIAnimationAdapter3)).Play((string)(obj), (((byte)(0))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).Coroutine();
					return;
				case 8:
					lastShownValue = _lastShownValue;
					num = ((newValue) < (lastShownValue) ? 0 : 2);
					break;
				case 10:
					uIAnimationAdapter = uIAnimationAdapter2;
					text = "UI_Item_SkillAttriValue_Growth";
					goto IL_029d;
				case 5:
				{
					UIAnimationAdapter uIAnimationAdapter7 = uIAnimationAdapter5;
					if (!flag)
					{
						uIAnimationAdapter2 = uIAnimationAdapter7;
						num = 10;
					}
					else
					{
						uIAnimationAdapter2 = uIAnimationAdapter7;
						num = 3;
					}
					break;
				}
				case 11:
					((ETTask)(((UIAnimationAdapter)(uIAnimationAdapter6)).Play((string)("UI_Item_SkillAttriValue_reduce"), (((byte)(0))) != 0, (0), (((byte)(0))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).Coroutine();
					return;
				case 1:
					flag = (byte)(1) != 0;
					goto IL_01f7;
				case 12:
					flag = (((newValue) - (lastShownValue)) / (lastShownValue)) >= (Item_SkillAttriValue.BoostGrowthRatio);
					goto IL_01f7;
				case 14:
					num = ((!(lastShownValue) <= ((FP)(0))) ? 12 : 1);
					break;
				case 3:
					uIAnimationAdapter = uIAnimationAdapter2;
					text = "UI_Item_SkillAttriValue_BoostGrowth";
					goto IL_029d;
				default:
					if (!_hasLastShownValue)
					{
						return;
					}
					num = 8;
					break;
				case 2:
					{
						if ((newValue) > (lastShownValue))
						{
							num = 14;
							break;
						}
						return;
					}
					IL_029d:
					obj = text;
					uIAnimationAdapter3 = uIAnimationAdapter;
					num = 13;
					break;
					IL_01f7:
					num = 9;
					break;
				}
			}
		}
	}
}
