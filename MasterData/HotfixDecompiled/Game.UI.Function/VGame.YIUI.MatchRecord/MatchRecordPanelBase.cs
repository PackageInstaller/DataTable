namespace VGame.YIUI.MatchRecord
{
	public abstract class MatchRecordPanelBase : BasePanel
	{
		public const string PkgName = "MatchRecord";

		public const string ResName = "MatchRecordPanel";

		public const string ResLoadPath = "VGameUI/MatchRecord/Prefabs/MatchRecordPanel.prefab";

		public static string BonusItem = "VGameUI/MatchRecord/Prefabs/DependentRes/BonusItem.prefab";

		public static string ConsumeTipsItem = "VGameUI/MatchRecord/Prefabs/DependentRes/ConsumeTipsItem.prefab";

		public static string DropDetailItem = "VGameUI/MatchRecord/Prefabs/DependentRes/DropDetailItem.prefab";

		public static string MatchRecordInfoItem = "VGameUI/MatchRecord/Prefabs/DependentRes/MatchRecordInfoItem.prefab";

		public static string PopUpTipsItem = "VGameUI/MatchRecord/Prefabs/DependentRes/PopUpTipsItem.prefab";

		public static string TeamIconItem = "VGameUI/MatchRecord/Prefabs/DependentRes/TeamIconItem.prefab";

		public static string Panel_BackPath = "VGameUI/Common/Prefabs/Panel_Back.prefab";

		public static string Btn_MenuPath = "VGameUI/Common/Prefabs/Item/Btn_Menu.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)ExprUtility.Add((2018297415), (-2018297411));

		public override EPanelStackOption StackOption => (EPanelStackOption)(0);

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)(0);

		protected override float CachePanelTime => -649406715;

		public override bool PanelUseNewTransition => (byte)(1) != 0;

		public override EPanelCoverType PanelCoverType => (EPanelCoverType)(0);

		public UIAnimationAdapter u_ComMatchRecordPanelUIAnimationAdapter { get; private set; }

		public UIAnimationAdapter u_ComMatchRecordBgItemUIAnimationAdapter { get; private set; }

		public YIUIPrefabSlot u_ComSlot_BackYIUIPrefabSlot { get; private set; }

		public Panel_Back u_UIPanel_Back { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(BonusItem);
			lstRes.Add(ConsumeTipsItem);
			lstRes.Add(DropDetailItem);
			lstRes.Add(MatchRecordInfoItem);
			lstRes.Add(PopUpTipsItem);
			lstRes.Add(TeamIconItem);
			lstRes.Add(Panel_BackPath);
			lstRes.Add(Btn_MenuPath);
		}

		protected sealed override void UIBind()
		{
			((MatchRecordPanelBase)(this)).u_ComMatchRecordPanelUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComMatchRecordPanelUIAnimationAdapter")));
			((MatchRecordPanelBase)(this)).u_ComMatchRecordBgItemUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComMatchRecordBgItemUIAnimationAdapter")));
			UIAnimationAdapter[] array = new UIAnimationAdapter[1];
			array[0] = ((MatchRecordPanelBase)(this)).u_ComMatchRecordBgItemUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array));
			((MatchRecordPanelBase)(this)).u_ComSlot_BackYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_BackYIUIPrefabSlot")));
			((MatchRecordPanelBase)(this)).u_UIPanel_Back = (Panel_Back)(YIUIFactory.InstantiateResetToFullScreen<Panel_Back>((RectTransform)(((MatchRecordPanelBase)(this)).u_ComSlot_BackYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIPanel_Back"), (UIBase)(((MatchRecordPanelBase)(this)).u_UIPanel_Back));
			((MatchRecordPanelBase)(this)).u_ComSlot_BackYIUIPrefabSlot.rumTimeChildUIBase = ((MatchRecordPanelBase)(this)).u_UIPanel_Back;
			((UIBase)(((MatchRecordPanelBase)(this)).u_UIPanel_Back)).SetState((StateBindTreeNode)(((MatchRecordPanelBase)(this)).u_ComSlot_BackYIUIPrefabSlot.StateBindTreeNode));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
