namespace VGame.YIUI.Common
{
	public sealed class Item_PhysicalExertionContent : Item_PhysicalExertionContentBase
	{
		public void SetData(int score, string ratingText, bool isGlory)
		{
			int num = 5;
			CItemConf cItemConf = default;
			TextMeshProUGUI textMeshProUGUI3 = default;
			TextMeshProUGUI textMeshProUGUI = default;
			int num2 = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI2;
				int num3;
				switch (num)
				{
				default:
					cItemConf = ((TbItemConf)(((Tables)(CfgManager.tables)).TbItemConf)).Get((((TbEnergyConst)(((Tables)(CfgManager.tables)).TbEnergyConst)).CompensateItem));
					num = ((cItemConf == null) ? 1 : 3);
					break;
				case 2:
					textMeshProUGUI2 = textMeshProUGUI3;
					num3 = 0x6472102A ^ 1685488843;
					goto IL_01bb;
				case 3:
				{
					((TMP_Text)(((Item_PhysicalExertionContentBase)(this)).u_ComTxt_Text01TextMeshProUGUI)).text = (string)(ZString.Format((string)(Lang.GetText((300252), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)), (score), (string)(ratingText)));
					((TMP_Text)(((Item_PhysicalExertionContentBase)(this)).u_ComTxt_Text02TextMeshProUGUI)).text = (string)(ZString.Format((string)(Lang.GetText((ExprUtility.Multiply((989682333), (-189737601))), (((byte)(0))) != 0)), (string)(((CItemConf)(cItemConf)).Name)));
					TextMeshProUGUI textMeshProUGUI4 = ((Item_PhysicalExertionContentBase)(this)).u_ComTxt_Text03TextMeshProUGUI;
					if (!isGlory)
					{
						textMeshProUGUI3 = textMeshProUGUI4;
						num = 2;
					}
					else
					{
						textMeshProUGUI3 = textMeshProUGUI4;
						num = 0;
					}
					break;
				}
				case 0:
					textMeshProUGUI2 = textMeshProUGUI3;
					num3 = 300258;
					goto IL_01bb;
				case 1:
					Log.Error((string)(ZString.Format((string)("[Item_PhysicalExertionContent] ItemID:{0} not found"), (((TbEnergyConst)(((Tables)(CfgManager.tables)).TbEnergyConst)).CompensateItem))));
					((UIBase)(this)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				case 4:
					{
						((TMP_Text)(textMeshProUGUI)).text = (string)(Lang.GetText((num2), (((byte)(0))) != 0));
						((TMP_Text)(((Item_PhysicalExertionContentBase)(this)).u_ComTxt_TipsTextMeshProUGUI)).text = (string)(Lang.GetText((ExprUtility.Xor((1440991736), (1441226023))), (((byte)(0))) != 0));
						((Node_PhysicalExertionItem)(((Item_PhysicalExertionContentBase)(this)).u_UINode_Item)).SetData((((TbEnergyConst)(((Tables)(CfgManager.tables)).TbEnergyConst)).CompensateItem), (((TbEnergyConst)(((Tables)(CfgManager.tables)).TbEnergyConst)).CompensateItemCnt));
						return;
					}
					IL_01bb:
					num2 = num3;
					textMeshProUGUI = textMeshProUGUI2;
					num = 4;
					break;
				}
			}
		}
	}
}
