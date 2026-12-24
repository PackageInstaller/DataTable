namespace VGame.YIUI.Common
{
	public sealed class Item_InBattle_TopTab : Item_InBattle_TopTabBase
	{
		public void SetData(Item_InBattle_TopTabData data)
		{
			TextMeshProUGUI textMeshProUGUI6 = default;
			TextMeshProUGUI textMeshProUGUI7 = default;
			object obj2 = default;
			TextMeshProUGUI textMeshProUGUI3 = default;
			TextMeshProUGUI textMeshProUGUI = default;
			object obj = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI5;
				string text2;
				TextMeshProUGUI textMeshProUGUI2;
				string text;
				switch (num)
				{
				case 2:
					textMeshProUGUI5 = textMeshProUGUI6;
					text2 = "???";
					goto IL_00f0;
				case 3:
					textMeshProUGUI5 = textMeshProUGUI6;
					text2 = data.Name;
					goto IL_00f0;
				case 5:
				{
					((TMP_Text)(textMeshProUGUI7)).SetText((string)(obj2), (((byte)(1))) != 0);
					TextMeshProUGUI textMeshProUGUI8 = ((Item_InBattle_TopTabBase)(this)).u_ComTxt_Name_1TextMeshProUGUI;
					if (!data.Unlocked)
					{
						textMeshProUGUI6 = textMeshProUGUI8;
						num = 2;
					}
					else
					{
						textMeshProUGUI6 = textMeshProUGUI8;
						num = 3;
					}
					break;
				}
				case 0:
					textMeshProUGUI2 = textMeshProUGUI3;
					text = "???";
					goto IL_00c9;
				default:
				{
					((Item_InBattle_TopTab)(this)).SetIndex((data.Index));
					TextMeshProUGUI textMeshProUGUI4 = ((Item_InBattle_TopTabBase)(this)).u_ComTxt_NameTextMeshProUGUI;
					if (!data.Unlocked)
					{
						textMeshProUGUI3 = textMeshProUGUI4;
						num = 0;
					}
					else
					{
						textMeshProUGUI3 = textMeshProUGUI4;
						num = 6;
					}
					break;
				}
				case 6:
					textMeshProUGUI2 = textMeshProUGUI3;
					text = data.Name;
					goto IL_00c9;
				case 4:
					{
						((TMP_Text)(textMeshProUGUI)).SetText((string)(obj), (((byte)(1))) != 0);
						return;
					}
					IL_00f0:
					obj = text2;
					textMeshProUGUI = textMeshProUGUI5;
					num = 4;
					break;
					IL_00c9:
					obj2 = text;
					textMeshProUGUI7 = textMeshProUGUI2;
					num = 5;
					break;
				}
			}
		}

		public void SetIndex(int index)
		{
			int num = ((index == 0) ? 3 : 2);
			ENumber eNumber2 = default;
						goto __obf_state_1263_1;
			__obf_state_1263_1:
				eNumber2 = (ENumber)(1);
				goto IL_0036;
			__obf_state_1263_3:
				eNumber2 = (ENumber)(0);
				goto IL_0036;
			__obf_state_1263_default:
				if (index != (1))
				{
					eNumber2 = (ENumber)2;
					goto IL_0036;
				}
				goto __obf_state_1263_1;
			__obf_state_1263_0:
				{
					ENumber eNumber = eNumber2;
					((Item_InBattle_TopTabBase)(this)).ApplyStateNumber((Item_InBattle_TopTabBase.ENumber)((int)eNumber));
					return;
				}
			IL_0036:
				goto __obf_state_1263_0;


		}

		public void SetSelected(bool selected)
		{
			int num = 0;
			Item_InBattle_TopTab item_InBattle_TopTab3 = default;
			Item_InBattle_TopTab item_InBattle_TopTab = default;
			int num2 = default;
			while (true)
			{
				Item_InBattle_TopTab item_InBattle_TopTab2;
				int num3;
				switch (num)
				{
				case 1:
					item_InBattle_TopTab2 = item_InBattle_TopTab3;
					num3 = 1;
					goto IL_005a;
				case 3:
					item_InBattle_TopTab2 = item_InBattle_TopTab3;
					num3 = 0;
					goto IL_005a;
				case 2:
					{
						((Item_InBattle_TopTabBase)(item_InBattle_TopTab)).ApplyStateIsSelect((Item_InBattle_TopTabBase.EIsSelect)(num2));
						return;
					}
					IL_005a:
					num2 = num3;
					item_InBattle_TopTab = item_InBattle_TopTab2;
					num = 2;
					continue;
				}
				if (!selected)
				{
					item_InBattle_TopTab3 = this;
					num = 1;
				}
				else
				{
					item_InBattle_TopTab3 = this;
					num = 3;
				}
			}
		}
	}
}
