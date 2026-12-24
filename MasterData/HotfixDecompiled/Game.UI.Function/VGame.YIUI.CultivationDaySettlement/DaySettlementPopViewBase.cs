namespace VGame.YIUI.CultivationDaySettlement
{
	public abstract class DaySettlementPopViewBase : BaseView
	{
		public const string PkgName = "CultivationDaySettlement";

		public const string ResName = "DaySettlementPopView";

		public const string ResLoadPath = "VGameUI/CultivationDaySettlement/Prefabs/DaySettlementPopView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EViewWindowType ViewWindowType => (EViewWindowType)(1);

		public override EViewStackOption StackOption => (EViewStackOption)2;

		public override EUICategory Category => (EUICategory)(0);

		public UIButton u_ComClickUIButton { get; private set; }

		public ClickEventPenetration u_ComClickClickEventPenetration { get; private set; }

		public DaySettlementChipBoxItem u_UIDaySettlementChipBoxItem { get; private set; }

		protected sealed override void UIBind()
		{
			((DaySettlementPopViewBase)(this)).u_ComClickUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComClickUIButton")));
			((DaySettlementPopViewBase)(this)).u_ComClickClickEventPenetration = (ClickEventPenetration)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<ClickEventPenetration>((string)("u_ComClickClickEventPenetration")));
			((DaySettlementPopViewBase)(this)).u_UIDaySettlementChipBoxItem = (DaySettlementChipBoxItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<DaySettlementChipBoxItem>((string)("DaySettlementChipBoxItem")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
