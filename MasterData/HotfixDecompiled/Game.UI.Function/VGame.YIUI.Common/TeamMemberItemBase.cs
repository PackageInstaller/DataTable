namespace VGame.YIUI.Common
{
	public abstract class TeamMemberItemBase : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "TeamMemberItem";

		public const string ResLoadPath = "VGameUI/Common/TeamMember/Prefabs/TeamMemberItem.prefab";

		public DragItem u_ComTeamMemberItemDragItem { get; private set; }

		public UIDOTweenEx u_ComTeamMemberItemUIDOTweenEx { get; private set; }

		public Image u_ComW_BGImage { get; private set; }

		public Image u_ComW_OnStageBGImage { get; private set; }

		public Image u_ComW_InactiveCoverImage { get; private set; }

		public Image u_ComW_ItemPanelImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_ValueTextMeshProUGUI { get; private set; }

		public Image u_ComPic_BloodValueImage { get; private set; }

		public Image u_ComPic_ManaValueImage { get; private set; }

		public RectTransform u_ComPnl_ManaRectTransform { get; private set; }

		public RectTransform u_ComW_TeamRootRectTransform { get; private set; }

		public RectTransform u_ComRT_SizeRectTransform { get; private set; }

		public RectTransform u_ComPnl_CountValueRectTransform { get; private set; }

		public RectTransform u_ComIconRootRectTransform { get; private set; }

		public RectTransform u_ComPnl_BloodRectTransform { get; private set; }

		public RectTransform u_ComIdxScaleRectTransform { get; private set; }

		public RectTransform u_ComRT_RootRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_ChatTextMeshProUGUI { get; private set; }

		public Animator u_ComTeamMemberItemAnimator { get; private set; }

		public CanvasGroup u_ComChatCanvasGroup { get; private set; }

		protected sealed override void UIBind()
		{
			((TeamMemberItemBase)(this)).u_ComTeamMemberItemDragItem = (DragItem)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<DragItem>((string)("u_ComTeamMemberItemDragItem")));
			((TeamMemberItemBase)(this)).u_ComTeamMemberItemUIDOTweenEx = (UIDOTweenEx)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIDOTweenEx>((string)("u_ComTeamMemberItemUIDOTweenEx")));
			((TeamMemberItemBase)(this)).u_ComW_BGImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComW_BGImage")));
			((TeamMemberItemBase)(this)).u_ComW_OnStageBGImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComW_OnStageBGImage")));
			((TeamMemberItemBase)(this)).u_ComW_InactiveCoverImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComW_InactiveCoverImage")));
			((TeamMemberItemBase)(this)).u_ComW_ItemPanelImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComW_ItemPanelImage")));
			((TeamMemberItemBase)(this)).u_ComTxt_ValueTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ValueTextMeshProUGUI")));
			((TeamMemberItemBase)(this)).u_ComPic_BloodValueImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComPic_BloodValueImage")));
			((TeamMemberItemBase)(this)).u_ComPic_ManaValueImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComPic_ManaValueImage")));
			((TeamMemberItemBase)(this)).u_ComPnl_ManaRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPnl_ManaRectTransform")));
			((TeamMemberItemBase)(this)).u_ComW_TeamRootRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComW_TeamRootRectTransform")));
			((TeamMemberItemBase)(this)).u_ComRT_SizeRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComRT_SizeRectTransform")));
			((TeamMemberItemBase)(this)).u_ComPnl_CountValueRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPnl_CountValueRectTransform")));
			((TeamMemberItemBase)(this)).u_ComIconRootRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComIconRootRectTransform")));
			((TeamMemberItemBase)(this)).u_ComPnl_BloodRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPnl_BloodRectTransform")));
			((TeamMemberItemBase)(this)).u_ComIdxScaleRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComIdxScaleRectTransform")));
			((TeamMemberItemBase)(this)).u_ComRT_RootRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComRT_RootRectTransform")));
			((TeamMemberItemBase)(this)).u_ComTxt_ChatTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ChatTextMeshProUGUI")));
			((TeamMemberItemBase)(this)).u_ComTeamMemberItemAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComTeamMemberItemAnimator")));
			((TeamMemberItemBase)(this)).u_ComChatCanvasGroup = (CanvasGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<CanvasGroup>((string)("u_ComChatCanvasGroup")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
