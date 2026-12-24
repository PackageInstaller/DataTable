namespace VGame.YIUI.PVPTreasureChest
{
	public sealed class Item_CommonItem_Num : Item_CommonItem_NumBase
	{
		protected override void Initialize()
		{
		}

		public void SetData(int itemId, int minCount, int maxCount, bool showTips = true)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 2:
					((Item_CommonItem_1)(((Item_CommonItem_NumBase)(this)).u_UIItem_CommonItem_1)).UpdateData((itemId), (0), (((byte)(0))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, ((showTips ? ((byte)1) : ((byte)0))) != 0, (((byte)(0))) != 0);
					((Item_CommonItem_1)(((Item_CommonItem_NumBase)(this)).u_UIItem_CommonItem_1)).HideRedPoint();
					num = ((minCount != maxCount) ? 1 : 0);
					continue;
				case 0:
					((TMP_Text)(((Item_CommonItem_NumBase)(this)).u_ComTxt_RangeTextMeshProUGUI)).SetText((string)((minCount).ToBigNumber((ENumberUnit)(0), (ENumberLang)(ExprUtility.Multiply((-1691519837), (0))))), (((byte)(1))) != 0);
					return;
				case 1:
					((TMP_Text)(((Item_CommonItem_NumBase)(this)).u_ComTxt_RangeTextMeshProUGUI)).SetText((string)(ZString.Format((string)("{0}~{1}"), (string)((minCount).ToBigNumber((ENumberUnit)(0), (ENumberLang)(ExprUtility.Multiply((-1691519837), (0))))), (string)((maxCount).ToBigNumber((ENumberUnit)(0), (ENumberLang)(0))))), (((byte)(1))) != 0);
					return;
				}
				if (((Item_CommonItem_NumBase)(this)).u_UIItem_CommonItem_1 == null)
				{
					return;
				}
				num = 2;
			}
		}
	}
}
