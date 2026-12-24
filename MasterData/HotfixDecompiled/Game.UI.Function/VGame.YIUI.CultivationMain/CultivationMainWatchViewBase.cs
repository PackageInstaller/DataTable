namespace VGame.YIUI.CultivationMain
{
	public abstract class CultivationMainWatchViewBase : BaseView
	{
		public const string PkgName = "CultivationMain";

		public const string ResName = "CultivationMainWatchView";

		public const string ResLoadPath = "VGameUI/CultivationMain/Prefabs/CultivationMainWatchView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EViewWindowType ViewWindowType => (EViewWindowType)(0);

		public override EViewStackOption StackOption => (EViewStackOption)2;

		public override EUICategory Category => (EUICategory)(0);

		public Animator u_ComCultivationMainWatchViewAnimator { get; private set; }

		public UICharacterOutlineBinder u_ComCharacterOutlineBinderUICharacterOutlineBinder { get; private set; }

		public RectTransform u_ComContainer_CharacterSelectRectTransform { get; private set; }

		public RectTransform u_ComLineRectTransform { get; private set; }

		public Btn_Common_Small u_UIBtn_RetunReady { get; private set; }

		public Btn_Common_Big u_UIBtn_ConfirmWatch { get; private set; }

		protected sealed override void UIBind()
		{
			((CultivationMainWatchViewBase)(this)).u_ComCultivationMainWatchViewAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComCultivationMainWatchViewAnimator")));
			((CultivationMainWatchViewBase)(this)).u_ComCharacterOutlineBinderUICharacterOutlineBinder = (UICharacterOutlineBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UICharacterOutlineBinder>((string)("u_ComCharacterOutlineBinderUICharacterOutlineBinder")));
			((CultivationMainWatchViewBase)(this)).u_ComContainer_CharacterSelectRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComContainer_CharacterSelectRectTransform")));
			((CultivationMainWatchViewBase)(this)).u_ComLineRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComLineRectTransform")));
			((CultivationMainWatchViewBase)(this)).u_UIBtn_RetunReady = (Btn_Common_Small)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Common_Small>((string)("Btn_RetunReady")));
			((CultivationMainWatchViewBase)(this)).u_UIBtn_ConfirmWatch = (Btn_Common_Big)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Common_Big>((string)("Btn_ConfirmWatch")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
