namespace VGame.YIUI.Common
{
	public sealed class Item_Common_Rating_Small : Item_Common_Rating_SmallBase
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

		public unsafe void ApplyStateRating(cfg.Cultivation.EAttributeGradeType gradeType)
		{
			Color color2 = default;
			Color color = default;
			CAttributeGradeStyle cAttributeGradeStyle = default;
						goto __obf_state_1240_default;
			__obf_state_1240_1:
				((Graphic)(((Item_Common_Rating_SmallBase)(this)).u_ComBg_RatingProceduralImage)).color = (color2);
				goto IL_011b;
			__obf_state_1240_2:
				((Graphic)(((Item_Common_Rating_SmallBase)(this)).u_ComTxt_RatingTextMeshProUGUI)).color = (color);
				return;
			__obf_state_1240_3:
				if (UIViewHelper.TryParseColor((string)(((CAttributeGradeStyle)(cAttributeGradeStyle)).ImageColor), out color2))
				{
					goto __obf_state_1240_1;
				}
				goto IL_011b;
			__obf_state_1240_0:
				((TMP_Text)(((Item_Common_Rating_SmallBase)(this)).u_ComTxt_RatingTextMeshProUGUI)).text = (string)(Lang.GetText((((CAttributeGradeStyle)(cAttributeGradeStyle)).GradeName), (((byte)(0))) != 0));
				if (UIViewHelper.TryParseColor((string)(((CAttributeGradeStyle)(cAttributeGradeStyle)).TextColor1), out color))
				{
					goto __obf_state_1240_2;
				}
				return;
			__obf_state_1240_default:
				{
					cAttributeGradeStyle = ((TbAttributeGradeStyle)(((Tables)(CfgManager.tables)).TbAttributeGradeStyle)).GetOrDefault((cfg.Cultivation.EAttributeGradeType)((int)gradeType));
					if (cAttributeGradeStyle == null)
					{
						return;
					}
					goto __obf_state_1240_3;
				}
			IL_011b:
				goto __obf_state_1240_0;


		}
	}
}
