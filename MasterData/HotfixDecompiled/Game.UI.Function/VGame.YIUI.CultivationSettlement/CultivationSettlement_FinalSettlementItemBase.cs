namespace VGame.YIUI.CultivationSettlement
{
	public abstract class CultivationSettlement_FinalSettlementItemBase : BaseComponent
	{
		public const string PkgName = "CultivationSettlement";

		public const string ResName = "CultivationSettlement_FinalSettlementItem";

		public const string ResLoadPath = "VGameUI/CultivationSettlement/Prefabs/DependentRes/CultivationSettlement_FinalSettlementItem.prefab";

		public RectTransform u_ComCultivationSettlement_FinalSettlementItemRectTransform { get; private set; }

		public UIAnimationAdapter u_ComCultivationSettlement_FinalSettlementItemUIAnimationAdapter { get; private set; }

		public RectTransform u_ComCheckMarkRectTransform { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect u_ComCardLoopScrollHorizontalLoopHorizontalScrollRect { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect u_ComGoodsLoopScrollHorizontalLoopHorizontalScrollRect { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect u_ComCoreBoxLoopScrollHorizontalLoopHorizontalScrollRect { get; private set; }

		public UIDataValueInt u_DataItemType { get; private set; }

		public UIDataValueString u_DataNormalname { get; private set; }

		protected sealed override void UIBind()
		{
			((CultivationSettlement_FinalSettlementItemBase)(this)).u_ComCultivationSettlement_FinalSettlementItemRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComCultivationSettlement_FinalSettlementItemRectTransform")));
			((CultivationSettlement_FinalSettlementItemBase)(this)).u_ComCultivationSettlement_FinalSettlementItemUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComCultivationSettlement_FinalSettlementItemUIAnimationAdapter")));
			((CultivationSettlement_FinalSettlementItemBase)(this)).u_ComCheckMarkRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComCheckMarkRectTransform")));
			((CultivationSettlement_FinalSettlementItemBase)(this)).u_ComCardLoopScrollHorizontalLoopHorizontalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect>((string)("u_ComCardLoopScrollHorizontalLoopHorizontalScrollRect")));
			((CultivationSettlement_FinalSettlementItemBase)(this)).u_ComGoodsLoopScrollHorizontalLoopHorizontalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect>((string)("u_ComGoodsLoopScrollHorizontalLoopHorizontalScrollRect")));
			((CultivationSettlement_FinalSettlementItemBase)(this)).u_ComCoreBoxLoopScrollHorizontalLoopHorizontalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect>((string)("u_ComCoreBoxLoopScrollHorizontalLoopHorizontalScrollRect")));
			((CultivationSettlement_FinalSettlementItemBase)(this)).u_DataItemType = (UIDataValueInt)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueInt>((string)("u_DataItemType")));
			((CultivationSettlement_FinalSettlementItemBase)(this)).u_DataNormalname = (UIDataValueString)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueString>((string)("u_DataNormalname")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
