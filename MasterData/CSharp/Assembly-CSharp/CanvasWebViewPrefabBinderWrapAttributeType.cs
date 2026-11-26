using Lens.Framework.UI;
using Vuplex.WebView;

[BinderParams(typeof(CanvasWebViewPrefab))]
public enum CanvasWebViewPrefabBinderWrapAttributeType
{
	enabled = 10003,
	url = 20005,
	initialUrl = 30005,
	resolution = 40006,
	dragMode = 50004,
	keyboardEnabled = 60003,
	native2DMode = 70003,
	nativeOnScreenKeyboard = 80003,
	pixelDensity = 90006,
	cursorIconsEnabled = 100003,
	clickingEnabled = 110003,
	hoveringEnabled = 120003,
	scrollingEnabled = 130003,
	scrollingSensitivity = 140006,
	dragThreshold = 150006,
	onClicked = 160105,
	onScrolled = 170105,
	onInitialized = 180100,
	onMessageEmitted = 190104,
	onUrlChanged = 200104
}
