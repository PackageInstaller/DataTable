namespace VGame.YIUI.Common
{
	public abstract class Btn_BigBase : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "Btn_Big";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Btn_Big.prefab";

		public UIButton u_ComBtn_BigButton { get; private set; }

		public Image u_ComNomal_GreenImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_BuyTextTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_btnTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_btnTextMeshProUGUI_1 { get; private set; }

		public TextMeshProUGUI u_ComTxt_btnTextMeshProUGUI_2 { get; private set; }

		public TextMeshProUGUI u_ComTxt_btnTextMeshProUGUI_3 { get; private set; }

		public Animator u_ComBtn_BigAnimator { get; private set; }

		public UIStateBinder u_ComBtnStates { get; private set; }

		public UIStateBinder u_ComTextColor { get; private set; }

		protected sealed override void UIBind()
		{
			((Btn_BigBase)(this)).u_ComBtn_BigButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_BigButton")));
			((Btn_BigBase)(this)).u_ComNomal_GreenImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComNomal_GreenImage")));
			((Btn_BigBase)(this)).u_ComTxt_BuyTextTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_BuyTextTextMeshProUGUI")));
			((Btn_BigBase)(this)).u_ComTxt_btnTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_btnTextMeshProUGUI")));
			((Btn_BigBase)(this)).u_ComTxt_btnTextMeshProUGUI_1 = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_btnTextMeshProUGUI_1")));
			((Btn_BigBase)(this)).u_ComTxt_btnTextMeshProUGUI_2 = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_btnTextMeshProUGUI_2")));
			((Btn_BigBase)(this)).u_ComTxt_btnTextMeshProUGUI_3 = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_btnTextMeshProUGUI_3")));
			((Btn_BigBase)(this)).u_ComBtn_BigAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComBtn_BigAnimator")));
			((Btn_BigBase)(this)).u_ComBtnStates = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComBtnStates")));
			((Btn_BigBase)(this)).u_ComTextColor = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComTextColor")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
