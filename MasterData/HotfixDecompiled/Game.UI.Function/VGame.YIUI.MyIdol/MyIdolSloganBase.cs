namespace VGame.YIUI.MyIdol
{
	public abstract class MyIdolSloganBase : BaseComponent
	{
		public enum ESwitch
		{
			Normal,
			Selected
		}

		public const string PkgName = "MyIdol";

		public const string ResName = "MyIdolSlogan";

		public const string ResLoadPath = "VGameUI/MyIdol/Prefabs/Items/MyIdolSlogan.prefab";

		public UIStateBinder u_ComMyIdolSloganUIStateBinder { get; private set; }

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public TextMeshProUGUI u_ComTxt_SloganTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_SloganTextMeshProUGUI_1 { get; private set; }

		protected sealed override void UIBind()
		{
			((MyIdolSloganBase)(this)).u_ComMyIdolSloganUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComMyIdolSloganUIStateBinder")));
			((MyIdolSloganBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((MyIdolSloganBase)(this)).u_ComTxt_SloganTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_SloganTextMeshProUGUI")));
			((MyIdolSloganBase)(this)).u_ComTxt_SloganTextMeshProUGUI_1 = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_SloganTextMeshProUGUI_1")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateSwitch(ESwitch stateEnum)
		{
			((UIStateBinder)(((MyIdolSloganBase)(this)).u_ComMyIdolSloganUIStateBinder)).ApplyState(((int)stateEnum));
		}
	}
}
