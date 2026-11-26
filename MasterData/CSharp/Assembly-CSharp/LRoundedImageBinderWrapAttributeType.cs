using Lens;
using Lens.Framework.UI;

[BinderParams(typeof(LRoundedImage))]
public enum LRoundedImageBinderWrapAttributeType
{
	spriteName = 10005,
	materialName = 20005,
	cullNoneSprite = 30003,
	sprite = 40008,
	overrideSprite = 50008,
	preserveAspect = 60003,
	fillCenter = 70003,
	fillAmount = 80006,
	fillClockwise = 90003,
	fillOrigin = 100004,
	alphaHitTestMinimumThreshold = 110006,
	useSpriteMesh = 120003,
	pixelsPerUnitMultiplier = 130006,
	onCullStateChanged = 140101,
	maskable = 150003,
	isMaskingGraphic = 160003,
	color = 170007,
	raycastTarget = 180003,
	enabled = 190003,
	desaturate = 200003,
	colorTransparent = 210006,
	spriteNameByResource = 220005,
	cornerRadius = 600006,
	cornerSegments = 610004,
	cornerFeather = 620006,
	uniformCorners = 630003,
	cornerRadiusTL = 640006,
	cornerRadiusTR = 650006,
	cornerRadiusBR = 660006,
	cornerRadiusBL = 670006
}
