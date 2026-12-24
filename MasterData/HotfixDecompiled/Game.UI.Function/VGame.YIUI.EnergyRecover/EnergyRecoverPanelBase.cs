namespace VGame.YIUI.EnergyRecover
{
	public abstract class EnergyRecoverPanelBase : BasePanel
	{
		public const string PkgName = "EnergyRecover";

		public const string ResName = "EnergyRecoverPanel";

		public const string ResLoadPath = "VGameUI/EnergyRecover/Prefabs/EnergyRecoverPanel.prefab";

		public static string Item_PropAwardItem = "VGameUI/EnergyRecover/Prefabs/DependentRes/Item_PropAwardItem.prefab";

		public static string Btn_Common_MidPath = "VGameUI/Common/Prefabs/Item/Btn_Common_Mid.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)2;

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)(0);

		protected override float CachePanelTime => -649406715;

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public RectTransform u_ComNode_TimerOverRectTransform { get; private set; }

		public RectTransform u_ComNode_TimerRecoverRectTransfrom { get; private set; }

		public TextMeshProUGUI u_ComTxt_Recover_NextTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_Recover_AllTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_NumTextMeshProUGUI { get; private set; }

		public YIUIMatchUIElementSlot u_ComSlot_ContentYIUIMatchUIElementSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_CancleYIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_ConfirmYIUIPrefabSlot { get; private set; }

		public Btn_Common_Mid u_UIBtn_Common_Mid_1 { get; private set; }

		public Btn_Common_Mid u_UIBtn_Common_Mid_2 { get; private set; }

		public List<Btn_Common_Mid> Btn_Common_MidList { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(Item_PropAwardItem);
			lstRes.Add(Btn_Common_MidPath);
		}

		protected sealed override void UIBind()
		{
			((EnergyRecoverPanelBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((EnergyRecoverPanelBase)(this)).u_ComNode_TimerOverRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNode_TimerOverRectTransform")));
			((EnergyRecoverPanelBase)(this)).u_ComNode_TimerRecoverRectTransfrom = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNode_TimerRecoverRectTransfrom")));
			((EnergyRecoverPanelBase)(this)).u_ComTxt_Recover_NextTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Recover_NextTextMeshProUGUI")));
			((EnergyRecoverPanelBase)(this)).u_ComTxt_Recover_AllTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Recover_AllTextMeshProUGUI")));
			((EnergyRecoverPanelBase)(this)).u_ComTxt_NumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NumTextMeshProUGUI")));
			((EnergyRecoverPanelBase)(this)).u_ComSlot_ContentYIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComSlot_ContentYIUIMatchUIElementSlot")));
			((EnergyRecoverPanelBase)(this)).u_ComSlot_CancleYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_CancleYIUIPrefabSlot")));
			((EnergyRecoverPanelBase)(this)).u_ComSlot_ConfirmYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_ConfirmYIUIPrefabSlot")));
			((EnergyRecoverPanelBase)(this)).u_UIBtn_Common_Mid_1 = (Btn_Common_Mid)(YIUIFactory.InstantiateResetToFullScreen<Btn_Common_Mid>((RectTransform)(((EnergyRecoverPanelBase)(this)).u_ComSlot_CancleYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIBtn_Common_Mid_1"), (UIBase)(((EnergyRecoverPanelBase)(this)).u_UIBtn_Common_Mid_1));
			((EnergyRecoverPanelBase)(this)).u_ComSlot_CancleYIUIPrefabSlot.rumTimeChildUIBase = ((EnergyRecoverPanelBase)(this)).u_UIBtn_Common_Mid_1;
			((UIBase)(((EnergyRecoverPanelBase)(this)).u_UIBtn_Common_Mid_1)).SetState((StateBindTreeNode)(((EnergyRecoverPanelBase)(this)).u_ComSlot_CancleYIUIPrefabSlot.StateBindTreeNode));
			((EnergyRecoverPanelBase)(this)).u_UIBtn_Common_Mid_2 = (Btn_Common_Mid)(YIUIFactory.InstantiateResetToFullScreen<Btn_Common_Mid>((RectTransform)(((EnergyRecoverPanelBase)(this)).u_ComSlot_ConfirmYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIBtn_Common_Mid_2"), (UIBase)(((EnergyRecoverPanelBase)(this)).u_UIBtn_Common_Mid_2));
			((EnergyRecoverPanelBase)(this)).u_ComSlot_ConfirmYIUIPrefabSlot.rumTimeChildUIBase = ((EnergyRecoverPanelBase)(this)).u_UIBtn_Common_Mid_2;
			((UIBase)(((EnergyRecoverPanelBase)(this)).u_UIBtn_Common_Mid_2)).SetState((StateBindTreeNode)(((EnergyRecoverPanelBase)(this)).u_ComSlot_ConfirmYIUIPrefabSlot.StateBindTreeNode));
			((EnergyRecoverPanelBase)(this)).Btn_Common_MidList = (List<Btn_Common_Mid>)(new List<Btn_Common_Mid>(2)
			{
				((EnergyRecoverPanelBase)(this)).u_UIBtn_Common_Mid_1,
				((EnergyRecoverPanelBase)(this)).u_UIBtn_Common_Mid_2
			});
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
