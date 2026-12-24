namespace VGame.YIUI.BoardEditorPanel
{
	public abstract class Popup_BoardShopPanelBase : BasePanel
	{
		public const string PkgName = "BoardEditorPanel";

		public const string ResName = "Popup_BoardShopPanel";

		public const string ResLoadPath = "VGameUI/BoardEditorPanel/Prefabs/Popup_BoardShopPanel.prefab";

		public static string Btn_Battle_CommonBigPath = "VGameUI/Common/Prefabs/Battle/Btn_Battle_CommonBig.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelLayer Layer => (EPanelLayer)2;

		public override EPanelOption PanelOption => (EPanelOption)(0);

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => ExprUtility.Multiply((-1691519837), (0));

		public override EUICategory Category => (EUICategory)ExprUtility.Multiply((-1691519837), (0));

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public UIButton u_ComBtn_CloseUIButton { get; private set; }

		public RectTransform u_ComBuyRootRectTransform { get; private set; }

		public RectTransform u_ComRecycleRootRectTransform { get; private set; }

		public YIUIPrefabSlot u_ComSlot_FakeBtnYIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_SequenceYIUIPrefabSlot { get; private set; }

		public Btn_Battle_CommonBig u_UIBtn_Battle_CommonBig_1 { get; private set; }

		public Btn_Battle_CommonBig u_UIBtn_Battle_CommonBig_2 { get; private set; }

		public List<Btn_Battle_CommonBig> Btn_Battle_CommonBigList { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(Btn_Battle_CommonBigPath);
		}

		protected sealed override void UIBind()
		{
			((Popup_BoardShopPanelBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((Popup_BoardShopPanelBase)(this)).u_ComBtn_CloseUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_CloseUIButton")));
			((Popup_BoardShopPanelBase)(this)).u_ComBuyRootRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBuyRootRectTransform")));
			((Popup_BoardShopPanelBase)(this)).u_ComRecycleRootRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComRecycleRootRectTransform")));
			((Popup_BoardShopPanelBase)(this)).u_ComSlot_FakeBtnYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_FakeBtnYIUIPrefabSlot")));
			((Popup_BoardShopPanelBase)(this)).u_ComSlot_SequenceYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_SequenceYIUIPrefabSlot")));
			((Popup_BoardShopPanelBase)(this)).u_UIBtn_Battle_CommonBig_1 = (Btn_Battle_CommonBig)(YIUIFactory.InstantiateResetToFullScreen<Btn_Battle_CommonBig>((RectTransform)(((Popup_BoardShopPanelBase)(this)).u_ComSlot_FakeBtnYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIBtn_Battle_CommonBig_1"), (UIBase)(((Popup_BoardShopPanelBase)(this)).u_UIBtn_Battle_CommonBig_1));
			((Popup_BoardShopPanelBase)(this)).u_ComSlot_FakeBtnYIUIPrefabSlot.rumTimeChildUIBase = ((Popup_BoardShopPanelBase)(this)).u_UIBtn_Battle_CommonBig_1;
			((UIBase)(((Popup_BoardShopPanelBase)(this)).u_UIBtn_Battle_CommonBig_1)).SetState((StateBindTreeNode)(((Popup_BoardShopPanelBase)(this)).u_ComSlot_FakeBtnYIUIPrefabSlot.StateBindTreeNode));
			((Popup_BoardShopPanelBase)(this)).u_UIBtn_Battle_CommonBig_2 = (Btn_Battle_CommonBig)(YIUIFactory.InstantiateResetToFullScreen<Btn_Battle_CommonBig>((RectTransform)(((Popup_BoardShopPanelBase)(this)).u_ComSlot_SequenceYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIBtn_Battle_CommonBig_2"), (UIBase)(((Popup_BoardShopPanelBase)(this)).u_UIBtn_Battle_CommonBig_2));
			((Popup_BoardShopPanelBase)(this)).u_ComSlot_SequenceYIUIPrefabSlot.rumTimeChildUIBase = ((Popup_BoardShopPanelBase)(this)).u_UIBtn_Battle_CommonBig_2;
			((UIBase)(((Popup_BoardShopPanelBase)(this)).u_UIBtn_Battle_CommonBig_2)).SetState((StateBindTreeNode)(((Popup_BoardShopPanelBase)(this)).u_ComSlot_SequenceYIUIPrefabSlot.StateBindTreeNode));
			((Popup_BoardShopPanelBase)(this)).Btn_Battle_CommonBigList = (List<Btn_Battle_CommonBig>)(new List<Btn_Battle_CommonBig>(2)
			{
				((Popup_BoardShopPanelBase)(this)).u_UIBtn_Battle_CommonBig_1,
				((Popup_BoardShopPanelBase)(this)).u_UIBtn_Battle_CommonBig_2
			});
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
