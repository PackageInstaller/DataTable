namespace VGame.YIUI.Common
{
	public abstract class Btn_Common_SmallBase : BaseComponent
	{
		public enum EType
		{
			Yellow,
			White,
			Gray,
			Black
		}

		public const string PkgName = "Common";

		public const string ResName = "Btn_Common_Small";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Btn_Common_Small.prefab";

		public TextMeshProUGUI u_ComTxt_BtnTextMeshProUGUI { get; private set; }

		public UIButton u_ComClickUIButton { get; private set; }

		public UIStateBinder u_ComType { get; private set; }

		protected sealed override void UIBind()
		{
			((Btn_Common_SmallBase)(this)).u_ComTxt_BtnTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_BtnTextMeshProUGUI")));
			((Btn_Common_SmallBase)(this)).u_ComClickUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComClickUIButton")));
			((Btn_Common_SmallBase)(this)).u_ComType = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComType")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateType(EType stateEnum)
		{
			((UIStateBinder)(((Btn_Common_SmallBase)(this)).u_ComType)).ApplyState(((int)stateEnum));
		}
	}
}
