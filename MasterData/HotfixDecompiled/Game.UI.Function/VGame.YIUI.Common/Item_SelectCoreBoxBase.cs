namespace VGame.YIUI.Common
{
	public abstract class Item_SelectCoreBoxBase : BaseComponent
	{
		public enum ERarity
		{
			Gray,
			Green,
			Blue,
			Purple,
			Yellow
		}

		public const string PkgName = "Common";

		public const string ResName = "Item_SelectCoreBox";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_SelectCoreBox.prefab";

		public UIStateBinder u_ComRarity { get; private set; }

		public UIAnimationAdapter u_ComItem_SelectCoreBoxUIAnimationAdapter { get; private set; }

		public VGameToggle u_ComPnl_BoxVGameToggle { get; private set; }

		public TextMeshProUGUI u_ComTxt_NameTextMeshProUGUI { get; private set; }

		public YIUIMatchUIElementSlot u_ComExpCardListYIUIMatchUIElementSlot { get; private set; }

		public Image u_ComImg_IconImage { get; private set; }

		public YIUIMatchUIElementSlot u_ComCoreLogicListYIUIMatchUIElementSlot { get; private set; }

		public Item_CoreLogic u_UIItem_CoreLogic { get; private set; }

		public Item_CoreLogic u_UIItem_CoreLogic_1 { get; private set; }

		public Item_CoreLogic u_UIItem_CoreLogic_2 { get; private set; }

		public Btn_Battle_CommonBig u_UIBtn_Battle_CommonBig { get; private set; }

		public List<Item_CoreLogic> Item_CoreLogicList { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_SelectCoreBoxBase)(this)).u_ComRarity = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComRarity")));
			((Item_SelectCoreBoxBase)(this)).u_ComItem_SelectCoreBoxUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_SelectCoreBoxUIAnimationAdapter")));
			((Item_SelectCoreBoxBase)(this)).u_ComPnl_BoxVGameToggle = (VGameToggle)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<VGameToggle>((string)("u_ComPnl_BoxVGameToggle")));
			((Item_SelectCoreBoxBase)(this)).u_ComTxt_NameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NameTextMeshProUGUI")));
			((Item_SelectCoreBoxBase)(this)).u_ComExpCardListYIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComExpCardListYIUIMatchUIElementSlot")));
			((Item_SelectCoreBoxBase)(this)).u_ComImg_IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_IconImage")));
			((Item_SelectCoreBoxBase)(this)).u_ComCoreLogicListYIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComCoreLogicListYIUIMatchUIElementSlot")));
			((Item_SelectCoreBoxBase)(this)).u_UIItem_CoreLogic = (Item_CoreLogic)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_CoreLogic>((string)("Item_CoreLogic")));
			((Item_SelectCoreBoxBase)(this)).u_UIItem_CoreLogic_1 = (Item_CoreLogic)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_CoreLogic>((string)("Item_CoreLogic_1")));
			((Item_SelectCoreBoxBase)(this)).u_UIItem_CoreLogic_2 = (Item_CoreLogic)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_CoreLogic>((string)("Item_CoreLogic_2")));
			((Item_SelectCoreBoxBase)(this)).u_UIBtn_Battle_CommonBig = (Btn_Battle_CommonBig)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Battle_CommonBig>((string)("Btn_Battle_CommonBig")));
			((Item_SelectCoreBoxBase)(this)).Item_CoreLogicList = (List<Item_CoreLogic>)(new List<Item_CoreLogic>(3)
			{
				((Item_SelectCoreBoxBase)(this)).u_UIItem_CoreLogic,
				((Item_SelectCoreBoxBase)(this)).u_UIItem_CoreLogic_1,
				((Item_SelectCoreBoxBase)(this)).u_UIItem_CoreLogic_2
			});
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateRarity(ERarity stateEnum)
		{
			((UIStateBinder)(((Item_SelectCoreBoxBase)(this)).u_ComRarity)).ApplyState(((int)stateEnum));
		}
	}
}
