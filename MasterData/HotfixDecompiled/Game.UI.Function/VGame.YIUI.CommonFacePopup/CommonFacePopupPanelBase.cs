namespace VGame.YIUI.CommonFacePopup
{
	public abstract class CommonFacePopupPanelBase : BasePanel
	{
		public const string PkgName = "CommonFacePopup";

		public const string ResName = "CommonFacePopupPanel";

		public const string ResLoadPath = "VGameUI/CommonFacePopup/Prefabs/CommonFacePopupPanel.prefab";

		public static string Item_VtuberBless = "VGameUI/CommonFacePopup/Prefabs/DependentRes/Item_VtuberBless.prefab";

		public static string Item_VtuberChallenge = "VGameUI/CommonFacePopup/Prefabs/DependentRes/Item_VtuberChallenge.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)2;

		public override EPanelOption PanelOption => (EPanelOption)ExprUtility.Add((2018297415), (-2018297411));

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => ExprUtility.Multiply((-1691519837), (0));

		public override EUICategory Category => (EUICategory)(1);

		protected override float CachePanelTime => -649406715;

		public UIAnimationAdapter u_ComCommonFacePopupPanelUIAnimationAdapter { get; private set; }

		public UIAnimationAdapter u_ComItem_VtuberChallengeUIAnimationAdapter { get; private set; }

		public UIAnimationAdapter u_ComItem_VtuberBlessUIAnimationAdapter { get; private set; }

		public UIEventP0 u_EventClose { get; private set; }

		protected UIEventHandleP0 u_EventCloseHandle { get; private set; }

		public UIEventP0 u_EventLmgBtn { get; private set; }

		protected UIEventHandleP0 u_EventLmgBtnHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(Item_VtuberBless);
			lstRes.Add(Item_VtuberChallenge);
		}

		protected sealed override void UIBind()
		{
			((CommonFacePopupPanelBase)(this)).u_ComCommonFacePopupPanelUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComCommonFacePopupPanelUIAnimationAdapter")));
			((CommonFacePopupPanelBase)(this)).u_ComItem_VtuberChallengeUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_VtuberChallengeUIAnimationAdapter")));
			UIAnimationAdapter[] array = new UIAnimationAdapter[1];
			array[0] = ((CommonFacePopupPanelBase)(this)).u_ComItem_VtuberChallengeUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array));
			((CommonFacePopupPanelBase)(this)).u_ComItem_VtuberBlessUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_VtuberBlessUIAnimationAdapter")));
			UIAnimationAdapter[] array2 = new UIAnimationAdapter[1];
			array2[0] = ((CommonFacePopupPanelBase)(this)).u_ComItem_VtuberBlessUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array2));
			((CommonFacePopupPanelBase)(this)).u_EventClose = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClose")));
			((CommonFacePopupPanelBase)(this)).u_EventCloseHandle = (UIEventHandleP0)(((UIEventP0)(((CommonFacePopupPanelBase)(this)).u_EventClose)).Add((UIEventDelegate)(new UIEventDelegate(OnEventCloseAction))));
			((CommonFacePopupPanelBase)(this)).u_EventLmgBtn = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventLmgBtn")));
			((CommonFacePopupPanelBase)(this)).u_EventLmgBtnHandle = (UIEventHandleP0)(((UIEventP0)(((CommonFacePopupPanelBase)(this)).u_EventLmgBtn)).Add((UIEventDelegate)(new UIEventDelegate(OnEventLmgBtnAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((CommonFacePopupPanelBase)(this)).u_EventClose)).Remove((UIEventHandleP0)(((CommonFacePopupPanelBase)(this)).u_EventCloseHandle));
			((UIEventP0)(((CommonFacePopupPanelBase)(this)).u_EventLmgBtn)).Remove((UIEventHandleP0)(((CommonFacePopupPanelBase)(this)).u_EventLmgBtnHandle));
		}

		protected virtual void OnEventCloseAction()
		{
		}

		protected virtual void OnEventLmgBtnAction()
		{
		}
	}
}
