namespace VGame.YIUI.CultivationSettlement
{
	public abstract class CultivationSettlement_FinalSettlementViewBase : BaseView
	{
		public const string PkgName = "CultivationSettlement";

		public const string ResName = "CultivationSettlement_FinalSettlementView";

		public const string ResLoadPath = "VGameUI/CultivationSettlement/Prefabs/CultivationSettlement_FinalSettlementView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EViewWindowType ViewWindowType => (EViewWindowType)(0);

		public override EViewStackOption StackOption => (EViewStackOption)2;

		public override EUICategory Category => (EUICategory)(0);

		public UIAnimationAdapter u_ComCultivationSettlement_FinalSettlementViewUIAnimationAdapter { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect u_ComLoopScrollVerticalLoopVerticalScrollRect { get; private set; }

		public VerticalLayoutGroup u_ComContentVerticalLayoutGroup { get; private set; }

		protected sealed override void UIBind()
		{
			((CultivationSettlement_FinalSettlementViewBase)(this)).u_ComCultivationSettlement_FinalSettlementViewUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComCultivationSettlement_FinalSettlementViewUIAnimationAdapter")));
			((CultivationSettlement_FinalSettlementViewBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect>((string)("u_ComLoopScrollVerticalLoopVerticalScrollRect")));
			((CultivationSettlement_FinalSettlementViewBase)(this)).u_ComContentVerticalLayoutGroup = (VerticalLayoutGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<VerticalLayoutGroup>((string)("u_ComContentVerticalLayoutGroup")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
