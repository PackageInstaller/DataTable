namespace VGame.YIUI.BattleTopHud
{
	public abstract class OurPlayerHeadBase : BaseComponent
	{
		public const string PkgName = "BattleTopHud";

		public const string ResName = "OurPlayerHead";

		public const string ResLoadPath = "VGameUI/BattleTopHud/Prefabs/OurPlayerHead.prefab";

		public YIUIPrefabSlot u_ComSlot_Item_Head_BigYIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_Item_Head_Small_1YIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_Item_Head_Small_2YIUIPrefabSlot { get; private set; }

		public Item_Head_Big u_UIItem_Head_Big { get; private set; }

		public Item_Head_Small u_UIItem_Head_Small_1 { get; private set; }

		public Item_Head_Small u_UIItem_Head_Small_2 { get; private set; }

		protected sealed override void UIBind()
		{
			((OurPlayerHeadBase)(this)).u_ComSlot_Item_Head_BigYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_Item_Head_BigYIUIPrefabSlot")));
			((OurPlayerHeadBase)(this)).u_ComSlot_Item_Head_Small_1YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_Item_Head_Small_1YIUIPrefabSlot")));
			((OurPlayerHeadBase)(this)).u_ComSlot_Item_Head_Small_2YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_Item_Head_Small_2YIUIPrefabSlot")));
			((OurPlayerHeadBase)(this)).u_UIItem_Head_Big = (Item_Head_Big)(YIUIFactory.InstantiateResetToFullScreen<Item_Head_Big>((RectTransform)(((OurPlayerHeadBase)(this)).u_ComSlot_Item_Head_BigYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_Head_Big"), (UIBase)(((OurPlayerHeadBase)(this)).u_UIItem_Head_Big));
			((OurPlayerHeadBase)(this)).u_ComSlot_Item_Head_BigYIUIPrefabSlot.rumTimeChildUIBase = ((OurPlayerHeadBase)(this)).u_UIItem_Head_Big;
			((OurPlayerHeadBase)(this)).u_UIItem_Head_Small_1 = (Item_Head_Small)(YIUIFactory.InstantiateResetToFullScreen<Item_Head_Small>((RectTransform)(((OurPlayerHeadBase)(this)).u_ComSlot_Item_Head_Small_1YIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_Head_Small_1"), (UIBase)(((OurPlayerHeadBase)(this)).u_UIItem_Head_Small_1));
			((OurPlayerHeadBase)(this)).u_ComSlot_Item_Head_Small_1YIUIPrefabSlot.rumTimeChildUIBase = ((OurPlayerHeadBase)(this)).u_UIItem_Head_Small_1;
			((OurPlayerHeadBase)(this)).u_UIItem_Head_Small_2 = (Item_Head_Small)(YIUIFactory.InstantiateResetToFullScreen<Item_Head_Small>((RectTransform)(((OurPlayerHeadBase)(this)).u_ComSlot_Item_Head_Small_2YIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_Head_Small_2"), (UIBase)(((OurPlayerHeadBase)(this)).u_UIItem_Head_Small_2));
			((OurPlayerHeadBase)(this)).u_ComSlot_Item_Head_Small_2YIUIPrefabSlot.rumTimeChildUIBase = ((OurPlayerHeadBase)(this)).u_UIItem_Head_Small_2;
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
