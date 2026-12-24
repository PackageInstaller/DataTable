namespace VGame.YIUI.CultivationSettlement
{
	public abstract class CultivationSettlement_XindeCardViewBase : BaseView
	{
		public const string PkgName = "CultivationSettlement";

		public const string ResName = "CultivationSettlement_XindeCardView";

		public const string ResLoadPath = "VGameUI/CultivationSettlement/Prefabs/CultivationSettlement_XindeCardView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EViewWindowType ViewWindowType => (EViewWindowType)ExprUtility.Multiply((-1691519837), (0));

		public override EViewStackOption StackOption => (EViewStackOption)2;

		public UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect u_ComLoopScrollVerticalGroupLoopVerticalScrollRect { get; private set; }

		public UIStateBinder u_ComCultivationSettlement_XindeCardViewUIStateBinder { get; private set; }

		public RectTransform u_ComEmptyRectTransform { get; private set; }

		public Panel_CardTips u_UIPanel_CardTips { get; private set; }

		protected sealed override void UIBind()
		{
			((CultivationSettlement_XindeCardViewBase)(this)).u_ComLoopScrollVerticalGroupLoopVerticalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect>((string)("u_ComLoopScrollVerticalGroupLoopVerticalScrollRect")));
			((CultivationSettlement_XindeCardViewBase)(this)).u_ComCultivationSettlement_XindeCardViewUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComCultivationSettlement_XindeCardViewUIStateBinder")));
			((CultivationSettlement_XindeCardViewBase)(this)).u_ComEmptyRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComEmptyRectTransform")));
			((CultivationSettlement_XindeCardViewBase)(this)).u_UIPanel_CardTips = (Panel_CardTips)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Panel_CardTips>((string)("Panel_CardTips")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
