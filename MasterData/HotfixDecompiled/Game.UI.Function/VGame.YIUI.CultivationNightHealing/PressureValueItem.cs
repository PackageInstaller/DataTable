namespace VGame.YIUI.CultivationNightHealing
{
	public sealed class PressureValueItem : PressureValueItemBase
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

		public unsafe void UpdatePressure(int pressure, int pressureMax)
		{
			int num = 2;
			cfg.Cultivation.EPressureGradeType ePressureGradeType = default;
			while (true)
			{
				switch (num)
				{
				default:
					((TMP_Text)(((PressureValueItemBase)(this)).u_ComTxt_valueTextMeshProUGUI)).text = (string)(ZString.Format((string)("{0}/{1}"), (pressure), (pressureMax)));
					num = (CultivationUtil.TryGetPressureGradeType((ExprUtility.Divide((pressure), (pressureMax))), out ePressureGradeType) ? 1 : 0);
					break;
				case 0:
					((UIDataValueBase<int>)(((PressureValueItemBase)(this)).u_DataPressureGradeType)).SetValue((0), (((byte)(0))) != 0, (((byte)(1))) != 0);
					((Graphic)(((PressureValueItemBase)(this)).u_ComTxt_valueTextMeshProUGUI)).color = (CultivationViewUtil.GetPressureNightHealingTextColor((cfg.Cultivation.EPressureGradeType)(0)));
					return;
				case 1:
					((UIDataValueBase<int>)(((PressureValueItemBase)(this)).u_DataPressureGradeType)).SetValue(((int)ePressureGradeType), (((byte)(0))) != 0, (((byte)(1))) != 0);
					((Graphic)(((PressureValueItemBase)(this)).u_ComTxt_valueTextMeshProUGUI)).color = (CultivationViewUtil.GetPressureNightHealingTextColor((cfg.Cultivation.EPressureGradeType)((int)ePressureGradeType)));
					return;
				}
			}
		}
	}
}
