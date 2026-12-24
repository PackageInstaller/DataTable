namespace VGame.YIUI.PVPBattleRecord
{
	public abstract class PVPBattleRecordPanelBase : BasePanel
	{
		public const string PkgName = "PVPBattleRecord";

		public const string ResName = "PVPBattleRecordPanel";

		public const string ResLoadPath = "VGameUI/PVPBattleRecord/Prefabs/PVPBattleRecordPanel.prefab";

		public static string Item_RecordList_Cell = "VGameUI/PVPBattleRecord/Prefabs/DependentRes/Item_RecordList_Cell.prefab";

		public static string Panel_BackPath = "VGameUI/Common/Prefabs/Panel_Back.prefab";

		public static string Btn_MenuPath = "VGameUI/Common/Prefabs/Item/Btn_Menu.prefab";

		public static string Item_EmptyStatePath = "VGameUI/Common/Prefabs/Item/Item_EmptyState.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)ExprUtility.Multiply((-1691519837), (0));

		protected override float CachePanelTime => -649406715;

		public override bool PanelUseNewTransition => (byte)(1) != 0;

		public override EPanelCoverType PanelCoverType => (EPanelCoverType)ExprUtility.Multiply((-1691519837), (0));

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public YIUIPrefabSlot u_ComSlot_BackYIUIPrefabSlot { get; private set; }

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_SubTitleTextMeshProUGUI { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect u_ComLoopScrollVerticalLoopVerticalScrollRect { get; private set; }

		public YIUIPrefabSlot u_ComSlot_EmptyYIUIPrefabSlot { get; private set; }

		public Panel_Back u_UIPanel_Back { get; private set; }

		public Item_EmptyState u_UIItem_EmptyState { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(Item_RecordList_Cell);
			lstRes.Add(Panel_BackPath);
			lstRes.Add(Btn_MenuPath);
			lstRes.Add(Item_EmptyStatePath);
		}

		protected sealed override void UIBind()
		{
			((PVPBattleRecordPanelBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((PVPBattleRecordPanelBase)(this)).u_ComSlot_BackYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_BackYIUIPrefabSlot")));
			((PVPBattleRecordPanelBase)(this)).u_ComTxt_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI")));
			((PVPBattleRecordPanelBase)(this)).u_ComTxt_SubTitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_SubTitleTextMeshProUGUI")));
			((PVPBattleRecordPanelBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect>((string)("u_ComLoopScrollVerticalLoopVerticalScrollRect")));
			((PVPBattleRecordPanelBase)(this)).u_ComSlot_EmptyYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_EmptyYIUIPrefabSlot")));
			((PVPBattleRecordPanelBase)(this)).u_UIPanel_Back = (Panel_Back)(YIUIFactory.InstantiateResetToFullScreen<Panel_Back>((RectTransform)(((PVPBattleRecordPanelBase)(this)).u_ComSlot_BackYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIPanel_Back"), (UIBase)(((PVPBattleRecordPanelBase)(this)).u_UIPanel_Back));
			((PVPBattleRecordPanelBase)(this)).u_ComSlot_BackYIUIPrefabSlot.rumTimeChildUIBase = ((PVPBattleRecordPanelBase)(this)).u_UIPanel_Back;
			((UIBase)(((PVPBattleRecordPanelBase)(this)).u_UIPanel_Back)).SetState((StateBindTreeNode)(((PVPBattleRecordPanelBase)(this)).u_ComSlot_BackYIUIPrefabSlot.StateBindTreeNode));
			((UIBase)(((PVPBattleRecordPanelBase)(this)).u_UIPanel_Back)).SetAnimEventDelayFrame((OverrideUIAnimDelayFrameTreeNode)(((PVPBattleRecordPanelBase)(this)).u_ComSlot_BackYIUIPrefabSlot.OverridUIAnimDelayFrameTreeNode));
			((PVPBattleRecordPanelBase)(this)).u_UIItem_EmptyState = (Item_EmptyState)(YIUIFactory.InstantiateResetToFullScreen<Item_EmptyState>((RectTransform)(((PVPBattleRecordPanelBase)(this)).u_ComSlot_EmptyYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_EmptyState"), (UIBase)(((PVPBattleRecordPanelBase)(this)).u_UIItem_EmptyState));
			((PVPBattleRecordPanelBase)(this)).u_ComSlot_EmptyYIUIPrefabSlot.rumTimeChildUIBase = ((PVPBattleRecordPanelBase)(this)).u_UIItem_EmptyState;
			((UIBase)(((PVPBattleRecordPanelBase)(this)).u_UIItem_EmptyState)).SetState((StateBindTreeNode)(((PVPBattleRecordPanelBase)(this)).u_ComSlot_EmptyYIUIPrefabSlot.StateBindTreeNode));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
