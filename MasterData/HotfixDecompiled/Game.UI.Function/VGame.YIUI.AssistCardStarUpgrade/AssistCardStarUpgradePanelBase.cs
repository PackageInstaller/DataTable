namespace VGame.YIUI.AssistCardStarUpgrade
{
	public abstract class AssistCardStarUpgradePanelBase : BasePanel
	{
		public enum EUp
		{
			Lv,
			Star
		}

		public const string PkgName = "AssistCardStarUpgrade";

		public const string ResName = "AssistCardStarUpgradePanel";

		public const string ResLoadPath = "VGameUI/AssistCardStarUpgrade/Prefabs/AssistCardStarUpgradePanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)ExprUtility.Multiply((-1691519837), (0));

		protected override float CachePanelTime => -649406715;

		public override bool PanelUseNewTransition => (byte)(1) != 0;

		public override EPanelCoverType PanelCoverType => (EPanelCoverType)ExprUtility.Multiply((-1691519837), (0));

		public UIStateBinder u_ComUp { get; private set; }

		public UIAnimationAdapter u_ComCommonBgDeco_UpgradeUIAnimationAdapter { get; private set; }

		public RectTransform u_ComNode_SkillNumRectTransform { get; private set; }

		public UIButton u_ComBtn_CloseUIButton { get; private set; }

		public Btn_Common_Big u_UIBtn_Common_Big_1 { get; private set; }

		public Btn_Common_Big u_UIBtn_Common_Big_2 { get; private set; }

		public Btn_Common_Mid u_UIBtn_Common_Mid { get; private set; }

		public List<Btn_Common_Big> Btn_Common_BigList { get; private set; }

		public UIEventP0 u_EventBtnClose { get; private set; }

		protected UIEventHandleP0 u_EventBtnCloseHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
		}

		protected sealed override void UIBind()
		{
			((AssistCardStarUpgradePanelBase)(this)).u_ComUp = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComUp")));
			((AssistCardStarUpgradePanelBase)(this)).u_ComCommonBgDeco_UpgradeUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComCommonBgDeco_UpgradeUIAnimationAdapter")));
			UIAnimationAdapter[] array = new UIAnimationAdapter[1];
			array[0] = ((AssistCardStarUpgradePanelBase)(this)).u_ComCommonBgDeco_UpgradeUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array));
			((AssistCardStarUpgradePanelBase)(this)).u_ComNode_SkillNumRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNode_SkillNumRectTransform")));
			((AssistCardStarUpgradePanelBase)(this)).u_ComBtn_CloseUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_CloseUIButton")));
			((AssistCardStarUpgradePanelBase)(this)).u_EventBtnClose = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventBtnClose")));
			((AssistCardStarUpgradePanelBase)(this)).u_EventBtnCloseHandle = (UIEventHandleP0)(((UIEventP0)(((AssistCardStarUpgradePanelBase)(this)).u_EventBtnClose)).Add((UIEventDelegate)(new UIEventDelegate(OnEventBtnCloseAction))));
			((AssistCardStarUpgradePanelBase)(this)).u_UIBtn_Common_Big_1 = (Btn_Common_Big)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Common_Big>((string)("u_UIBtn_Common_Big_1")));
			((AssistCardStarUpgradePanelBase)(this)).u_UIBtn_Common_Big_2 = (Btn_Common_Big)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Common_Big>((string)("u_UIBtn_Common_Big_2")));
			((AssistCardStarUpgradePanelBase)(this)).u_UIBtn_Common_Mid = (Btn_Common_Mid)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Common_Mid>((string)("Btn_Common_Mid")));
			((AssistCardStarUpgradePanelBase)(this)).Btn_Common_BigList = (List<Btn_Common_Big>)(new List<Btn_Common_Big>(2)
			{
				((AssistCardStarUpgradePanelBase)(this)).u_UIBtn_Common_Big_1,
				((AssistCardStarUpgradePanelBase)(this)).u_UIBtn_Common_Big_2
			});
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((AssistCardStarUpgradePanelBase)(this)).u_EventBtnClose)).Remove((UIEventHandleP0)(((AssistCardStarUpgradePanelBase)(this)).u_EventBtnCloseHandle));
		}

		protected virtual void OnEventBtnCloseAction()
		{
		}

		public virtual void ApplyStateUp(EUp stateEnum)
		{
			((UIStateBinder)(((AssistCardStarUpgradePanelBase)(this)).u_ComUp)).ApplyState(((int)stateEnum));
		}
	}
}
