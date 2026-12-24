namespace VGame.YIUI.CharacterCreatTeam
{
	public abstract class SwitchTeamPopupBase : BaseComponent
	{
		public const string PkgName = "CharacterCreatTeam";

		public const string ResName = "SwitchTeamPopup";

		public const string ResLoadPath = "VGameUI/CharacterCreatTeam/Prefabs/SwitchTeamPopup.prefab";

		public UIAnimationAdapter u_ComSwitchTeamPopupUIAnimationAdapter { get; private set; }

		public UIButton u_ComBtn_HelpUIButton { get; private set; }

		public Btn_Common_Small u_UIBtn_Cancel { get; private set; }

		public Btn_Common_Small u_UIBtn_Confitm { get; private set; }

		public SwitchTeamView u_UISwitchTeamView { get; private set; }

		public List<Btn_Common_Small> Btn_Common_SmallList { get; private set; }

		public UIEventP0 u_EventBtnCancel { get; private set; }

		protected UIEventHandleP0 u_EventBtnCancelHandle { get; private set; }

		public UIEventP0 u_EventBtnConfirm { get; private set; }

		protected UIEventHandleP0 u_EventBtnConfirmHandle { get; private set; }

		public UIEventP0 u_EventBtnHelp { get; private set; }

		protected UIEventHandleP0 u_EventBtnHelpHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((SwitchTeamPopupBase)(this)).u_ComSwitchTeamPopupUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComSwitchTeamPopupUIAnimationAdapter")));
			((SwitchTeamPopupBase)(this)).u_ComBtn_HelpUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_HelpUIButton")));
			((SwitchTeamPopupBase)(this)).u_EventBtnCancel = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventBtnCancel")));
			((SwitchTeamPopupBase)(this)).u_EventBtnCancelHandle = (UIEventHandleP0)(((UIEventP0)(((SwitchTeamPopupBase)(this)).u_EventBtnCancel)).Add((UIEventDelegate)(new UIEventDelegate(OnEventBtnCancelAction))));
			((SwitchTeamPopupBase)(this)).u_EventBtnConfirm = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventBtnConfirm")));
			((SwitchTeamPopupBase)(this)).u_EventBtnConfirmHandle = (UIEventHandleP0)(((UIEventP0)(((SwitchTeamPopupBase)(this)).u_EventBtnConfirm)).Add((UIEventDelegate)(new UIEventDelegate(OnEventBtnConfirmAction))));
			((SwitchTeamPopupBase)(this)).u_EventBtnHelp = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventBtnHelp")));
			((SwitchTeamPopupBase)(this)).u_EventBtnHelpHandle = (UIEventHandleP0)(((UIEventP0)(((SwitchTeamPopupBase)(this)).u_EventBtnHelp)).Add((UIEventDelegate)(new UIEventDelegate(OnEventBtnHelpAction))));
			((SwitchTeamPopupBase)(this)).u_UIBtn_Cancel = (Btn_Common_Small)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Common_Small>((string)("Btn_Cancel")));
			((SwitchTeamPopupBase)(this)).u_UIBtn_Confitm = (Btn_Common_Small)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Common_Small>((string)("Btn_Confitm")));
			((SwitchTeamPopupBase)(this)).u_UISwitchTeamView = (SwitchTeamView)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<SwitchTeamView>((string)("SwitchTeamView")));
			((SwitchTeamPopupBase)(this)).Btn_Common_SmallList = (List<Btn_Common_Small>)(new List<Btn_Common_Small>(2)
			{
				((SwitchTeamPopupBase)(this)).u_UIBtn_Cancel,
				((SwitchTeamPopupBase)(this)).u_UIBtn_Confitm
			});
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((SwitchTeamPopupBase)(this)).u_EventBtnCancel)).Remove((UIEventHandleP0)(((SwitchTeamPopupBase)(this)).u_EventBtnCancelHandle));
			((UIEventP0)(((SwitchTeamPopupBase)(this)).u_EventBtnConfirm)).Remove((UIEventHandleP0)(((SwitchTeamPopupBase)(this)).u_EventBtnConfirmHandle));
			((UIEventP0)(((SwitchTeamPopupBase)(this)).u_EventBtnHelp)).Remove((UIEventHandleP0)(((SwitchTeamPopupBase)(this)).u_EventBtnHelpHandle));
		}

		protected virtual void OnEventBtnCancelAction()
		{
		}

		protected virtual void OnEventBtnConfirmAction()
		{
		}

		protected virtual void OnEventBtnHelpAction()
		{
		}
	}
}
