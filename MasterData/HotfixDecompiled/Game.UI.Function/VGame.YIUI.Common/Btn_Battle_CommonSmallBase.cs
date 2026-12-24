namespace VGame.YIUI.Common
{
	public abstract class Btn_Battle_CommonSmallBase : BaseComponent
	{
		public enum Etype
		{
			Green,
			White,
			Grey,
			Black
		}

		public const string PkgName = "Common";

		public const string ResName = "Btn_Battle_CommonSmall";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Battle/Btn_Battle_CommonSmall.prefab";

		public UIStateBinder u_ComBtn_Battle_CommonSmallUIStateBinder { get; private set; }

		public UIButton u_ComClickUIButton { get; private set; }

		public TextMeshProUGUI u_ComTxtTextMeshProUGUI { get; private set; }

		protected sealed override void UIBind()
		{
			((Btn_Battle_CommonSmallBase)(this)).u_ComBtn_Battle_CommonSmallUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComBtn_Battle_CommonSmallUIStateBinder")));
			((Btn_Battle_CommonSmallBase)(this)).u_ComClickUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComClickUIButton")));
			((Btn_Battle_CommonSmallBase)(this)).u_ComTxtTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxtTextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStatetype(Etype stateEnum)
		{
			((UIStateBinder)(((Btn_Battle_CommonSmallBase)(this)).u_ComBtn_Battle_CommonSmallUIStateBinder)).ApplyState(((int)stateEnum));
		}
	}
}
