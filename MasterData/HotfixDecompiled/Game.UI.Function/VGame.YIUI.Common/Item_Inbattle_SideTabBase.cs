namespace VGame.YIUI.Common
{
	public abstract class Item_Inbattle_SideTabBase : BaseComponent
	{
		public enum EIsSelect
		{
			Selected,
			Unselected
		}

		public enum ETabSide
		{
			LeftSide,
			RightSide
		}

		public const string PkgName = "Common";

		public const string ResName = "Item_Inbattle_SideTab";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Battle/Item_Inbattle_SideTab.prefab";

		public VGameToggle u_ComItem_Inbattle_SideTabVGameToggle { get; private set; }

		public UIStateBinder u_ComIsSelect { get; private set; }

		public UIStateBinder u_ComTabSide { get; private set; }

		public UIAnimationAdapter u_ComItem_Inbattle_SideTabUIAnimationAdapter { get; private set; }

		public Image u_ComImg_IconImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_NameTextMeshProUGUI { get; private set; }

		public Image u_ComImg_Icon_1Image { get; private set; }

		public TextMeshProUGUI u_ComTxt_Name_1TextMeshProUGUI { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_Inbattle_SideTabBase)(this)).u_ComItem_Inbattle_SideTabVGameToggle = (VGameToggle)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<VGameToggle>((string)("u_ComItem_Inbattle_SideTabVGameToggle")));
			((Item_Inbattle_SideTabBase)(this)).u_ComIsSelect = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComIsSelect")));
			((Item_Inbattle_SideTabBase)(this)).u_ComTabSide = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComTabSide")));
			((Item_Inbattle_SideTabBase)(this)).u_ComItem_Inbattle_SideTabUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_Inbattle_SideTabUIAnimationAdapter")));
			((Item_Inbattle_SideTabBase)(this)).u_ComImg_IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_IconImage")));
			((Item_Inbattle_SideTabBase)(this)).u_ComTxt_NameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NameTextMeshProUGUI")));
			((Item_Inbattle_SideTabBase)(this)).u_ComImg_Icon_1Image = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_Icon_1Image")));
			((Item_Inbattle_SideTabBase)(this)).u_ComTxt_Name_1TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Name_1TextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateIsSelect(EIsSelect stateEnum)
		{
			((UIStateBinder)(((Item_Inbattle_SideTabBase)(this)).u_ComIsSelect)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateTabSide(ETabSide stateEnum)
		{
			((UIStateBinder)(((Item_Inbattle_SideTabBase)(this)).u_ComTabSide)).ApplyState(((int)stateEnum));
		}
	}
}
