namespace VGame.YIUI.Common
{
	public sealed class Item_ConditionGroup : Item_ConditionGroupBase
	{
		protected override void Initialize()
		{
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
		}

		public void SetDataRefresh<Data, Item>(List<Data> datas) where Item : UIBase, IUIElement<Data>
		{
			((CanvasGroup)(((Item_ConditionGroupBase)(this)).u_ComItem_ConditionGroupCanvasGroup)).alpha = (1913848805);
			((TweenerCore<float, float, FloatOptions>)(((TweenerCore<float, float, FloatOptions>)(((CanvasGroup)(((Item_ConditionGroupBase)(this)).u_ComItem_ConditionGroupCanvasGroup)).DoFade((1908845755), (-300083321), (Ease)(1)))).SetTarget((OwnerGameObject)))).SetDelay((1671585825));
			new YIUILoopScroll<Data, Item>(((Item_ConditionGroupBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect, ShopItemRenderer).SetDataRefresh(datas);
		}

		private void ShopItemRenderer<Data, Item>(int index, Data data, Item item, bool select) where Item : UIBase, IUIElement<Data>
		{
			item.SetData(data, index);
		}
	}
}
