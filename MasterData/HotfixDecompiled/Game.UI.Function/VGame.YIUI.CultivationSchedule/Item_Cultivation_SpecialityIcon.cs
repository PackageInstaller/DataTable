namespace VGame.YIUI.CultivationSchedule
{
	public sealed class Item_Cultivation_SpecialityIcon : Item_Cultivation_SpecialityIconBase
	{
		public void Update(cfg.Cultivation.ESpecialityType type, bool isRequire, bool isSelect)
		{
			int num = 5;
			UIStateBinder uIStateBinder3 = default;
			UIStateBinder uIStateBinder = default;
			int num2 = default;
			while (true)
			{
				UIStateBinder uIStateBinder4;
				int num3;
				switch (num)
				{
				case 2:
					((UIStateBinder)(((Item_Cultivation_SpecialityIconBase)(this)).u_ComStates2)).ApplyState((2));
					return;
				case 0:
					uIStateBinder4 = uIStateBinder3;
					num3 = 1;
					goto IL_00bb;
				default:
					((UIStateBinder)(((Item_Cultivation_SpecialityIconBase)(this)).u_ComSpecialityTypeBinder)).ApplyState(((int)type));
					num = ((!isRequire) ? 2 : 1);
					break;
				case 4:
					uIStateBinder4 = uIStateBinder3;
					num3 = 0;
					goto IL_00bb;
				case 1:
				{
					UIStateBinder uIStateBinder2 = ((Item_Cultivation_SpecialityIconBase)(this)).u_ComStates2;
					if (!isSelect)
					{
						uIStateBinder3 = uIStateBinder2;
						num = 0;
					}
					else
					{
						uIStateBinder3 = uIStateBinder2;
						num = 4;
					}
					break;
				}
				case 3:
					{
						((UIStateBinder)(uIStateBinder)).ApplyState((num2));
						return;
					}
					IL_00bb:
					num2 = num3;
					uIStateBinder = uIStateBinder4;
					num = 3;
					break;
				}
			}
		}

		public void UpdateOnlyShow(cfg.Cultivation.ESpecialityType type, bool active)
		{
			int num = 3;
			UIStateBinder uIStateBinder3 = default;
			UIStateBinder uIStateBinder = default;
			int num2 = default;
			while (true)
			{
				UIStateBinder uIStateBinder2;
				int num3;
				switch (num)
				{
				case 0:
					uIStateBinder2 = uIStateBinder3;
					num3 = 0;
					goto IL_007a;
				case 1:
					uIStateBinder2 = uIStateBinder3;
					num3 = 1;
					goto IL_007a;
				case 2:
					{
						((UIStateBinder)(uIStateBinder)).ApplyState((num2));
						return;
					}
					IL_007a:
					num2 = num3;
					uIStateBinder = uIStateBinder2;
					num = 2;
					continue;
				}
				((UIStateBinder)(((Item_Cultivation_SpecialityIconBase)(this)).u_ComSpecialityTypeBinder)).ApplyState(((int)type));
				UIStateBinder uIStateBinder4 = ((Item_Cultivation_SpecialityIconBase)(this)).u_ComStates1;
				if (!active)
				{
					uIStateBinder3 = uIStateBinder4;
					num = 1;
				}
				else
				{
					uIStateBinder3 = uIStateBinder4;
					num = 0;
				}
			}
		}
	}
}
