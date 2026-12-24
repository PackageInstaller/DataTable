namespace VGame.YIUI.CultivationSchedule
{
	public sealed class Item_SpecialityValue_1 : Item_SpecialityValue_1Base
	{
		private Item_SpecialityValue_1Data _data;

		public void Update(Item_SpecialityValue_1Data data)
		{
			int num = ((data == null) ? 2 : 1);
			while (true)
			{
				switch (num)
				{
				default:
					((UIBase)(this)).SetActive((((byte)(0))) != 0);
					return;
				case 0:
					((TMP_Text)(((Item_SpecialityValue_1Base)(this)).u_ComTxt_NumTextMeshProUGUI)).text = (string)("");
					return;
				case 1:
					_data = data;
					((Item_Cultivation_SpecialityIcon)(((Item_SpecialityValue_1Base)(this)).u_UISlot_SpecialityIcon)).UpdateOnlyShow((cfg.Cultivation.ESpecialityType)((int)data.type), ((data.isActive ? ((byte)1) : ((byte)0))) != 0);
					((TMP_Text)(((Item_SpecialityValue_1Base)(this)).u_ComTxt_NumTextMeshProUGUI)).text = (string)(data.num.ToString());
					if (data.num <= 0)
					{
						num = 0;
						break;
					}
					return;
				}
			}
		}
	}
}
