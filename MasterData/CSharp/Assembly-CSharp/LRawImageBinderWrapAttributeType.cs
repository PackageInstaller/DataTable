using Lens.Framework.UI;

[BinderParams(typeof(LRawImage))]
public enum LRawImageBinderWrapAttributeType
{
	textureName = 10005,
	materialName = 20005,
	cullNoneSprite = 30003,
	uvRect = 40010,
	onCullStateChanged = 50101,
	maskable = 60003,
	isMaskingGraphic = 70003,
	color = 80007,
	raycastTarget = 90003,
	enabled = 100003
}
