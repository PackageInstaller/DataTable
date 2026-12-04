#define LOG_WARNING
using CSnap.Core;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public static class BaseSettingPanelUtil
{
	public static void ExistOperationCustom(string screenId, bool save = false)
	{
		if (save)
		{
			Signals.Get<OperationSettingChangeSignal>().Dispatch(screenId);
		}
	}

	public static Vector2 AnchoredToLocalPosition(RectTransform transform, Vector2 anchoredPosition)
	{
		if (transform == null || transform.Equals(null))
		{
			return Vector2.zero;
		}
		RectTransform rectTransform = transform.parent?.GetComponent<RectTransform>();
		if (rectTransform == null)
		{
			return Vector2.zero;
		}
		Rect rect = rectTransform.rect;
		Vector2 pivot = transform.pivot;
		Vector2 anchorMin = transform.anchorMin;
		Vector2 anchorMax = transform.anchorMax;
		Vector2 vector = rect.min + anchorMin * rect.size;
		Vector2 vector2 = rect.min + anchorMax * rect.size;
		return anchoredPosition + (vector + (vector2 - vector) * pivot);
	}

	public static void SetPosition(float x, float y, string screenId, RectTransform rectTransform)
	{
		rectTransform.anchoredPosition = new Vector2(x, y);
		Vector2 vector = AnchoredToLocalPosition(rectTransform, new Vector2(x, y));
		Vector2 vector2 = CheckLocalPosition(vector.x, vector.y, out var change, screenId);
		if (change)
		{
			rectTransform.localPosition = vector2;
		}
	}

	public static Vector2 CheckLocalPosition(float x, float y, out bool change, string screenId)
	{
		SettingCustomizeConfig settingCustomizeConfig = PbConfigManager.GetTables().TbSettingCustomizeConfig.Get(screenId);
		change = false;
		if (settingCustomizeConfig == null || settingCustomizeConfig.ScreenSideType == SettingSideType.None)
		{
			return Vector2.zero;
		}
		change = true;
		if (settingCustomizeConfig.ScreenSideType == SettingSideType.All)
		{
			return new Vector2(x, y);
		}
		float x2 = x;
		float y2 = y;
		if ((settingCustomizeConfig.ScreenSideType & SettingSideType.Left) != 0)
		{
			x2 = Mathf.Min(x, 0f);
		}
		else if ((settingCustomizeConfig.ScreenSideType & SettingSideType.Right) != 0)
		{
			x2 = Mathf.Max(x, 0f);
		}
		if ((settingCustomizeConfig.ScreenSideType & SettingSideType.Down) != 0)
		{
			y2 = Mathf.Min(y, 0f);
		}
		else if ((settingCustomizeConfig.ScreenSideType & SettingSideType.Up) != 0)
		{
			y2 = Mathf.Max(y, 0f);
		}
		return new Vector2(x2, y2);
	}

	public static void SetPositionOffset(int horizontal, int vertical, RectTransform rectTransform, string screenId)
	{
		Vector2 anchoredPosition = rectTransform.anchoredPosition;
		SetPosition(anchoredPosition.x + (float)horizontal, anchoredPosition.y + (float)vertical, screenId, rectTransform);
	}

	public static void SetAnchors(float minX, float minY, float maxX, float maxY, RectTransform rectTransform)
	{
		rectTransform.anchorMin = new Vector2(minX, minY);
		rectTransform.anchorMax = new Vector2(maxX, maxY);
	}

	public static void UpdateAnchor(EAnchorTypeEnum anchorType, RectTransform rectTransform)
	{
		switch (anchorType)
		{
		case EAnchorTypeEnum.TopLeft:
			SetAnchors(0f, 1f, 0f, 1f, rectTransform);
			break;
		case EAnchorTypeEnum.TopCenter:
			SetAnchors(0.5f, 1f, 0.5f, 1f, rectTransform);
			break;
		case EAnchorTypeEnum.TopRight:
			SetAnchors(1f, 1f, 1f, 1f, rectTransform);
			break;
		case EAnchorTypeEnum.MiddleLeft:
			SetAnchors(0f, 0.5f, 0f, 0.5f, rectTransform);
			break;
		case EAnchorTypeEnum.MiddleCenter:
			SetAnchors(0.5f, 0.5f, 0.5f, 0.5f, rectTransform);
			break;
		case EAnchorTypeEnum.MiddleRight:
			SetAnchors(1f, 0.5f, 1f, 0.5f, rectTransform);
			break;
		case EAnchorTypeEnum.BottomLeft:
			SetAnchors(0f, 0f, 0f, 0f, rectTransform);
			break;
		case EAnchorTypeEnum.BottomCenter:
			SetAnchors(0.5f, 0f, 0.5f, 0f, rectTransform);
			break;
		case EAnchorTypeEnum.BottomRight:
			SetAnchors(1f, 0f, 1f, 0f, rectTransform);
			break;
		case EAnchorTypeEnum.StretchHorizontal:
			SetAnchors(0f, 0.5f, 1f, 0.5f, rectTransform);
			break;
		case EAnchorTypeEnum.StretchVertical:
			SetAnchors(0.5f, 0f, 0.5f, 1f, rectTransform);
			break;
		case EAnchorTypeEnum.StretchBoth:
			SetAnchors(0f, 0f, 1f, 1f, rectTransform);
			break;
		case EAnchorTypeEnum.TopStretch:
			SetAnchors(0f, 1f, 1f, 1f, rectTransform);
			break;
		case EAnchorTypeEnum.BottomStretch:
			SetAnchors(0f, 0f, 1f, 0f, rectTransform);
			break;
		case EAnchorTypeEnum.LeftStretch:
			SetAnchors(0f, 0f, 0f, 1f, rectTransform);
			break;
		case EAnchorTypeEnum.RightStretch:
			SetAnchors(1f, 0f, 1f, 1f, rectTransform);
			break;
		}
	}

	public static void SetScale(float scale, string screenId, GameObject gameObject)
	{
		SettingCustomizeConfig settingCustomizeConfig = PbConfigManager.GetTables().TbSettingCustomizeConfig.Get(screenId);
		if (settingCustomizeConfig != null)
		{
			scale = Mathf.Clamp(scale, (float)settingCustomizeConfig.SizeRangeX / 100f, (float)settingCustomizeConfig.SizeRangeY / 100f);
		}
		gameObject.transform.localScale = new Vector3(scale, scale, 1f);
	}

	public static void SetFade(float alpha, string screenId, GameObject gameObject)
	{
		CanvasGroup component = gameObject.GetComponent<CanvasGroup>();
		if (component == null)
		{
			CSnapLogInstance.Warning("请添加CanvasGroup到最上层，用于控制组件显隐， 如果确实不需要请无视！");
			return;
		}
		SettingCustomizeConfig settingCustomizeConfig = PbConfigManager.GetTables().TbSettingCustomizeConfig.Get(screenId);
		if (settingCustomizeConfig != null)
		{
			alpha = Mathf.Clamp(alpha, (float)settingCustomizeConfig.AlphaRangeX / 100f, (float)settingCustomizeConfig.AlphaRangeY / 100f);
		}
		component.alpha = alpha;
	}

	public static void SetPivot(Vector2 pivot, RectTransform rectTransform)
	{
		rectTransform.pivot = pivot;
	}
}
