using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

public class UISettingDragable : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler, IPointerDownHandler
{
	private Vector3 offset;

	private RectTransform _rectTransform;

	private bool onDrag;

	private Button btn;

	private string screenId;

	public void SetBaseData(string id)
	{
		screenId = id;
		_rectTransform = transform as RectTransform;
		TryGetComponent<Button>(out btn);
	}

	private Vector2 CheckLocalPosition(float x, float y, out bool change)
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
		float x2;
		if (settingCustomizeConfig.ScreenSideType.HasFlag(SettingSideType.Left))
		{
			x2 = Mathf.Min(x, 0f);
		}
		else
		{
			x2 = (settingCustomizeConfig.ScreenSideType.HasFlag(SettingSideType.Right) ? Mathf.Max(x, 0f) : x);
		}
		float y2;
		if (settingCustomizeConfig.ScreenSideType.HasFlag(SettingSideType.Down))
		{
			y2 = Mathf.Min(y, 0f);
		}
		else
		{
			y2 = (settingCustomizeConfig.ScreenSideType.HasFlag(SettingSideType.Up) ? Mathf.Max(y, 0f) : y);
		}
		return new Vector2(x2, y2);
	}

	public void OnPointerDown(PointerEventData eventData)
	{
		if (RectTransformUtility.ScreenPointToWorldPointInRectangle(_rectTransform, eventData.position, eventData.pressEventCamera, out var worldPoint))
		{
			offset = transform.position - worldPoint;
			Signals.Get<OperationSettingSelectSignal>().Dispatch(screenId);
		}
	}

	public void OnBeginDrag(PointerEventData eventData)
	{
		if (!onDrag)
		{
			OnPointerDown(eventData);
		}
		onDrag = true;
		if (btn != null)
		{
			btn.enabled = false;
		}
		SetDraggedPosition(eventData);
	}

	public void OnDrag(PointerEventData eventData)
	{
		SetDraggedPosition(eventData);
	}

	public void OnEndDrag(PointerEventData eventData)
	{
		SetDraggedPosition(eventData);
		if (btn != null)
		{
			btn.enabled = true;
		}
		onDrag = false;
	}

	private void SetDraggedPosition(PointerEventData eventData)
	{
		if (RectTransformUtility.ScreenPointToWorldPointInRectangle(_rectTransform, eventData.position, eventData.pressEventCamera, out var worldPoint))
		{
			Vector3 vector = worldPoint + offset;
			Vector2 vector2 = CheckLocalPosition(vector.x, vector.y, out var _);
			_rectTransform.position = vector2;
		}
	}
}
