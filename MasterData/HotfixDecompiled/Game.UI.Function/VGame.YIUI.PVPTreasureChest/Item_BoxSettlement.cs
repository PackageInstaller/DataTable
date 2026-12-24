namespace VGame.YIUI.PVPTreasureChest
{
	public sealed class Item_BoxSettlement : Item_BoxSettlementBase
	{
		private YIUILoopScroll<BoxRewardItem, Item_CommonItem_Num> _loop;

		private readonly List<BoxRewardItem> _items = new List<BoxRewardItem>();

		protected override void Initialize()
		{
			_loop = new YIUILoopScroll<BoxRewardItem, Item_CommonItem_Num>(((Item_BoxSettlementBase)(this)).u_ComLoopScrollHorizontalLoopHorizontalScrollRect, ItemRenderer);
		}

		public void SetData(int boxLevel, int needWinCount, IReadOnlyList<BoxRewardItem> rewards, bool isCurrent)
		{
			int num = 4;
			int num3 = default;
			Item_BoxSettlement item_BoxSettlement3 = default;
			int num4 = default;
			Item_BoxSettlement item_BoxSettlement2 = default;
			while (true)
			{
				Item_BoxSettlement item_BoxSettlement;
				int num2;
				switch (num)
				{
				case 5:
					num3 = 0;
					goto IL_00c6;
				case 6:
					if (num3 < rewards.Count)
					{
						num = 7;
						continue;
					}
					goto IL_007f;
				case 0:
					((Item_BoxSettlementBase)(item_BoxSettlement3)).ApplyStateCurrent((Item_BoxSettlementBase.ECurrent)(num4));
					_items.Clear();
					if (rewards != null)
					{
						num = 5;
						continue;
					}
					goto IL_007f;
				case 1:
					item_BoxSettlement = item_BoxSettlement2;
					num2 = 1;
					goto IL_0179;
				case 7:
					_items.Add(rewards[num3]);
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00c6;
				case 3:
					item_BoxSettlement = item_BoxSettlement2;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0179;
				case 2:
					{
						((YIUILoopScroll<BoxRewardItem, Item_CommonItem_Num>)(_loop)).SetDataRefresh((IList<BoxRewardItem>)(_items));
						return;
					}
					IL_007f:
					num = 2;
					continue;
					IL_00c6:
					num = 6;
					continue;
					IL_0179:
					num4 = num2;
					item_BoxSettlement3 = item_BoxSettlement;
					num = 0;
					continue;
				}
				((TMP_Text)(((Item_BoxSettlementBase)(this)).u_ComTxt_boxlevelTextMeshProUGUI)).SetText((string)(ZString.Format((string)("Lv.{0}"), (boxLevel))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
				((TMP_Text)(((Item_BoxSettlementBase)(this)).u_ComTxt_sessionTextMeshProUGUI)).SetText((string)(ZString.Format((string)("{0}"), (needWinCount))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
				if (!isCurrent)
				{
					item_BoxSettlement2 = this;
					num = 1;
				}
				else
				{
					item_BoxSettlement2 = this;
					num = 3;
				}
			}
		}

		private void ItemRenderer(int index, BoxRewardItem data, Item_CommonItem_Num item, bool select)
		{
			((Item_CommonItem_Num)(item)).SetData((data.ItemId), (data.MinCount), (data.MaxCount), (((byte)(1))) != 0);
		}
	}
}
