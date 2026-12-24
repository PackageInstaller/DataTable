namespace VGame.YIUI.Common
{
	public sealed class Node_PhysicalExertionItem : Node_PhysicalExertionItemBase
	{
		public void SetData(int ItemID, int CostCount)
		{
			int num = 2;
			CItemConf cItemConf = default;
			(List<ItemData>, long) tuple = default;
			Node_PhysicalExertionItem node_PhysicalExertionItem2 = default;
			Node_PhysicalExertionItem node_PhysicalExertionItem = default;
			int num2 = default;
			while (true)
			{
				Node_PhysicalExertionItem node_PhysicalExertionItem3;
				int num3;
				switch (num)
				{
				case 4:
					((ETTask)(((Image)(((Node_PhysicalExertionItemBase)(this)).u_ComImg_ItemImage)).SetImageSprite((string)(((CItemConf)(cItemConf)).ItemIconName), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).Coroutine();
					((TMP_Text)(((Node_PhysicalExertionItemBase)(this)).u_ComTxt_NumTextMeshProUGUI)).text = (string)(CostCount.ToString());
					tuple = ((BackpackComponent)(((Entity)(YIUIComponent.ClientScene)).BackpackComp())).GetBagItemsAndCountByItemID((ItemID));
					if (((tuple.Item2 < CostCount) ? 1 : 0) != 0)
					{
						node_PhysicalExertionItem2 = this;
						num = 3;
					}
					else
					{
						node_PhysicalExertionItem2 = this;
						num = 1;
					}
					break;
				case 5:
					Log.Error((string)(ZString.Format((string)("[Node_PhysicalExertionItem] ItemID:{0} not found"), (ItemID))));
					((UIBase)(this)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				case 1:
					node_PhysicalExertionItem3 = node_PhysicalExertionItem2;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0197;
				case 3:
					node_PhysicalExertionItem3 = node_PhysicalExertionItem2;
					num3 = 1;
					goto IL_0197;
				default:
					cItemConf = ((TbItemConf)(((Tables)(CfgManager.tables)).TbItemConf)).Get((ItemID));
					num = ((cItemConf == null) ? 5 : 4);
					break;
				case 0:
					{
						((Node_PhysicalExertionItemBase)(node_PhysicalExertionItem)).ApplyStateEnough((Node_PhysicalExertionItemBase.EEnough)(num2));
						((TMP_Text)(((Node_PhysicalExertionItemBase)(this)).u_ComTxt_CountTextMeshProUGUI)).text = (string)(ZString.Format((string)("(当前拥有{0})"), (tuple.Item2)));
						return;
					}
					IL_0197:
					num2 = num3;
					node_PhysicalExertionItem = node_PhysicalExertionItem3;
					num = 0;
					break;
				}
			}
		}
	}
}
