namespace VGame.YIUI.CultivationSettlement
{
	public sealed class Item_SettlementCoreBox : Item_SettlementCoreBoxBase
	{
		public void SetData(int CoreBoxId)
		{
			((Item_CoreBox)(((Item_SettlementCoreBoxBase)(this)).u_UIItem_CoreBox)).SetData((CoreBoxId), (((byte)(1))) != 0, (Action<RectTransform, int>)(null), (Action<RectTransform, int, bool>)(null));
		}
	}
}
