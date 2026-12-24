namespace VGame.YIUI.ContentPopupStyle1
{
	public abstract class ContentPopupStyle1PanelBase : BasePanel
	{
		public const string PkgName = "ContentPopupStyle1";

		public const string ResName = "ContentPopupStyle1Panel";

		public const string ResLoadPath = "VGameUI/ContentPopupStyle1/Prefabs/ContentPopupStyle1Panel.prefab";

		public static string Btn_Common_MidPath = "VGameUI/Common/Prefabs/Item/Btn_Common_Mid.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelLayer Layer => (EPanelLayer)2;

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)(1);

		protected override float CachePanelTime => -649406715;

		public YIUIPrefabSlot u_ComSlot_Btn_2YIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_Btn_1YIUIPrefabSlot { get; private set; }

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI { get; private set; }

		public RectTransform u_ComContentRectTransform { get; private set; }

		public UIButton u_ComBtn_CloseUIButton { get; private set; }

		public Btn_Common_Mid u_UIBtn_Common_Mid_1 { get; private set; }

		public Btn_Common_Mid u_UIBtn_Common_Mid_2 { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(Btn_Common_MidPath);
		}

		protected sealed override void UIBind()
		{
			((ContentPopupStyle1PanelBase)(this)).u_ComSlot_Btn_2YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_Btn_2YIUIPrefabSlot")));
			((ContentPopupStyle1PanelBase)(this)).u_ComSlot_Btn_1YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_Btn_1YIUIPrefabSlot")));
			((ContentPopupStyle1PanelBase)(this)).u_ComTxt_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI")));
			((ContentPopupStyle1PanelBase)(this)).u_ComContentRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComContentRectTransform")));
			((ContentPopupStyle1PanelBase)(this)).u_ComBtn_CloseUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_CloseUIButton")));
			((ContentPopupStyle1PanelBase)(this)).u_UIBtn_Common_Mid_1 = (Btn_Common_Mid)(YIUIFactory.InstantiateResetToFullScreen<Btn_Common_Mid>((RectTransform)(((ContentPopupStyle1PanelBase)(this)).u_ComSlot_Btn_2YIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIBtn_Common_Mid_1"), (UIBase)(((ContentPopupStyle1PanelBase)(this)).u_UIBtn_Common_Mid_1));
			((ContentPopupStyle1PanelBase)(this)).u_ComSlot_Btn_2YIUIPrefabSlot.rumTimeChildUIBase = ((ContentPopupStyle1PanelBase)(this)).u_UIBtn_Common_Mid_1;
			((UIBase)(((ContentPopupStyle1PanelBase)(this)).u_UIBtn_Common_Mid_1)).SetState((StateBindTreeNode)(((ContentPopupStyle1PanelBase)(this)).u_ComSlot_Btn_2YIUIPrefabSlot.StateBindTreeNode));
			((ContentPopupStyle1PanelBase)(this)).u_UIBtn_Common_Mid_2 = (Btn_Common_Mid)(YIUIFactory.InstantiateResetToFullScreen<Btn_Common_Mid>((RectTransform)(((ContentPopupStyle1PanelBase)(this)).u_ComSlot_Btn_1YIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIBtn_Common_Mid_2"), (UIBase)(((ContentPopupStyle1PanelBase)(this)).u_UIBtn_Common_Mid_2));
			((ContentPopupStyle1PanelBase)(this)).u_ComSlot_Btn_1YIUIPrefabSlot.rumTimeChildUIBase = ((ContentPopupStyle1PanelBase)(this)).u_UIBtn_Common_Mid_2;
			((UIBase)(((ContentPopupStyle1PanelBase)(this)).u_UIBtn_Common_Mid_2)).SetState((StateBindTreeNode)(((ContentPopupStyle1PanelBase)(this)).u_ComSlot_Btn_1YIUIPrefabSlot.StateBindTreeNode));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
