using Azur.Core.VM;
using UnityEngine;
using Vuplex.WebView;

namespace Lens.Framework.UI;

[TargetTypeSymbols("!UNITY_OPENHARMONY || UNITY_EDITOR")]
[Binder(typeof(CanvasWebViewPrefab))]
public class CanvasWebViewPrefabBinder : BinderBase
{
	public enum AttributeType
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
		dragThreshold = 150006
	}

	public override void SetBoolean(Object mono, int linkerType, bool value)
	{
		base.SetBoolean(mono, linkerType, value);
		if (!(mono == null))
		{
			CanvasWebViewPrefab canvasWebViewPrefab = mono as CanvasWebViewPrefab;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.enabled:
				canvasWebViewPrefab.enabled = value;
				break;
			case AttributeType.keyboardEnabled:
				canvasWebViewPrefab.KeyboardEnabled = value;
				break;
			case AttributeType.native2DMode:
				canvasWebViewPrefab.Native2DModeEnabled = value;
				break;
			case AttributeType.nativeOnScreenKeyboard:
				canvasWebViewPrefab.NativeOnScreenKeyboardEnabled = value;
				break;
			case AttributeType.cursorIconsEnabled:
				canvasWebViewPrefab.CursorIconsEnabled = value;
				break;
			case AttributeType.clickingEnabled:
				canvasWebViewPrefab.ClickingEnabled = value;
				break;
			case AttributeType.hoveringEnabled:
				canvasWebViewPrefab.HoveringEnabled = value;
				break;
			case AttributeType.scrollingEnabled:
				canvasWebViewPrefab.ScrollingEnabled = value;
				break;
			}
		}
	}

	public override void SetInt32(Object mono, int linkerType, int value)
	{
		base.SetInt32(mono, linkerType, value);
		if (!(mono == null))
		{
			CanvasWebViewPrefab canvasWebViewPrefab = mono as CanvasWebViewPrefab;
			if (linkerType == 50004)
			{
				canvasWebViewPrefab.DragMode = (DragMode)value;
			}
		}
	}

	public override void SetSingle(Object mono, int linkerType, float value)
	{
		base.SetSingle(mono, linkerType, value);
		if (!(mono == null))
		{
			CanvasWebViewPrefab canvasWebViewPrefab = mono as CanvasWebViewPrefab;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.resolution:
				canvasWebViewPrefab.Resolution = value;
				break;
			case AttributeType.pixelDensity:
				canvasWebViewPrefab.PixelDensity = value;
				break;
			case AttributeType.scrollingSensitivity:
				canvasWebViewPrefab.ScrollingSensitivity = value;
				break;
			case AttributeType.dragThreshold:
				canvasWebViewPrefab.DragThreshold = value;
				break;
			}
		}
	}

	public override void SetString(Object mono, int linkerType, string value)
	{
		base.SetString(mono, linkerType, value);
		if (mono == null)
		{
			return;
		}
		CanvasWebViewPrefab canvasWebViewPrefab = mono as CanvasWebViewPrefab;
		switch ((AttributeType)linkerType)
		{
		case AttributeType.url:
			if (canvasWebViewPrefab.WebView == null)
			{
				canvasWebViewPrefab.InitialUrl = value;
			}
			else if (!string.IsNullOrWhiteSpace(value))
			{
				canvasWebViewPrefab.WebView.LoadUrl(value);
			}
			break;
		case AttributeType.initialUrl:
			canvasWebViewPrefab.InitialUrl = value;
			break;
		}
	}
}
