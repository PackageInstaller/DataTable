namespace VGame.YIUI.Common
{
	public abstract class Btn_Mid_1Base : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "Btn_Mid_1";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Btn_Mid_1.prefab";

		public UIButton u_ComBtn_Mid_1UIButton { get; private set; }

		public TextMeshProUGUI u_ComTxt_BtnTextMeshProUGUI { get; private set; }

		public UIStateBinder u_ComBtnColor { get; private set; }

		public UIStateBinder u_ComIconStyle { get; private set; }

		protected sealed override void UIBind()
		{
			((Btn_Mid_1Base)(this)).u_ComBtn_Mid_1UIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_Mid_1UIButton")));
			((Btn_Mid_1Base)(this)).u_ComTxt_BtnTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_BtnTextMeshProUGUI")));
			((Btn_Mid_1Base)(this)).u_ComBtnColor = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComBtnColor")));
			((Btn_Mid_1Base)(this)).u_ComIconStyle = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComIconStyle")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
