namespace VGame.YIUI.BoardEditorPanel
{
	public abstract class Item_FeatureBase : BaseComponent
	{
		public const string PkgName = "BoardEditorPanel";

		public const string ResName = "Item_Feature";

		public const string ResLoadPath = "VGameUI/BoardEditorPanel/Prefabs/Item_Feature.prefab";

		public UIStateBinder u_ComItem_FeatureUIStateBinder { get; private set; }

		public Animator u_ComItem_FeatureAnimator { get; private set; }

		public UIButton u_ComNodeYIUIButton { get; private set; }

		public RectTransform u_ComChipBoxLogic_green_EffectRectTransform { get; private set; }

		public RectTransform u_ComChipBoxLogic_yellow_EffectRectTransform { get; private set; }

		public RectTransform u_ComChipBoxLogic_red_EffectRectTransform { get; private set; }

		public RectTransform u_ComChipBoxLogic_blue_EffectRectTransform { get; private set; }

		public RectTransform u_ComChipBoxLogic_white_EffectRectTransform { get; private set; }

		public RectTransform u_ComRight_UnlockRectTransform { get; private set; }

		public RectTransform u_ComValueRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_CostValueTextMeshProUGUI { get; private set; }

		public UIButton u_ComBtn_SwitchYIUIButton { get; private set; }

		public UIStateBinder u_ComBtn_SwitchUIStateBinder { get; private set; }

		public RectTransform u_ComActivatedRectTransform { get; private set; }

		public RectTransform u_ComBg_LockedRectTransform { get; private set; }

		public UIButton u_ComBtn_RightLockedYIUIButton { get; private set; }

		public RectTransform u_ComTipsRectTransform { get; private set; }

		public RectTransform u_ComTipsLockRectTransform { get; private set; }

		public TextMeshProUGUI u_ComLogicTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComUnlockCTTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_DescTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_AgainstWinDescTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_AgainstWinTitleTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTitleTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_TipsTitleTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_LogicHintTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_DetailTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_ConditionTextMeshProUGUI { get; private set; }

		public item_FeatureIcon u_UIItem_FeatureIcon { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_FeatureBase)(this)).u_ComItem_FeatureUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComItem_FeatureUIStateBinder")));
			((Item_FeatureBase)(this)).u_ComItem_FeatureAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComItem_FeatureAnimator")));
			((Item_FeatureBase)(this)).u_ComNodeYIUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComNodeYIUIButton")));
			((Item_FeatureBase)(this)).u_ComChipBoxLogic_green_EffectRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComChipBoxLogic_green_EffectRectTransform")));
			((Item_FeatureBase)(this)).u_ComChipBoxLogic_yellow_EffectRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComChipBoxLogic_yellow_EffectRectTransform")));
			((Item_FeatureBase)(this)).u_ComChipBoxLogic_red_EffectRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComChipBoxLogic_red_EffectRectTransform")));
			((Item_FeatureBase)(this)).u_ComChipBoxLogic_blue_EffectRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComChipBoxLogic_blue_EffectRectTransform")));
			((Item_FeatureBase)(this)).u_ComChipBoxLogic_white_EffectRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComChipBoxLogic_white_EffectRectTransform")));
			((Item_FeatureBase)(this)).u_ComRight_UnlockRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComRight_UnlockRectTransform")));
			((Item_FeatureBase)(this)).u_ComValueRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComValueRectTransform")));
			((Item_FeatureBase)(this)).u_ComTxt_CostValueTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_CostValueTextMeshProUGUI")));
			((Item_FeatureBase)(this)).u_ComBtn_SwitchYIUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_SwitchYIUIButton")));
			((Item_FeatureBase)(this)).u_ComBtn_SwitchUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComBtn_SwitchUIStateBinder")));
			((Item_FeatureBase)(this)).u_ComActivatedRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComActivatedRectTransform")));
			((Item_FeatureBase)(this)).u_ComBg_LockedRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBg_LockedRectTransform")));
			((Item_FeatureBase)(this)).u_ComBtn_RightLockedYIUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_RightLockedYIUIButton")));
			((Item_FeatureBase)(this)).u_ComTipsRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTipsRectTransform")));
			((Item_FeatureBase)(this)).u_ComTipsLockRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTipsLockRectTransform")));
			((Item_FeatureBase)(this)).u_ComLogicTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComLogicTextMeshProUGUI")));
			((Item_FeatureBase)(this)).u_ComUnlockCTTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComUnlockCTTextMeshProUGUI")));
			((Item_FeatureBase)(this)).u_ComTxt_DescTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_DescTextMeshProUGUI")));
			((Item_FeatureBase)(this)).u_ComTxt_AgainstWinDescTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_AgainstWinDescTextMeshProUGUI")));
			((Item_FeatureBase)(this)).u_ComTxt_AgainstWinTitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_AgainstWinTitleTextMeshProUGUI")));
			((Item_FeatureBase)(this)).u_ComTitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTitleTextMeshProUGUI")));
			((Item_FeatureBase)(this)).u_ComTxt_TipsTitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TipsTitleTextMeshProUGUI")));
			((Item_FeatureBase)(this)).u_ComTxt_LogicHintTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_LogicHintTextMeshProUGUI")));
			((Item_FeatureBase)(this)).u_ComTxt_DetailTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_DetailTextMeshProUGUI")));
			((Item_FeatureBase)(this)).u_ComTxt_ConditionTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ConditionTextMeshProUGUI")));
			((Item_FeatureBase)(this)).u_UIItem_FeatureIcon = (item_FeatureIcon)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<item_FeatureIcon>((string)("item_FeatureIcon")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
