namespace UnityEngine.UI.YIUILoopScrollRect
{
	public static class LoopScrollSizeUtils
	{
		public static float GetPreferredHeight(RectTransform item)
		{
			if (WrappersManagerImpl.IsPatched(770))
			{
				return WrappersManagerImpl.GetPatch(770).__Gen_Wrap_15(item);
			}
			float layoutProperty = LayoutUtility.GetLayoutProperty(item, (ILayoutElement e) => e.minHeight, 0f, out var source);
			float layoutProperty2 = LayoutUtility.GetLayoutProperty(item, (ILayoutElement e) => e.preferredHeight, 0f, out var source2);
			float result = Mathf.Max(layoutProperty, layoutProperty2);
			if (source2 == null && source == null)
			{
				result = item.rect.height;
			}
			return result;
		}

		public static float GetPreferredWidth(RectTransform item)
		{
			if (WrappersManagerImpl.IsPatched(627))
			{
				return WrappersManagerImpl.GetPatch(627).__Gen_Wrap_15(item);
			}
			float layoutProperty = LayoutUtility.GetLayoutProperty(item, (ILayoutElement e) => e.minWidth, 0f, out var source);
			float layoutProperty2 = LayoutUtility.GetLayoutProperty(item, (ILayoutElement e) => e.preferredWidth, 0f, out var source2);
			float result = Mathf.Max(layoutProperty, layoutProperty2);
			if (source2 == null && source == null)
			{
				result = item.rect.width;
			}
			return result;
		}
	}
}
