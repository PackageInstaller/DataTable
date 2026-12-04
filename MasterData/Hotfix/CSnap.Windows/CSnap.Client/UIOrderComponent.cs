using CSnap.UIFramework;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

[RequireComponent(typeof(Canvas))]
public class UIOrderComponent : UIComponentBase
{
	[SerializeField]
	public int sortingOrderOffset;

	[SerializeField]
	public bool canClick;

	[SerializeField]
	public bool autoActive;

	[SerializeField]
	private Canvas _canvas;

	public override void OnBeforeSerialize()
	{
		base.OnBeforeSerialize();
		_canvas = GetComponent<Canvas>();
		_canvas.overrideSorting = true;
		_canvas.sortingLayerName = "UI";
	}

	public override void Refresh()
	{
		base.Refresh();
		if (_canvas != null)
		{
			if (_window == null)
			{
				_window = transform.GetComponentInParent<IUIScreenController>();
			}
			if (_window != null)
			{
				_canvas.sortingOrder = _window.SortingOrder + sortingOrderOffset;
			}
		}
	}

	public override void OnOpen()
	{
		if (_window == null)
		{
			_window = transform.GetComponentInParent<IUIScreenController>();
		}
		_canvas.sortingOrder = _window.SortingOrder + sortingOrderOffset;
		if (autoActive)
		{
			gameObject.SetActive(value: true);
		}
	}

	public override void OnClose()
	{
		if (autoActive)
		{
			gameObject.SetActive(value: false);
		}
	}

	public override void Init()
	{
		if (canClick)
		{
			gameObject.AddComponent<GraphicRaycaster>();
		}
	}
}
