namespace VGame.YIUI.CultivationSchedule
{
	public sealed class Item_SpecialityValue_2 : Item_SpecialityValue_2Base
	{
		public void Update(Item_SpecialityValue_2Data data)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 = data.requiredLevel;
					goto IL_0043;
				case 3:
					((TMP_Text)(((Item_SpecialityValue_2Base)(this)).u_ComTxt_NumTextMeshProUGUI)).text = (string)(ZString.Format((string)("<color=#de0000>{0}</color>/{1}"), (num2), (data.requiredLevel)));
					return;
				default:
					((Item_Cultivation_SpecialityIcon)(((Item_SpecialityValue_2Base)(this)).u_UISlot_SpecialityIcon)).Update((cfg.Cultivation.ESpecialityType)((int)data.type), ((data.isRequired ? ((byte)1) : ((byte)0))) != 0, ((data.isScheduled ? ((byte)1) : ((byte)0))) != 0);
					((UIBase)(this)).SetActive((((data.requiredLevel > ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
					num2 = data.currentLevel;
					if (num2 > data.requiredLevel)
					{
						num = 0;
						break;
					}
					goto IL_0043;
				case 4:
					num = ((!data.isRequired) ? 3 : 1);
					break;
				case 1:
					{
						((TMP_Text)(((Item_SpecialityValue_2Base)(this)).u_ComTxt_NumTextMeshProUGUI)).text = (string)(ZString.Format((string)("{0}/{1}"), (num2), (data.requiredLevel)));
						return;
					}
					IL_0043:
					num = 4;
					break;
				}
			}
		}
	}
}
