namespace VGame.YIUI.CultivationNightHealing
{
	public sealed class Item_PressureValue : Item_PressureValueBase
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

		public unsafe void SetData(int before, int after, int max)
		{
			cfg.Cultivation.EPressureGradeType ePressureGradeType = default;
						goto __obf_state_769_default;
			__obf_state_769_0:
				((Item_PressureValue)(this)).ApplyPressureGradeType((cfg.Cultivation.EPressureGradeType)((int)ePressureGradeType));
				goto IL_0022;
			__obf_state_769_default:
				((TMP_Text)(((Item_PressureValueBase)(this)).u_ComTxt_ValueTextMeshProUGUI)).text = (string)(before.ToString());
				((TMP_Text)(((Item_PressureValueBase)(this)).u_ComTxt_ReferenceValueTextMeshProUGUI)).text = (string)(after.ToString());
				if (CultivationUtil.TryGetPressureGradeType(((float)after / (float)max), out ePressureGradeType))
				{
					goto __obf_state_769_0;
				}
				goto IL_0022;
			__obf_state_769_1:
				{
					((Item_PressureValueBase)(this)).ApplyStateValueMode((Item_PressureValueBase.EValueMode)(ExprUtility.Xor((-2097817526), (-2097817525))));
					return;
				}
			IL_0022:
				goto __obf_state_769_1;


		}

		private void ApplyPressureGradeType(cfg.Cultivation.EPressureGradeType gradeType)
		{
			int num = Mathf.Clamp(((int)gradeType), (0), (2));
			((UIStateBinder)(((Item_PressureValueBase)(this)).u_ComPressureStates)).ApplyState((num));
		}
	}
}
