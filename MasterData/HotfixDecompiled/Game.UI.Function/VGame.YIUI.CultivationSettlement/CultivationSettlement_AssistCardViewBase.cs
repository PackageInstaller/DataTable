namespace VGame.YIUI.CultivationSettlement
{
	public abstract class CultivationSettlement_AssistCardViewBase : BaseView
	{
		public const string PkgName = "CultivationSettlement";

		public const string ResName = "CultivationSettlement_AssistCardView";

		public const string ResLoadPath = "VGameUI/CultivationSettlement/Prefabs/CultivationSettlement_AssistCardView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EViewWindowType ViewWindowType => (EViewWindowType)(0);

		public override EViewStackOption StackOption => (EViewStackOption)2;

		public override EUICategory Category => (EUICategory)(0);

		public UIAnimationAdapter u_ComCultivationSettlement_AssistCardViewUIAnimationAdapter { get; private set; }

		public Item_Reward_AssistCard u_UIItem_Reward_AssistCard { get; private set; }

		public Item_Reward_AssistCard u_UIItem_Reward_AssistCard_1 { get; private set; }

		public List<Item_Reward_AssistCard> Item_Reward_AssistCardList { get; private set; }

		protected sealed override void UIBind()
		{
			((CultivationSettlement_AssistCardViewBase)(this)).u_ComCultivationSettlement_AssistCardViewUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComCultivationSettlement_AssistCardViewUIAnimationAdapter")));
			((CultivationSettlement_AssistCardViewBase)(this)).u_UIItem_Reward_AssistCard = (Item_Reward_AssistCard)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Reward_AssistCard>((string)("Item_Reward_AssistCard")));
			((CultivationSettlement_AssistCardViewBase)(this)).u_UIItem_Reward_AssistCard_1 = (Item_Reward_AssistCard)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Reward_AssistCard>((string)("Item_Reward_AssistCard_1")));
			((CultivationSettlement_AssistCardViewBase)(this)).Item_Reward_AssistCardList = (List<Item_Reward_AssistCard>)(new List<Item_Reward_AssistCard>(2)
			{
				((CultivationSettlement_AssistCardViewBase)(this)).u_UIItem_Reward_AssistCard,
				((CultivationSettlement_AssistCardViewBase)(this)).u_UIItem_Reward_AssistCard_1
			});
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
