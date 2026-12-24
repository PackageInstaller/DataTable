namespace VGame.YIUI.Popup_TeamSelection
{
	public abstract class Popup_TeamSelectionPanelBase : BasePanel
	{
		public const string PkgName = "Popup_TeamSelection";

		public const string ResName = "Popup_TeamSelectionPanel";

		public const string ResLoadPath = "VGameUI/Popup_TeamSelection/Prefabs/Popup_TeamSelectionPanel.prefab";

		public static string Btn_Battle_CommonSmallPath = "VGameUI/Common/Prefabs/Battle/Btn_Battle_CommonSmall.prefab";

		public static string Btn_Battle_CommonBigPath = "VGameUI/Common/Prefabs/Battle/Btn_Battle_CommonBig.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)2;

		public override EPanelOption PanelOption => (EPanelOption)ExprUtility.Add((2018297415), (-2018297411));

		public override EPanelStackOption StackOption => (EPanelStackOption)(0);

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)(0);

		protected override float CachePanelTime => -649406715;

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public UIButton u_ComBtn_CloseUIButton { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect u_ComLoopScrollVerticalLoopVerticalScrollRect { get; private set; }

		public YIUIPrefabSlot u_ComGameObjectYIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComGameObject_1YIUIPrefabSlot { get; private set; }

		public Btn_Battle_CommonSmall u_UIBtn_Battle_CommonSmall { get; private set; }

		public Btn_Battle_CommonBig u_UIBtn_Battle_CommonBig { get; private set; }

		public UIEventP0 u_EventClickClose { get; private set; }

		protected UIEventHandleP0 u_EventClickCloseHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(Btn_Battle_CommonSmallPath);
			lstRes.Add(Btn_Battle_CommonBigPath);
		}

		protected sealed override void UIBind()
		{
			((Popup_TeamSelectionPanelBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((Popup_TeamSelectionPanelBase)(this)).u_ComBtn_CloseUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_CloseUIButton")));
			((Popup_TeamSelectionPanelBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect>((string)("u_ComLoopScrollVerticalLoopVerticalScrollRect")));
			((Popup_TeamSelectionPanelBase)(this)).u_ComGameObjectYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComGameObjectYIUIPrefabSlot")));
			((Popup_TeamSelectionPanelBase)(this)).u_ComGameObject_1YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComGameObject_1YIUIPrefabSlot")));
			((Popup_TeamSelectionPanelBase)(this)).u_EventClickClose = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickClose")));
			((Popup_TeamSelectionPanelBase)(this)).u_EventClickCloseHandle = (UIEventHandleP0)(((UIEventP0)(((Popup_TeamSelectionPanelBase)(this)).u_EventClickClose)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickCloseAction))));
			((Popup_TeamSelectionPanelBase)(this)).u_UIBtn_Battle_CommonSmall = (Btn_Battle_CommonSmall)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Battle_CommonSmall>((string)("Btn_Battle_CommonSmall")));
			((Popup_TeamSelectionPanelBase)(this)).u_UIBtn_Battle_CommonBig = (Btn_Battle_CommonBig)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Battle_CommonBig>((string)("Btn_Battle_CommonBig")));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Popup_TeamSelectionPanelBase)(this)).u_EventClickClose)).Remove((UIEventHandleP0)(((Popup_TeamSelectionPanelBase)(this)).u_EventClickCloseHandle));
		}

		protected virtual void OnEventClickCloseAction()
		{
		}
	}
}
