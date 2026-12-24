namespace YIUIFramework
{
	public class ItemGroup<Data, Item> where Item : UIBase, IUIElement<Data>
	{
		public List<Item> items = new List<Item>();

		public List<Data> Datas = new List<Data>();

		public void Refresh(List<Data> datas, RectTransform parent)
		{
			YIUIMatchUIElementHelper.MatchUIElement(datas, items, Create, parent);
		}

		private Item Create(int idx)
		{
			return YIUIFactory.Instantiate<Item>();
		}
	}
}
