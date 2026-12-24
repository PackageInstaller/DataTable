namespace VGame.YIUI.Dialogue
{
	public abstract class ChoseButtonBase : BaseComponent
	{
		public const string PkgName = "Dialogue";

		public const string ResName = "ChoseButton";

		public const string ResLoadPath = "VGameUI/Dialogue/Prefabs/Item/ChoseButton.prefab";

		public PointerUpDownChangeColor u_ComChoseButtonPointerUpDownChangeColor { get; private set; }

		public PointerUpDownChangeColor u_ComChoseButtonPointerUpDownChangeColor_1 { get; private set; }

		public PointerUpDownActive u_ComChoseButtonPointerUpDownActive { get; private set; }

		public UIButton u_ComChoseButtonButton { get; private set; }

		public RectTransform u_ComBg_CountdownRectTransform { get; private set; }

		public RectTransform u_ComNomalRectTransform { get; private set; }

		public RectTransform u_ComReplaceCaptainRectTransform { get; private set; }

		public Image u_ComDownCountImage { get; private set; }

		public UIPolar u_ComDownCountUIPolar { get; private set; }

		public RectTransform u_ComBg_StoryRPRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTextTextMeshProUGUI { get; private set; }

		public RectTransform u_ComPoint_nomalRectTransform { get; private set; }

		public RectTransform u_ComPoint_SelectedRectTransform { get; private set; }

		public RectTransform u_ComIcon_ReplaceCaptainRectTransform { get; private set; }

		public RectTransform u_ComIcon_RepeatSelectedRectTransform { get; private set; }

		public RectTransform u_ComCannotSelectRectTransform { get; private set; }

		public RectTransform u_ComIcon_SelectedRewardRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_ReplaceCaptainTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_SelectedRewardTextMeshProUGUI { get; private set; }

		public UIAnimationAdapter u_ComLockUIAnimationAdapter { get; private set; }

		public TextMeshProUGUI u_ComTextTextMeshProUGUI_1 { get; private set; }

		public UIAnimationAdapter u_ComItem_CommonLockUIAnimationAdapter { get; private set; }

		protected sealed override void UIBind()
		{
			((ChoseButtonBase)(this)).u_ComChoseButtonPointerUpDownChangeColor = (PointerUpDownChangeColor)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<PointerUpDownChangeColor>((string)("u_ComChoseButtonPointerUpDownChangeColor")));
			((ChoseButtonBase)(this)).u_ComChoseButtonPointerUpDownChangeColor_1 = (PointerUpDownChangeColor)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<PointerUpDownChangeColor>((string)("u_ComChoseButtonPointerUpDownChangeColor_1")));
			((ChoseButtonBase)(this)).u_ComChoseButtonPointerUpDownActive = (PointerUpDownActive)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<PointerUpDownActive>((string)("u_ComChoseButtonPointerUpDownActive")));
			((ChoseButtonBase)(this)).u_ComChoseButtonButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComChoseButtonButton")));
			((ChoseButtonBase)(this)).u_ComBg_CountdownRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBg_CountdownRectTransform")));
			((ChoseButtonBase)(this)).u_ComNomalRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNomalRectTransform")));
			((ChoseButtonBase)(this)).u_ComReplaceCaptainRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComReplaceCaptainRectTransform")));
			((ChoseButtonBase)(this)).u_ComDownCountImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComDownCountImage")));
			((ChoseButtonBase)(this)).u_ComDownCountUIPolar = (UIPolar)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIPolar>((string)("u_ComDownCountUIPolar")));
			((ChoseButtonBase)(this)).u_ComBg_StoryRPRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBg_StoryRPRectTransform")));
			((ChoseButtonBase)(this)).u_ComTextTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTextTextMeshProUGUI")));
			((ChoseButtonBase)(this)).u_ComPoint_nomalRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPoint_nomalRectTransform")));
			((ChoseButtonBase)(this)).u_ComPoint_SelectedRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPoint_SelectedRectTransform")));
			((ChoseButtonBase)(this)).u_ComIcon_ReplaceCaptainRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComIcon_ReplaceCaptainRectTransform")));
			((ChoseButtonBase)(this)).u_ComIcon_RepeatSelectedRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComIcon_RepeatSelectedRectTransform")));
			((ChoseButtonBase)(this)).u_ComCannotSelectRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComCannotSelectRectTransform")));
			((ChoseButtonBase)(this)).u_ComIcon_SelectedRewardRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComIcon_SelectedRewardRectTransform")));
			((ChoseButtonBase)(this)).u_ComTxt_ReplaceCaptainTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ReplaceCaptainTextMeshProUGUI")));
			((ChoseButtonBase)(this)).u_ComTxt_SelectedRewardTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_SelectedRewardTextMeshProUGUI")));
			((ChoseButtonBase)(this)).u_ComLockUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComLockUIAnimationAdapter")));
			UIAnimationAdapter[] array = new UIAnimationAdapter[ExprUtility.Xor((-2097817526), (-2097817525))];
			array[0] = ((ChoseButtonBase)(this)).u_ComLockUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array));
			((ChoseButtonBase)(this)).u_ComTextTextMeshProUGUI_1 = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTextTextMeshProUGUI_1")));
			((ChoseButtonBase)(this)).u_ComItem_CommonLockUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_CommonLockUIAnimationAdapter")));
			UIAnimationAdapter[] array2 = new UIAnimationAdapter[1];
			array2[0] = ((ChoseButtonBase)(this)).u_ComItem_CommonLockUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array2));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
