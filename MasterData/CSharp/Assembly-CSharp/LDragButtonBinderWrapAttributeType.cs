using Lens.Framework.UI;

[BinderParams(typeof(LDragButton))]
public enum LDragButtonBinderWrapAttributeType
{
	onClick = 10100,
	onDoubleClick = 20100,
	onLongClick = 30100,
	onLongPress = 40100,
	onDown = 50100,
	onUp = 60100,
	interactable = 70003,
	enabled = 80003,
	onPointEnter = 90100,
	onPointExit = 100100,
	onDragBegin = 500105,
	onDrag = 510105,
	onDragEnd = 520105,
	moveOnDrag = 530003,
	blockRayCastsWhenDrag = 540003,
	moveSelf = 550003,
	dropIndex = 560004,
	onSelected = 1000100,
	onDeselected = 1010100
}
