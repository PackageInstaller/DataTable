namespace VGame.YIUI.MatchCommissionSettlement
{
	public sealed class Item_Reward_Item : Item_Reward_ItemBase
	{
		public void SetMatchRecordData(int itemId, int count)
		{
			int num = 2;
			TextMeshProUGUI textMeshProUGUI3 = default;
			CItemConf cItemConf = default;
			TextMeshProUGUI textMeshProUGUI = default;
			object obj = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI2;
				string text;
				switch (num)
				{
				case 1:
					textMeshProUGUI2 = textMeshProUGUI3;
					text = string.Empty;
					goto IL_009b;
				case 3:
					textMeshProUGUI2 = textMeshProUGUI3;
					text = ((CItemConf)(cItemConf)).Name;
					goto IL_009b;
				case 0:
					{
						((TMP_Text)(textMeshProUGUI)).text = (string)(obj);
						return;
					}
					IL_009b:
					obj = text;
					textMeshProUGUI = textMeshProUGUI2;
					num = 0;
					continue;
				}
				((Item_CommonItem_1_Big)(((Item_Reward_ItemBase)(this)).u_UIItem_CommonItem_1_Big)).SetCommissionReward((itemId), (count));
				cItemConf = ((TbItemConf)(((Tables)(CfgManager.tables)).TbItemConf)).GetOrDefault((itemId));
				TextMeshProUGUI textMeshProUGUI4 = ((Item_Reward_ItemBase)(this)).u_ComTxt_NameTextMeshProUGUI;
				if (cItemConf == null)
				{
					textMeshProUGUI3 = textMeshProUGUI4;
					num = 1;
				}
				else
				{
					textMeshProUGUI3 = textMeshProUGUI4;
					num = 3;
				}
			}
		}
	}
}
