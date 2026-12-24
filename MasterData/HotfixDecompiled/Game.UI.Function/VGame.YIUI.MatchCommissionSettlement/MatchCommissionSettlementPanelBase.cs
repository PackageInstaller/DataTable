namespace VGame.YIUI.MatchCommissionSettlement
{
	public abstract class MatchCommissionSettlementPanelBase : BasePanel
	{
		public enum EViewChange
		{
			AssistUp,
			CommissionSettle
		}

		public const string PkgName = "MatchCommissionSettlement";

		public const string ResName = "MatchCommissionSettlementPanel";

		public const string ResLoadPath = "VGameUI/MatchCommissionSettlement/Prefabs/MatchCommissionSettlementPanel.prefab";

		public static string Item_Reward_Item = "VGameUI/MatchCommissionSettlement/Prefabs/DependentRes/Item_Reward_Item.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)(0);

		protected override float CachePanelTime => -649406715;

		public UIAnimationAdapter u_ComMatchCommissionSettlementPanelUIAnimationAdapter { get; private set; }

		public UIStateBinder u_ComViewChange { get; private set; }

		public RectTransform u_ComItemListRectTransform { get; private set; }

		public LayoutElement u_ComItemListLayoutElement { get; private set; }

		public RectTransform u_ComContentRectTransform { get; private set; }

		public YIUILoopScrollSlot u_ComContentYIUILoopScrollSlot { get; private set; }

		public RectTransform u_ComImg_LineRectTransform { get; private set; }

		public Item_Reward_AssistCard u_UIItem_Reward_AssistCard_1 { get; private set; }

		public Item_Reward_AssistCard u_UIItem_Reward_AssistCard_2 { get; private set; }

		public Btn_Common_Big u_UIBtn_Common_Big { get; private set; }

		public List<Item_Reward_AssistCard> Item_Reward_AssistCardList { get; private set; }

		public UIEventP0 u_EventClosePanel { get; private set; }

		protected UIEventHandleP0 u_EventClosePanelHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(Item_Reward_Item);
		}

		protected sealed override void UIBind()
		{
			((MatchCommissionSettlementPanelBase)(this)).u_ComMatchCommissionSettlementPanelUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComMatchCommissionSettlementPanelUIAnimationAdapter")));
			((MatchCommissionSettlementPanelBase)(this)).u_ComViewChange = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComViewChange")));
			((MatchCommissionSettlementPanelBase)(this)).u_ComItemListRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComItemListRectTransform")));
			((MatchCommissionSettlementPanelBase)(this)).u_ComItemListLayoutElement = (LayoutElement)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<LayoutElement>((string)("u_ComItemListLayoutElement")));
			((MatchCommissionSettlementPanelBase)(this)).u_ComContentRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComContentRectTransform")));
			((MatchCommissionSettlementPanelBase)(this)).u_ComContentYIUILoopScrollSlot = (YIUILoopScrollSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUILoopScrollSlot>((string)("u_ComContentYIUILoopScrollSlot")));
			((MatchCommissionSettlementPanelBase)(this)).u_ComImg_LineRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_LineRectTransform")));
			((MatchCommissionSettlementPanelBase)(this)).u_EventClosePanel = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClosePanel")));
			((MatchCommissionSettlementPanelBase)(this)).u_EventClosePanelHandle = (UIEventHandleP0)(((UIEventP0)(((MatchCommissionSettlementPanelBase)(this)).u_EventClosePanel)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClosePanelAction))));
			((MatchCommissionSettlementPanelBase)(this)).u_UIItem_Reward_AssistCard_1 = (Item_Reward_AssistCard)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Reward_AssistCard>((string)("Item_Reward_AssistCard_1")));
			((MatchCommissionSettlementPanelBase)(this)).u_UIItem_Reward_AssistCard_2 = (Item_Reward_AssistCard)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Reward_AssistCard>((string)("Item_Reward_AssistCard_2")));
			((MatchCommissionSettlementPanelBase)(this)).u_UIBtn_Common_Big = (Btn_Common_Big)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Common_Big>((string)("Btn_Common_Big")));
			((MatchCommissionSettlementPanelBase)(this)).Item_Reward_AssistCardList = (List<Item_Reward_AssistCard>)(new List<Item_Reward_AssistCard>(2)
			{
				((MatchCommissionSettlementPanelBase)(this)).u_UIItem_Reward_AssistCard_1,
				((MatchCommissionSettlementPanelBase)(this)).u_UIItem_Reward_AssistCard_2
			});
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((MatchCommissionSettlementPanelBase)(this)).u_EventClosePanel)).Remove((UIEventHandleP0)(((MatchCommissionSettlementPanelBase)(this)).u_EventClosePanelHandle));
		}

		protected virtual void OnEventClosePanelAction()
		{
		}

		public virtual void ApplyStateViewChange(EViewChange stateEnum)
		{
			((UIStateBinder)(((MatchCommissionSettlementPanelBase)(this)).u_ComViewChange)).ApplyState(((int)stateEnum));
		}
	}
}
