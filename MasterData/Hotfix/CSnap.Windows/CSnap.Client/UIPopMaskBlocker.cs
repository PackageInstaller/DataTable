using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace CSnap.Client;

public class UIPopMaskBlocker : UIComponentBase
{
	public Action OnClick;

	private GameObject _uiBlocker;

	private bool _isInitCanvas;

	public override void OnOpen()
	{
		base.OnOpen();
		Canvas component = gameObject.GetComponent<Canvas>();
		if (component != null && _window != null)
		{
			component.sortingOrder = _window.SortingOrder + 10;
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		ClearMaskBlocker();
		_isInitCanvas = false;
	}

	protected override void OnDestroy()
	{
		ClearMaskBlocker();
		_isInitCanvas = false;
		base.OnDestroy();
	}

	public void SetOnClickFunc(Action act)
	{
		OnClick = act;
	}

	public void CreateMaskBlocker()
	{
		if (_uiBlocker != null)
		{
			DestroyBlocker(_uiBlocker);
		}
		Canvas mainCanvas = _window.UiFrame.MainCanvas;
		_uiBlocker = CreateBlocker(mainCanvas);
	}

	public void ClearMaskBlocker()
	{
		if (_uiBlocker != null)
		{
			DestroyBlocker(_uiBlocker);
		}
	}

	public void SetMaskBlockerSortingOrder(int sortingOrder)
	{
		if (!(_uiBlocker == null))
		{
			_uiBlocker.GetComponent<Canvas>().sortingOrder = sortingOrder;
		}
	}

	protected virtual GameObject CreateBlocker(Canvas rootCanvas)
	{
		InitCanvas();
		GameObject gameObject = new GameObject("PopMaskBlocker");
		RectTransform rectTransform = gameObject.AddComponent<RectTransform>();
		rectTransform.SetParent(rootCanvas.transform, worldPositionStays: false);
		rectTransform.anchorMin = Vector3.zero;
		rectTransform.anchorMax = Vector3.one;
		rectTransform.sizeDelta = Vector2.zero;
		Canvas canvas = gameObject.AddComponent<Canvas>();
		canvas.overrideSorting = true;
		Canvas component = base.gameObject.GetComponent<Canvas>();
		canvas.sortingLayerID = component.sortingLayerID;
		canvas.sortingOrder = component.sortingOrder - 1;
		Canvas canvas2 = null;
		Transform parent = base.gameObject.transform.parent;
		while (parent != null)
		{
			canvas2 = parent.GetComponent<Canvas>();
			if (canvas2 != null)
			{
				break;
			}
			parent = parent.parent;
		}
		if (canvas2 != null)
		{
			Component[] components = canvas2.GetComponents<BaseRaycaster>();
			Component[] array = components;
			for (int i = 0; i < array.Length; i++)
			{
				Type type = array[i].GetType();
				if (gameObject.GetComponent(type) == null)
				{
					gameObject.AddComponent(type);
				}
			}
		}
		else if (gameObject.GetComponent<GraphicRaycaster>() == null)
		{
			gameObject.AddComponent<GraphicRaycaster>();
		}
		gameObject.AddComponent<RaycastFilter>();
		gameObject.AddComponent<Button>().onClick.AddListener(OnClickBlocker);
		return gameObject;
	}

	private void InitCanvas()
	{
		if (_isInitCanvas)
		{
			return;
		}
		Canvas canvas = null;
		Transform parent = gameObject.transform.parent;
		while (parent != null)
		{
			canvas = parent.GetComponent<Canvas>();
			if (canvas != null)
			{
				break;
			}
			parent = parent.parent;
		}
		Canvas canvas2 = gameObject.GetComponent<Canvas>();
		if (canvas2 == null)
		{
			canvas2 = gameObject.AddComponent<Canvas>();
		}
		canvas2.overrideSorting = true;
		canvas2.sortingLayerName = "UI";
		canvas2.sortingOrder = _window.SortingOrder + 10;
		if (canvas != null)
		{
			Component[] components = canvas.GetComponents<BaseRaycaster>();
			Component[] array = components;
			for (int i = 0; i < array.Length; i++)
			{
				Type type = array[i].GetType();
				if (gameObject.GetComponent(type) == null)
				{
					gameObject.AddComponent(type);
				}
			}
		}
		else
		{
			GetOrAddComponent<GraphicRaycaster>(gameObject);
		}
		GetOrAddComponent<CanvasGroup>(gameObject);
		_isInitCanvas = true;
	}

	private void OnClickBlocker()
	{
		DestroyBlocker(_uiBlocker);
		if (OnClick != null)
		{
			OnClick();
		}
	}

	protected virtual void DestroyBlocker(GameObject blocker)
	{
		UnityEngine.Object.Destroy(blocker);
		blocker = null;
	}

	private static T GetOrAddComponent<T>(GameObject go) where T : Component
	{
		T val = go.GetComponent<T>();
		if (!val)
		{
			val = go.AddComponent<T>();
		}
		return val;
	}
}
