namespace VGame.YIUI.OutBattlePopup
{
	public abstract class OutBattlePopupPanelBase : BasePanel
	{
		public const string PkgName = "OutBattlePopup";

		public const string ResName = "OutBattlePopupPanel";

		public const string ResLoadPath = "VGameUI/OutBattlePopup/Prefabs/OutBattlePopupPanel.prefab";

		public static string Btn_Common_PopupPath = "VGameUI/Common/Prefabs/Item/Btn_Common_Popup.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)2;

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)ExprUtility.Multiply((-1691519837), (0));

		public override int Priority => 999;

		public override EUICategory Category => (EUICategory)ExprUtility.Xor((-2097817526), (-2097817525));

		protected override float CachePanelTime => 1913848805;

		public TextMeshProUGUI u_ComTxt_TipsTextMeshProUGUI { get; private set; }

		public Image u_ComBlackBgImage { get; private set; }

		public VGame.YIUI.Common.CommonPopup u_UICommonPopup { get; private set; }

		public UIEventP0 u_EventOnClickBg { get; private set; }

		protected UIEventHandleP0 u_EventOnClickBgHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(Btn_Common_PopupPath);
		}

		protected sealed override void UIBind()
		{
			((OutBattlePopupPanelBase)(this)).u_ComTxt_TipsTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TipsTextMeshProUGUI")));
			((OutBattlePopupPanelBase)(this)).u_ComBlackBgImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComBlackBgImage")));
			((OutBattlePopupPanelBase)(this)).u_EventOnClickBg = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventOnClickBg")));
			((OutBattlePopupPanelBase)(this)).u_EventOnClickBgHandle = (UIEventHandleP0)(((UIEventP0)(((OutBattlePopupPanelBase)(this)).u_EventOnClickBg)).Add((UIEventDelegate)(new UIEventDelegate(OnEventOnClickBgAction))));
			((OutBattlePopupPanelBase)(this)).u_UICommonPopup = (CommonPopup)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<CommonPopup>((string)("CommonPopup")));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((OutBattlePopupPanelBase)(this)).u_EventOnClickBg)).Remove((UIEventHandleP0)(((OutBattlePopupPanelBase)(this)).u_EventOnClickBgHandle));
		}

		protected virtual void OnEventOnClickBgAction()
		{
		}
	}
}
