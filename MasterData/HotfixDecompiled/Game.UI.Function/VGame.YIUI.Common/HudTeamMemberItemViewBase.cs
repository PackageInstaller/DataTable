namespace VGame.YIUI.Common
{
	public abstract class HudTeamMemberItemViewBase : BaseView
	{
		public const string PkgName = "Common";

		public const string ResName = "HudTeamMemberItemView";

		public const string ResLoadPath = "VGameUI/Common/HUD/HudTeamMemberItemView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EViewWindowType ViewWindowType => (EViewWindowType)(0);

		public override EViewStackOption StackOption => (EViewStackOption)2;

		public HorizontalLayoutGroup u_ComHudTeamMemberItemViewHorizontalLayoutGroup { get; private set; }

		public HorizontalLayoutGroup u_ComRT_ItemPanelHorizontalLayoutGroup { get; private set; }

		public Image u_ComItem_Pic_CharaHeadImage { get; private set; }

		public RectTransform u_ComItem_W_InactiveCoverRectTransform { get; private set; }

		public Image u_ComItem_Pic_BloodValueImage { get; private set; }

		public RectTransform u_ComItem_Pnl_BloodRectTransform { get; private set; }

		public Image u_ComItem_Pic_ManaValueImage { get; private set; }

		public RectTransform u_ComItem_Pnl_ManaRectTransform { get; private set; }

		public GridLayoutGroup u_ComItem_Pnl_buffGridLayoutGroup { get; private set; }

		public HorizontalLayoutGroup u_ComItem_Pnl_APHorizontalLayoutGroup { get; private set; }

		public RectTransform u_ComItem_Pnl_LeftRectTransform { get; private set; }

		public RectTransform u_ComItem_Pnl_RightRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_ValueTextMeshProUGUI { get; private set; }

		public HorizontalLayoutGroup u_ComRT_MasterPanelHorizontalLayoutGroup { get; private set; }

		public RectTransform u_ComMaster_Pnl_LeftRectTransform { get; private set; }

		public RectTransform u_ComMaster_Pnl_RightRectTransform { get; private set; }

		public Image u_ComMaster_Pic_CharaHeadImage { get; private set; }

		public RectTransform u_ComMaster_W_InactiveCoverRectTransform { get; private set; }

		public RectTransform u_ComMaster_Pnl_BloodRectTransform { get; private set; }

		public RectTransform u_ComMaster_Pnl_ManaRectTransform { get; private set; }

		public Image u_ComMaster_Pic_BloodValueImage { get; private set; }

		public Image u_ComMaster_Pic_ManaValueImage { get; private set; }

		public GridLayoutGroup u_ComMaster_Pnl_buffGridLayoutGroup { get; private set; }

		public GridLayoutGroup u_ComMaster_Pnl_MasterBuffGridLayoutGroup { get; private set; }

		public RectTransform u_ComPnl_MasterBuffRectTransform { get; private set; }

		public HorizontalLayoutGroup u_ComMaster_Pnl_APHorizontalLayoutGroup { get; private set; }

		public Image u_ComItem_Bg_HeadImage { get; private set; }

		public Image u_ComMasterBg_HeadImage { get; private set; }

		public RectTransform u_ComItem_Pnl_buffRectTransform { get; private set; }

		public RectTransform u_ComMaster_Pnl_buffRectTransform { get; private set; }

		public RectTransform u_ComItem_Pnl_APRectTransform { get; private set; }

		public RectTransform u_ComMaster_Pnl_APRectTransform { get; private set; }

		public UIDOTweenEx u_ComHudTeamMemberItemViewUIDOTweenEx { get; private set; }

		public HorizontalLayoutGroup u_ComRT_EmptyHorizontalLayoutGroup { get; private set; }

		protected sealed override void UIBind()
		{
			((HudTeamMemberItemViewBase)(this)).u_ComHudTeamMemberItemViewHorizontalLayoutGroup = (HorizontalLayoutGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<HorizontalLayoutGroup>((string)("u_ComHudTeamMemberItemViewHorizontalLayoutGroup")));
			((HudTeamMemberItemViewBase)(this)).u_ComRT_ItemPanelHorizontalLayoutGroup = (HorizontalLayoutGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<HorizontalLayoutGroup>((string)("u_ComRT_ItemPanelHorizontalLayoutGroup")));
			((HudTeamMemberItemViewBase)(this)).u_ComItem_Pic_CharaHeadImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComItem_Pic_CharaHeadImage")));
			((HudTeamMemberItemViewBase)(this)).u_ComItem_W_InactiveCoverRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComItem_W_InactiveCoverRectTransform")));
			((HudTeamMemberItemViewBase)(this)).u_ComItem_Pic_BloodValueImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComItem_Pic_BloodValueImage")));
			((HudTeamMemberItemViewBase)(this)).u_ComItem_Pnl_BloodRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComItem_Pnl_BloodRectTransform")));
			((HudTeamMemberItemViewBase)(this)).u_ComItem_Pic_ManaValueImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComItem_Pic_ManaValueImage")));
			((HudTeamMemberItemViewBase)(this)).u_ComItem_Pnl_ManaRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComItem_Pnl_ManaRectTransform")));
			((HudTeamMemberItemViewBase)(this)).u_ComItem_Pnl_buffGridLayoutGroup = (GridLayoutGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<GridLayoutGroup>((string)("u_ComItem_Pnl_buffGridLayoutGroup")));
			((HudTeamMemberItemViewBase)(this)).u_ComItem_Pnl_APHorizontalLayoutGroup = (HorizontalLayoutGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<HorizontalLayoutGroup>((string)("u_ComItem_Pnl_APHorizontalLayoutGroup")));
			((HudTeamMemberItemViewBase)(this)).u_ComItem_Pnl_LeftRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComItem_Pnl_LeftRectTransform")));
			((HudTeamMemberItemViewBase)(this)).u_ComItem_Pnl_RightRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComItem_Pnl_RightRectTransform")));
			((HudTeamMemberItemViewBase)(this)).u_ComTxt_ValueTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ValueTextMeshProUGUI")));
			((HudTeamMemberItemViewBase)(this)).u_ComRT_MasterPanelHorizontalLayoutGroup = (HorizontalLayoutGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<HorizontalLayoutGroup>((string)("u_ComRT_MasterPanelHorizontalLayoutGroup")));
			((HudTeamMemberItemViewBase)(this)).u_ComMaster_Pnl_LeftRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComMaster_Pnl_LeftRectTransform")));
			((HudTeamMemberItemViewBase)(this)).u_ComMaster_Pnl_RightRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComMaster_Pnl_RightRectTransform")));
			((HudTeamMemberItemViewBase)(this)).u_ComMaster_Pic_CharaHeadImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComMaster_Pic_CharaHeadImage")));
			((HudTeamMemberItemViewBase)(this)).u_ComMaster_W_InactiveCoverRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComMaster_W_InactiveCoverRectTransform")));
			((HudTeamMemberItemViewBase)(this)).u_ComMaster_Pnl_BloodRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComMaster_Pnl_BloodRectTransform")));
			((HudTeamMemberItemViewBase)(this)).u_ComMaster_Pnl_ManaRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComMaster_Pnl_ManaRectTransform")));
			((HudTeamMemberItemViewBase)(this)).u_ComMaster_Pic_BloodValueImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComMaster_Pic_BloodValueImage")));
			((HudTeamMemberItemViewBase)(this)).u_ComMaster_Pic_ManaValueImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComMaster_Pic_ManaValueImage")));
			((HudTeamMemberItemViewBase)(this)).u_ComMaster_Pnl_buffGridLayoutGroup = (GridLayoutGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<GridLayoutGroup>((string)("u_ComMaster_Pnl_buffGridLayoutGroup")));
			((HudTeamMemberItemViewBase)(this)).u_ComMaster_Pnl_MasterBuffGridLayoutGroup = (GridLayoutGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<GridLayoutGroup>((string)("u_ComMaster_Pnl_MasterBuffGridLayoutGroup")));
			((HudTeamMemberItemViewBase)(this)).u_ComPnl_MasterBuffRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPnl_MasterBuffRectTransform")));
			((HudTeamMemberItemViewBase)(this)).u_ComMaster_Pnl_APHorizontalLayoutGroup = (HorizontalLayoutGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<HorizontalLayoutGroup>((string)("u_ComMaster_Pnl_APHorizontalLayoutGroup")));
			((HudTeamMemberItemViewBase)(this)).u_ComItem_Bg_HeadImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComItem_Bg_HeadImage")));
			((HudTeamMemberItemViewBase)(this)).u_ComMasterBg_HeadImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComMasterBg_HeadImage")));
			((HudTeamMemberItemViewBase)(this)).u_ComItem_Pnl_buffRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComItem_Pnl_buffRectTransform")));
			((HudTeamMemberItemViewBase)(this)).u_ComMaster_Pnl_buffRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComMaster_Pnl_buffRectTransform")));
			((HudTeamMemberItemViewBase)(this)).u_ComItem_Pnl_APRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComItem_Pnl_APRectTransform")));
			((HudTeamMemberItemViewBase)(this)).u_ComMaster_Pnl_APRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComMaster_Pnl_APRectTransform")));
			((HudTeamMemberItemViewBase)(this)).u_ComHudTeamMemberItemViewUIDOTweenEx = (UIDOTweenEx)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIDOTweenEx>((string)("u_ComHudTeamMemberItemViewUIDOTweenEx")));
			((HudTeamMemberItemViewBase)(this)).u_ComRT_EmptyHorizontalLayoutGroup = (HorizontalLayoutGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<HorizontalLayoutGroup>((string)("u_ComRT_EmptyHorizontalLayoutGroup")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
