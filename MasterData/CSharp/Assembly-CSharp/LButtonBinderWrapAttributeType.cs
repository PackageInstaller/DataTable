using Lens.Framework.UI;

[BinderParams(typeof(LButton))]
public enum LButtonBinderWrapAttributeType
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
	onSelected = 1000100,
	onDeselected = 1010100
}
