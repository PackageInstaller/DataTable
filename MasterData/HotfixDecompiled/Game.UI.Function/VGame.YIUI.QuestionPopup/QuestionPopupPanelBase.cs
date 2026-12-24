namespace VGame.YIUI.QuestionPopup
{
	public abstract class QuestionPopupPanelBase : BasePanel
	{
		public enum EActivityStyle
		{
			Challenge,
			VtuberBless
		}

		public const string PkgName = "QuestionPopup";

		public const string ResName = "QuestionPopupPanel";

		public const string ResLoadPath = "VGameUI/QuestionPopup/Prefabs/QuestionPopupPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelLayer Layer => (EPanelLayer)2;

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)(1);

		protected override float CachePanelTime => -649406715;

		public UIStateBinder u_ComActivityStyle { get; private set; }

		public Image u_ComImg_QuestionImage { get; private set; }

		public UIButton u_ComBtn_CloseUIButton { get; private set; }

		public UIButton u_ComBtn_QuestionUIButton { get; private set; }

		public Image u_ComBg_yellowImage { get; private set; }

		public UIEventP0 u_EventClose { get; private set; }

		protected UIEventHandleP0 u_EventCloseHandle { get; private set; }

		public UIEventP0 u_EventLmgBtn { get; private set; }

		protected UIEventHandleP0 u_EventLmgBtnHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
		}

		protected sealed override void UIBind()
		{
			((QuestionPopupPanelBase)(this)).u_ComActivityStyle = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComActivityStyle")));
			((QuestionPopupPanelBase)(this)).u_ComImg_QuestionImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_QuestionImage")));
			((QuestionPopupPanelBase)(this)).u_ComBtn_CloseUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_CloseUIButton")));
			((QuestionPopupPanelBase)(this)).u_ComBtn_QuestionUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_QuestionUIButton")));
			((QuestionPopupPanelBase)(this)).u_ComBg_yellowImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComBg_yellowImage")));
			((QuestionPopupPanelBase)(this)).u_EventClose = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClose")));
			((QuestionPopupPanelBase)(this)).u_EventCloseHandle = (UIEventHandleP0)(((UIEventP0)(((QuestionPopupPanelBase)(this)).u_EventClose)).Add((UIEventDelegate)(new UIEventDelegate(OnEventCloseAction))));
			((QuestionPopupPanelBase)(this)).u_EventLmgBtn = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventLmgBtn")));
			((QuestionPopupPanelBase)(this)).u_EventLmgBtnHandle = (UIEventHandleP0)(((UIEventP0)(((QuestionPopupPanelBase)(this)).u_EventLmgBtn)).Add((UIEventDelegate)(new UIEventDelegate(OnEventLmgBtnAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((QuestionPopupPanelBase)(this)).u_EventClose)).Remove((UIEventHandleP0)(((QuestionPopupPanelBase)(this)).u_EventCloseHandle));
			((UIEventP0)(((QuestionPopupPanelBase)(this)).u_EventLmgBtn)).Remove((UIEventHandleP0)(((QuestionPopupPanelBase)(this)).u_EventLmgBtnHandle));
		}

		protected virtual void OnEventCloseAction()
		{
		}

		protected virtual void OnEventLmgBtnAction()
		{
		}

		public virtual void ApplyStateActivityStyle(EActivityStyle stateEnum)
		{
			((UIStateBinder)(((QuestionPopupPanelBase)(this)).u_ComActivityStyle)).ApplyState(((int)stateEnum));
		}
	}
}
