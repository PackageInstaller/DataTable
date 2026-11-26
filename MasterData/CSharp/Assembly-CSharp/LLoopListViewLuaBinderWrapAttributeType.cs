using Lens.Framework.UI;

[BinderParams(typeof(LLoopListViewLua))]
public enum LLoopListViewLuaBinderWrapAttributeType
{
	dataSource = 10011,
	moveToItemIndex = 20004,
	normalizedPosition = 30000,
	horizontalNormalizedPosition = 40006,
	verticalNormalizedPosition = 50006,
	snapToItemIndex = 60004,
	isDragging = 70003,
	enabled = 90003,
	onScrollToPosition = 100102,
	onSnapItemFinished = 110103,
	onSnapNearestChanged = 120103
}
