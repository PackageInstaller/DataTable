namespace VGame.YIUI.CharacterUnlock
{
	public abstract class CharacterUnlockItemBase : BaseComponent
	{
		public enum EIsLock
		{
			UnLock,
			Lock
		}

		public enum ELight
		{
			Nomal,
			Light
		}

		public const string PkgName = "CharacterUnlock";

		public const string ResName = "CharacterUnlockItem";

		public const string ResLoadPath = "VGameUI/CharacterUnlock/Prefabs/DependentRes/CharacterUnlockItem.prefab";

		public UIStateBinder u_ComIsLock { get; private set; }

		public UIStateBinder u_ComLight { get; private set; }

		public UIAnimationAdapter u_ComCharacterUnlockItemUIAnimationAdapter { get; private set; }

		public RectTransform u_ComNewbieGuideRectRectTransform { get; private set; }

		public RectTransform u_ComLeftRectTransform { get; private set; }

		public UIAnimationAdapter u_ComLeftUIAnimationAdapter { get; private set; }

		public UIButton u_ComClickableUIButton { get; private set; }

		public RectTransform u_ComClickable_1RectTransform { get; private set; }

		public CanvasGroup u_ComSlected_GreenCanvasGroup { get; private set; }

		public RectTransform u_ComUnLockRectTransform { get; private set; }

		public RectTransform u_ComBg_WhiteRectTransform { get; private set; }

		public Image u_ComIconImage { get; private set; }

		public RectTransform u_ComLockRectTransform { get; private set; }

		public CanvasGroup u_ComLockCanvasGroup { get; private set; }

		public Image u_ComIconImage_3 { get; private set; }

		public Image u_ComImage_MaskImage { get; private set; }

		public UIAnimationAssistant u_ComImage_MaskUIAnimationAssistant { get; private set; }

		public RectTransform u_ComLine_unlockableRectTransform { get; private set; }

		public RectTransform u_ComLine_1disunlockableRectTransform { get; private set; }

		public Image u_ComLeftDetailImage { get; private set; }

		public UIButton u_ComDetailUIButton { get; private set; }

		public TextMeshProUGUI u_ComTxtNameTextMeshProUGUI { get; private set; }

		public RectTransform u_ComUnlockableRectTransform { get; private set; }

		public RectTransform u_ComDisunlockableRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxtNameTextMeshProUGUI_1 { get; private set; }

		public RectTransform u_ComLayoutCostRectTransform { get; private set; }

		public RectTransform u_ComCostRectTransform { get; private set; }

		public Image u_ComCostIconImage { get; private set; }

		public TextMeshProUGUI u_ComTxtNumTextMeshProUGUI { get; private set; }

		public RectTransform u_ComRightRectTransform { get; private set; }

		public UIButton u_ComClickableUIButton_1 { get; private set; }

		public RectTransform u_ComLockRectTransform_1 { get; private set; }

		public Image u_ComIconImage_2 { get; private set; }

		public TextMeshProUGUI u_ComTxtNameTextMeshProUGUI_2 { get; private set; }

		public RectTransform u_ComUnlockableRectTransform_1 { get; private set; }

		public RectTransform u_ComDisunlockableRectTransform_1 { get; private set; }

		public RectTransform u_ComUnLockRectTransform_1 { get; private set; }

		public Image u_ComIconImage_1 { get; private set; }

		public TextMeshProUGUI u_ComTxtNameTextMeshProUGUI_3 { get; private set; }

		public RectTransform u_ComLine_unlockableRectTransform_1 { get; private set; }

		public RectTransform u_ComLine_1disunlockableRectTransform_1 { get; private set; }

		public Image u_ComRightDetailImage { get; private set; }

		public UIButton u_ComDetailUIButton_1 { get; private set; }

		public RectTransform u_ComCostRectTransform_1 { get; private set; }

		public Image u_ComCostIconImage_1 { get; private set; }

		public TextMeshProUGUI u_ComTxtNumTextMeshProUGUI_1 { get; private set; }

		public UIEventP0 u_EventUnlock { get; private set; }

		protected UIEventHandleP0 u_EventUnlockHandle { get; private set; }

		public UIEventP0 u_EventDetail { get; private set; }

		protected UIEventHandleP0 u_EventDetailHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((CharacterUnlockItemBase)(this)).u_ComIsLock = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComIsLock")));
			((CharacterUnlockItemBase)(this)).u_ComLight = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComLight")));
			((CharacterUnlockItemBase)(this)).u_ComCharacterUnlockItemUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComCharacterUnlockItemUIAnimationAdapter")));
			((CharacterUnlockItemBase)(this)).u_ComNewbieGuideRectRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNewbieGuideRectRectTransform")));
			((CharacterUnlockItemBase)(this)).u_ComLeftRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComLeftRectTransform")));
			((CharacterUnlockItemBase)(this)).u_ComLeftUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComLeftUIAnimationAdapter")));
			UIAnimationAdapter[] array = new UIAnimationAdapter[1];
			array[0] = ((CharacterUnlockItemBase)(this)).u_ComLeftUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array));
			((CharacterUnlockItemBase)(this)).u_ComClickableUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComClickableUIButton")));
			((CharacterUnlockItemBase)(this)).u_ComClickable_1RectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComClickable_1RectTransform")));
			((CharacterUnlockItemBase)(this)).u_ComSlected_GreenCanvasGroup = (CanvasGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<CanvasGroup>((string)("u_ComSlected_GreenCanvasGroup")));
			((CharacterUnlockItemBase)(this)).u_ComUnLockRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComUnLockRectTransform")));
			((CharacterUnlockItemBase)(this)).u_ComBg_WhiteRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBg_WhiteRectTransform")));
			((CharacterUnlockItemBase)(this)).u_ComIconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComIconImage")));
			((CharacterUnlockItemBase)(this)).u_ComLockRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComLockRectTransform")));
			((CharacterUnlockItemBase)(this)).u_ComLockCanvasGroup = (CanvasGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<CanvasGroup>((string)("u_ComLockCanvasGroup")));
			((CharacterUnlockItemBase)(this)).u_ComIconImage_3 = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComIconImage_3")));
			((CharacterUnlockItemBase)(this)).u_ComImage_MaskImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImage_MaskImage")));
			((CharacterUnlockItemBase)(this)).u_ComImage_MaskUIAnimationAssistant = (UIAnimationAssistant)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAssistant>((string)("u_ComImage_MaskUIAnimationAssistant")));
			((CharacterUnlockItemBase)(this)).u_ComLine_unlockableRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComLine_unlockableRectTransform")));
			((CharacterUnlockItemBase)(this)).u_ComLine_1disunlockableRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComLine_1disunlockableRectTransform")));
			((CharacterUnlockItemBase)(this)).u_ComLeftDetailImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComLeftDetailImage")));
			((CharacterUnlockItemBase)(this)).u_ComDetailUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComDetailUIButton")));
			((CharacterUnlockItemBase)(this)).u_ComTxtNameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxtNameTextMeshProUGUI")));
			((CharacterUnlockItemBase)(this)).u_ComUnlockableRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComUnlockableRectTransform")));
			((CharacterUnlockItemBase)(this)).u_ComDisunlockableRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComDisunlockableRectTransform")));
			((CharacterUnlockItemBase)(this)).u_ComTxtNameTextMeshProUGUI_1 = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxtNameTextMeshProUGUI_1")));
			((CharacterUnlockItemBase)(this)).u_ComLayoutCostRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComLayoutCostRectTransform")));
			((CharacterUnlockItemBase)(this)).u_ComCostRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComCostRectTransform")));
			((CharacterUnlockItemBase)(this)).u_ComCostIconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComCostIconImage")));
			((CharacterUnlockItemBase)(this)).u_ComTxtNumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxtNumTextMeshProUGUI")));
			((CharacterUnlockItemBase)(this)).u_ComRightRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComRightRectTransform")));
			((CharacterUnlockItemBase)(this)).u_ComClickableUIButton_1 = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComClickableUIButton_1")));
			((CharacterUnlockItemBase)(this)).u_ComLockRectTransform_1 = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComLockRectTransform_1")));
			((CharacterUnlockItemBase)(this)).u_ComIconImage_2 = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComIconImage_2")));
			((CharacterUnlockItemBase)(this)).u_ComTxtNameTextMeshProUGUI_2 = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxtNameTextMeshProUGUI_2")));
			((CharacterUnlockItemBase)(this)).u_ComUnlockableRectTransform_1 = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComUnlockableRectTransform_1")));
			((CharacterUnlockItemBase)(this)).u_ComDisunlockableRectTransform_1 = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComDisunlockableRectTransform_1")));
			((CharacterUnlockItemBase)(this)).u_ComUnLockRectTransform_1 = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComUnLockRectTransform_1")));
			((CharacterUnlockItemBase)(this)).u_ComIconImage_1 = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComIconImage_1")));
			((CharacterUnlockItemBase)(this)).u_ComTxtNameTextMeshProUGUI_3 = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxtNameTextMeshProUGUI_3")));
			((CharacterUnlockItemBase)(this)).u_ComLine_unlockableRectTransform_1 = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComLine_unlockableRectTransform_1")));
			((CharacterUnlockItemBase)(this)).u_ComLine_1disunlockableRectTransform_1 = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComLine_1disunlockableRectTransform_1")));
			((CharacterUnlockItemBase)(this)).u_ComRightDetailImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComRightDetailImage")));
			((CharacterUnlockItemBase)(this)).u_ComDetailUIButton_1 = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComDetailUIButton_1")));
			((CharacterUnlockItemBase)(this)).u_ComCostRectTransform_1 = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComCostRectTransform_1")));
			((CharacterUnlockItemBase)(this)).u_ComCostIconImage_1 = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComCostIconImage_1")));
			((CharacterUnlockItemBase)(this)).u_ComTxtNumTextMeshProUGUI_1 = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxtNumTextMeshProUGUI_1")));
			((CharacterUnlockItemBase)(this)).u_EventUnlock = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventUnlock")));
			((CharacterUnlockItemBase)(this)).u_EventUnlockHandle = (UIEventHandleP0)(((UIEventP0)(((CharacterUnlockItemBase)(this)).u_EventUnlock)).Add((UIEventDelegate)(new UIEventDelegate(OnEventUnlockAction))));
			((CharacterUnlockItemBase)(this)).u_EventDetail = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventDetail")));
			((CharacterUnlockItemBase)(this)).u_EventDetailHandle = (UIEventHandleP0)(((UIEventP0)(((CharacterUnlockItemBase)(this)).u_EventDetail)).Add((UIEventDelegate)(new UIEventDelegate(OnEventDetailAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((CharacterUnlockItemBase)(this)).u_EventUnlock)).Remove((UIEventHandleP0)(((CharacterUnlockItemBase)(this)).u_EventUnlockHandle));
			((UIEventP0)(((CharacterUnlockItemBase)(this)).u_EventDetail)).Remove((UIEventHandleP0)(((CharacterUnlockItemBase)(this)).u_EventDetailHandle));
		}

		protected virtual void OnEventUnlockAction()
		{
		}

		protected virtual void OnEventDetailAction()
		{
		}

		public virtual void ApplyStateIsLock(EIsLock stateEnum)
		{
			((UIStateBinder)(((CharacterUnlockItemBase)(this)).u_ComIsLock)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateLight(ELight stateEnum)
		{
			((UIStateBinder)(((CharacterUnlockItemBase)(this)).u_ComLight)).ApplyState(((int)stateEnum));
		}
	}
}
