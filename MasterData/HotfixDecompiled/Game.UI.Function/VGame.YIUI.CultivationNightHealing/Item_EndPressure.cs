namespace VGame.YIUI.CultivationNightHealing
{
	public sealed class Item_EndPressure : Item_EndPressureBase
	{
		public unsafe void Update((string name, int before, int after, int max) data)
		{
			int num = 0;
			int num2 = default;
			cfg.Cultivation.EPressureGradeType ePressureGradeType = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					int num3 = num2;
					((UIStateBinder)(((Item_EndPressureBase)(this)).u_ComItem_EndPressureUIStateBinder)).ApplyState((num3));
					return;
				}
				case 1:
					num2 = (((int)ePressureGradeType <= 2) ? ((int)ePressureGradeType) : 2);
					num = 2;
					continue;
				}
				((TMP_Text)(((Item_EndPressureBase)(this)).u_ComTxt_NameTextMeshProUGUI)).text = (string)(data.name);
				data.after = Mathf.Clamp((0), (data.after), (data.max));
				((TMP_Text)(((Item_EndPressureBase)(this)).u_ComTxt_BeforeTextMeshProUGUI)).text = (string)(ZString.Format((string)("{0}/{1}"), (data.before), (data.max)));
				((TMP_Text)(((Item_EndPressureBase)(this)).u_ComTxt_AfterTextMeshProUGUI)).text = (string)(ZString.Format((string)("{0}/{1}"), (data.after), (data.max)));
				if (CultivationUtil.TryGetPressureGradeType((ExprUtility.Divide((data.after), (data.max))), out ePressureGradeType))
				{
					num = 1;
					continue;
				}
				return;
			}
		}
	}
}
