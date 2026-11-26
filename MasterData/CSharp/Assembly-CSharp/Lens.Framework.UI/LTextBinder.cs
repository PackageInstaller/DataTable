using UnityEngine;
using UnityEngine.Events;

namespace Lens.Framework.UI;

[Binder(typeof(LText))]
public class LTextBinder : BinderBase
{
	public enum AttributeType
	{
		text = 10005,
		numberMode = 20003,
		duration = 30006,
		onTweenComplete = 40100,
		number = 50006,
		supportRichText = 60003,
		resizeTextForBestFit = 70003,
		resizeTextMinSize = 80004,
		resizeTextMaxSize = 90004,
		alignByGeometry = 100003,
		fontSize = 110004,
		lineSpacing = 120006,
		onCullStateChanged = 130101,
		maskable = 140003,
		isMaskingGraphic = 150003,
		color = 160007,
		raycastTarget = 170003,
		enabled = 180003,
		format = 190005,
		alignment = 200004,
		colorStyle = 2100005
	}

	public override void SetString(Object mono, int linkerType, string value)
	{
		base.SetString(mono, linkerType, value);
		if (!(mono == null))
		{
			LText lText = mono as LText;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.text:
				lText.text = value;
				break;
			case AttributeType.format:
				lText.format = value;
				break;
			case AttributeType.colorStyle:
				lText.LoadColorStyle(value);
				break;
			}
		}
	}

	public override void SetBoolean(Object mono, int linkerType, bool value)
	{
		base.SetBoolean(mono, linkerType, value);
		if (!(mono == null))
		{
			LText lText = mono as LText;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.numberMode:
				lText.numberMode = value;
				break;
			case AttributeType.supportRichText:
				lText.supportRichText = value;
				break;
			case AttributeType.resizeTextForBestFit:
				lText.resizeTextForBestFit = value;
				break;
			case AttributeType.alignByGeometry:
				lText.alignByGeometry = value;
				break;
			case AttributeType.maskable:
				lText.maskable = value;
				break;
			case AttributeType.isMaskingGraphic:
				lText.isMaskingGraphic = value;
				break;
			case AttributeType.raycastTarget:
				lText.raycastTarget = value;
				break;
			case AttributeType.enabled:
				lText.enabled = value;
				break;
			}
		}
	}

	public override void SetSingle(Object mono, int linkerType, float value)
	{
		base.SetSingle(mono, linkerType, value);
		if (!(mono == null))
		{
			LText lText = mono as LText;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.duration:
				lText.duration = value;
				break;
			case AttributeType.number:
				lText.number = value;
				break;
			case AttributeType.lineSpacing:
				lText.lineSpacing = value;
				break;
			}
		}
	}

	public override void SetAction(Object mono, int linkerType, UnityAction action)
	{
		base.SetAction(mono, linkerType, action);
		if (!(mono == null))
		{
			LText lText = mono as LText;
			if (linkerType == 40100)
			{
				lText.onTweenComplete.AddListener(action);
			}
		}
	}

	public override void RemoveAction(Object mono, int linkerType, UnityAction action)
	{
		if (!(mono == null))
		{
			LText lText = mono as LText;
			if (linkerType == 40100)
			{
				lText.onTweenComplete.RemoveListener(action);
			}
		}
	}

	public override void SetInt32(Object mono, int linkerType, int value)
	{
		base.SetInt32(mono, linkerType, value);
		if (!(mono == null))
		{
			LText lText = mono as LText;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.resizeTextMinSize:
				lText.resizeTextMinSize = value;
				break;
			case AttributeType.resizeTextMaxSize:
				lText.resizeTextMaxSize = value;
				break;
			case AttributeType.fontSize:
				lText.fontSize = value;
				break;
			case AttributeType.alignment:
				lText.alignment = (TextAnchor)value;
				break;
			}
		}
	}

	public override void SetActionBoolean(Object mono, int linkerType, UnityAction<bool> action)
	{
		base.SetActionBoolean(mono, linkerType, action);
		if (!(mono == null))
		{
			LText lText = mono as LText;
			if (linkerType == 130101)
			{
				lText.onCullStateChanged.AddListener(action);
			}
		}
	}

	public override void RemoveActionBoolean(Object mono, int linkerType, UnityAction<bool> action)
	{
		if (!(mono == null))
		{
			LText lText = mono as LText;
			if (linkerType == 130101)
			{
				lText.onCullStateChanged.RemoveListener(action);
			}
		}
	}

	public override void SetColor(Object mono, int linkerType, Color value)
	{
		base.SetColor(mono, linkerType, value);
		if (!(mono == null))
		{
			LText lText = mono as LText;
			if (linkerType == 160007)
			{
				lText.color = value;
			}
		}
	}

	public override void RemoveAllAction(Object mono)
	{
		if (!(mono == null))
		{
			LText obj = mono as LText;
			obj.onTweenComplete.RemoveAllListeners();
			obj.onCullStateChanged.RemoveAllListeners();
		}
	}

	public override void SetLangString(Object mono, int linkerType, FormatLangString value)
	{
		base.SetLangString(mono, linkerType, value);
		if (!(mono == null))
		{
			LText lText = mono as LText;
			if (linkerType == 10005)
			{
				lText.SetLangString(value);
			}
		}
	}
}
