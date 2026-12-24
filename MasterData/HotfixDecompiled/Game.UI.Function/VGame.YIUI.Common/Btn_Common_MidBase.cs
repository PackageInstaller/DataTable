namespace VGame.YIUI.Common
{
	public abstract class Btn_Common_MidBase : BaseComponent
	{
		public enum Etype
		{
			State0_Yellow,
			State1_White,
			State2_Gray,
			State3_Black
		}

		public const string PkgName = "Common";

		public const string ResName = "Btn_Common_Mid";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Btn_Common_Mid.prefab";

		public UIStateBinder u_ComBtn_Common_MidUIStateBinder { get; private set; }

		public TextMeshProUGUI u_ComTxt_BtnTextMeshProUGUI { get; private set; }

		public UIButton u_ComClickUIButton { get; private set; }

		protected sealed override void UIBind()
		{
			((Btn_Common_MidBase)(this)).u_ComBtn_Common_MidUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComBtn_Common_MidUIStateBinder")));
			((Btn_Common_MidBase)(this)).u_ComTxt_BtnTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_BtnTextMeshProUGUI")));
			((Btn_Common_MidBase)(this)).u_ComClickUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComClickUIButton")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStatetype(Etype stateEnum)
		{
			((UIStateBinder)(((Btn_Common_MidBase)(this)).u_ComBtn_Common_MidUIStateBinder)).ApplyState(((int)stateEnum));
		}
	}
}
