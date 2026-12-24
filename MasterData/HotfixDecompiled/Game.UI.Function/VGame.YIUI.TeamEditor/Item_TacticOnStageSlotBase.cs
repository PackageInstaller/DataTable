namespace VGame.YIUI.TeamEditor
{
	public abstract class Item_TacticOnStageSlotBase : BaseComponent
	{
		public const string PkgName = "TeamEditor";

		public const string ResName = "Item_TacticOnStageSlot";

		public const string ResLoadPath = "VGameUI/TeamEditor/Prefabs/Item/Item_TacticOnStageSlot.prefab";

		public RectTransform u_ComRT_RootRectTransform { get; private set; }

		public RectTransform u_ComRT_SizeRectTransform { get; private set; }

		public DragItemSlot u_ComItem_TacticOnStageSlotDragItemSlot { get; private set; }

		public UIDOTweenEx u_ComItem_TacticOnStageSlotUIDOTweenEx { get; private set; }

		public Image u_ComW_CurBGImage { get; private set; }

		public Image u_ComW_NextBGImage { get; private set; }

		public Image u_ComW_OverBGImage { get; private set; }

		public TextMeshProUGUI u_ComW_OverRoundNumTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComW_OverSFTitleTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComW_OverSFDescTextMeshProUGUI { get; private set; }

		public Image u_ComW_SuccImgImage { get; private set; }

		public Image u_ComW_FailImgImage { get; private set; }

		public TextMeshProUGUI u_ComW_CurRoundNumTextMeshProUGUI { get; private set; }

		public Image u_ComW_CurSFImage { get; private set; }

		public TextMeshProUGUI u_ComW_CurSFTitleTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComW_CurSFDescTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComW_NextRoundNumTextMeshProUGUI { get; private set; }

		public Image u_ComW_NextSFImage { get; private set; }

		public TextMeshProUGUI u_ComW_NextSFTitleTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComW_NextSFDescTextMeshProUGUI { get; private set; }

		public RectTransform u_ComRT_AnimeRootRectTransform { get; private set; }

		public Image u_ComW_OverSFImage { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_TacticOnStageSlotBase)(this)).u_ComRT_RootRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComRT_RootRectTransform")));
			((Item_TacticOnStageSlotBase)(this)).u_ComRT_SizeRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComRT_SizeRectTransform")));
			((Item_TacticOnStageSlotBase)(this)).u_ComItem_TacticOnStageSlotDragItemSlot = (DragItemSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<DragItemSlot>((string)("u_ComItem_TacticOnStageSlotDragItemSlot")));
			((Item_TacticOnStageSlotBase)(this)).u_ComItem_TacticOnStageSlotUIDOTweenEx = (UIDOTweenEx)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIDOTweenEx>((string)("u_ComItem_TacticOnStageSlotUIDOTweenEx")));
			((Item_TacticOnStageSlotBase)(this)).u_ComW_CurBGImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComW_CurBGImage")));
			((Item_TacticOnStageSlotBase)(this)).u_ComW_NextBGImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComW_NextBGImage")));
			((Item_TacticOnStageSlotBase)(this)).u_ComW_OverBGImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComW_OverBGImage")));
			((Item_TacticOnStageSlotBase)(this)).u_ComW_OverRoundNumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComW_OverRoundNumTextMeshProUGUI")));
			((Item_TacticOnStageSlotBase)(this)).u_ComW_OverSFTitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComW_OverSFTitleTextMeshProUGUI")));
			((Item_TacticOnStageSlotBase)(this)).u_ComW_OverSFDescTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComW_OverSFDescTextMeshProUGUI")));
			((Item_TacticOnStageSlotBase)(this)).u_ComW_SuccImgImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComW_SuccImgImage")));
			((Item_TacticOnStageSlotBase)(this)).u_ComW_FailImgImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComW_FailImgImage")));
			((Item_TacticOnStageSlotBase)(this)).u_ComW_CurRoundNumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComW_CurRoundNumTextMeshProUGUI")));
			((Item_TacticOnStageSlotBase)(this)).u_ComW_CurSFImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComW_CurSFImage")));
			((Item_TacticOnStageSlotBase)(this)).u_ComW_CurSFTitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComW_CurSFTitleTextMeshProUGUI")));
			((Item_TacticOnStageSlotBase)(this)).u_ComW_CurSFDescTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComW_CurSFDescTextMeshProUGUI")));
			((Item_TacticOnStageSlotBase)(this)).u_ComW_NextRoundNumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComW_NextRoundNumTextMeshProUGUI")));
			((Item_TacticOnStageSlotBase)(this)).u_ComW_NextSFImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComW_NextSFImage")));
			((Item_TacticOnStageSlotBase)(this)).u_ComW_NextSFTitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComW_NextSFTitleTextMeshProUGUI")));
			((Item_TacticOnStageSlotBase)(this)).u_ComW_NextSFDescTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComW_NextSFDescTextMeshProUGUI")));
			((Item_TacticOnStageSlotBase)(this)).u_ComRT_AnimeRootRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComRT_AnimeRootRectTransform")));
			((Item_TacticOnStageSlotBase)(this)).u_ComW_OverSFImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComW_OverSFImage")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
