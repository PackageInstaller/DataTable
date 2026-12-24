namespace YIUIFramework
{
	public class YIUILoopScrollMaxRows<TData, TItemRenderer> : YIUILoopScroll<TData, TItemRenderer> where TItemRenderer : UIBase
	{
		public int MaxRows { get; set; }

		public YIUILoopScrollMaxRows(LoopScrollRect owner, ListItemRenderer itemRenderer, List<TItemRenderer> initialPoolItems = null)
			: base(owner, itemRenderer, initialPoolItems)
		{
		}

		public override void SetDataRefresh(IList<TData> data)
		{
			GridLayoutGroup component = Content.GetComponent<GridLayoutGroup>();
			int constraintCount = component.constraintCount;
			int num = ((data.Count > 0) ? Mathf.CeilToInt((float)data.Count / (float)constraintCount) : 0);
			float a = (float)(component.padding.top + component.padding.bottom) + (float)num * component.cellSize.y + (float)Mathf.Max(0, num - 1) * component.spacing.y;
			float b = (float)(component.padding.top + component.padding.bottom) + (float)MaxRows * component.cellSize.y + (float)(MaxRows - 1) * component.spacing.y;
			float size = Mathf.Min(a, b);
			GetScrollRect().GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, size);
			base.SetDataRefresh(data);
		}
	}
}
