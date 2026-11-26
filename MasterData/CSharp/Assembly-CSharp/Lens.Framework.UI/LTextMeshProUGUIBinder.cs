using TMPro;
using UnityEngine;

namespace Lens.Framework.UI;

[Binder(typeof(LTextMeshProUGUI))]
public class LTextMeshProUGUIBinder : BinderBase
{
	public enum AttributeType
	{
		text = 10005,
		fontSize = 20004,
		vertexColor = 30007,
		number = 50006,
		enabled = 100003,
		alignment = 200004,
		colorStyle = 2100005,
		textDecorate = 300005
	}

	public override void SetString(Object mono, int linkerType, string value)
	{
		base.SetString(mono, linkerType, value);
		if (!(mono == null))
		{
			LTextMeshProUGUI lTextMeshProUGUI = mono as LTextMeshProUGUI;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.text:
				lTextMeshProUGUI.text = value;
				break;
			case AttributeType.textDecorate:
				lTextMeshProUGUI.SetDecorateTxt(value);
				break;
			case AttributeType.colorStyle:
				lTextMeshProUGUI.LoadColorStyle(value);
				break;
			}
		}
	}

	public override void SetSingle(Object mono, int linkerType, float value)
	{
		base.SetSingle(mono, linkerType, value);
		if (!(mono == null))
		{
			LTextMeshProUGUI lTextMeshProUGUI = mono as LTextMeshProUGUI;
			if (linkerType == 50006)
			{
				lTextMeshProUGUI.text = value.ToString();
			}
		}
	}

	public override void SetInt32(Object mono, int linkerType, int value)
	{
		base.SetInt32(mono, linkerType, value);
		if (mono == null)
		{
			return;
		}
		LTextMeshProUGUI lTextMeshProUGUI = mono as LTextMeshProUGUI;
		switch ((AttributeType)linkerType)
		{
		case AttributeType.fontSize:
			lTextMeshProUGUI.fontSize = value;
			break;
		case AttributeType.alignment:
			switch ((TextAnchor)value)
			{
			case TextAnchor.UpperLeft:
				lTextMeshProUGUI.alignment = TextAlignmentOptions.TopLeft;
				break;
			case TextAnchor.UpperCenter:
				lTextMeshProUGUI.alignment = TextAlignmentOptions.Top;
				break;
			case TextAnchor.UpperRight:
				lTextMeshProUGUI.alignment = TextAlignmentOptions.TopRight;
				break;
			case TextAnchor.MiddleLeft:
				lTextMeshProUGUI.alignment = TextAlignmentOptions.MidlineLeft;
				break;
			case TextAnchor.MiddleCenter:
				lTextMeshProUGUI.alignment = TextAlignmentOptions.Midline;
				break;
			case TextAnchor.MiddleRight:
				lTextMeshProUGUI.alignment = TextAlignmentOptions.MidlineRight;
				break;
			case TextAnchor.LowerLeft:
				lTextMeshProUGUI.alignment = TextAlignmentOptions.BottomLeft;
				break;
			case TextAnchor.LowerCenter:
				lTextMeshProUGUI.alignment = TextAlignmentOptions.Bottom;
				break;
			case TextAnchor.LowerRight:
				lTextMeshProUGUI.alignment = TextAlignmentOptions.BottomRight;
				break;
			}
			break;
		}
	}

	public override void SetColor(Object mono, int linkerType, Color value)
	{
		base.SetColor(mono, linkerType, value);
		if (!(mono == null))
		{
			LTextMeshProUGUI lTextMeshProUGUI = mono as LTextMeshProUGUI;
			if (linkerType == 30007)
			{
				lTextMeshProUGUI.color = value;
			}
		}
	}

	public override void SetBoolean(Object mono, int linkerType, bool value)
	{
		base.SetBoolean(mono, linkerType, value);
		if (!(mono == null))
		{
			LTextMeshProUGUI lTextMeshProUGUI = mono as LTextMeshProUGUI;
			if (linkerType == 100003)
			{
				lTextMeshProUGUI.enabled = value;
			}
		}
	}

	public override void SetLangString(Object mono, int linkerType, FormatLangString value)
	{
		base.SetLangString(mono, linkerType, value);
		if (!(mono == null))
		{
			LTextMeshProUGUI lTextMeshProUGUI = mono as LTextMeshProUGUI;
			if (linkerType == 10005)
			{
				lTextMeshProUGUI.SetLangString(value);
			}
		}
	}
}
