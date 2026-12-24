namespace VGame.YIUI.ReceiveRewardTips
{
	public abstract class ReceiveRewardTipsPanelBase : BasePanel
	{
		public const string PkgName = "ReceiveRewardTips";

		public const string ResName = "ReceiveRewardTipsPanel";

		public const string ResLoadPath = "VGameUI/ReceiveRewardTips/Prefabs/ReceiveRewardTipsPanel.prefab";

		public static string ReceiveRewardTipsPanel_ItemMotion = "VGameUI/ReceiveRewardTips/Prefabs/DependentRes/ReceiveRewardTipsPanel_ItemMotion.prefab";

		public static string commonCircleDecoBgPath = "VGameUI/Common/Prefabs/commonCircleDecoBg.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)2;

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)(0);

		public override int Priority => ExprUtility.Multiply((-1691519837), (0));

		public override EUICategory Category => (EUICategory)ExprUtility.Xor((-2097817526), (-2097817525));

		protected override float CachePanelTime => -649406715;

		public UIAnimationAdapter u_ComReceiveRewardTipsPanelUIAnimationAdapter { get; private set; }

		public YIUIPrefabSlot u_ComSlot_BgYIUIPrefabSlot { get; private set; }

		public UIButton u_ComCloseBtnUIButton { get; private set; }

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect u_ComLoopScrollVerticalGroupLoopVerticalScrollRect { get; private set; }

		public Image u_ComLoopScrollVerticalGroupImage { get; private set; }

		public commonCircleDecoBg u_UICommonCircleDecoBg { get; private set; }

		public UIEventP0 u_EventBtn_Close { get; private set; }

		protected UIEventHandleP0 u_EventBtn_CloseHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(ReceiveRewardTipsPanel_ItemMotion);
			lstRes.Add(commonCircleDecoBgPath);
		}

		protected sealed override void UIBind()
		{
			((ReceiveRewardTipsPanelBase)(this)).u_ComReceiveRewardTipsPanelUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComReceiveRewardTipsPanelUIAnimationAdapter")));
			((ReceiveRewardTipsPanelBase)(this)).u_ComSlot_BgYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_BgYIUIPrefabSlot")));
			((ReceiveRewardTipsPanelBase)(this)).u_ComCloseBtnUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComCloseBtnUIButton")));
			((ReceiveRewardTipsPanelBase)(this)).u_ComTxt_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI")));
			((ReceiveRewardTipsPanelBase)(this)).u_ComLoopScrollVerticalGroupLoopVerticalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect>((string)("u_ComLoopScrollVerticalGroupLoopVerticalScrollRect")));
			((ReceiveRewardTipsPanelBase)(this)).u_ComLoopScrollVerticalGroupImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComLoopScrollVerticalGroupImage")));
			((ReceiveRewardTipsPanelBase)(this)).u_EventBtn_Close = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventBtn_Close")));
			((ReceiveRewardTipsPanelBase)(this)).u_EventBtn_CloseHandle = (UIEventHandleP0)(((UIEventP0)(((ReceiveRewardTipsPanelBase)(this)).u_EventBtn_Close)).Add((UIEventDelegate)(new UIEventDelegate(OnEventBtn_CloseAction))));
			((ReceiveRewardTipsPanelBase)(this)).u_UICommonCircleDecoBg = (commonCircleDecoBg)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<commonCircleDecoBg>((string)("commonCircleDecoBg")));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((ReceiveRewardTipsPanelBase)(this)).u_EventBtn_Close)).Remove((UIEventHandleP0)(((ReceiveRewardTipsPanelBase)(this)).u_EventBtn_CloseHandle));
		}

		protected virtual void OnEventBtn_CloseAction()
		{
		}
	}
}
