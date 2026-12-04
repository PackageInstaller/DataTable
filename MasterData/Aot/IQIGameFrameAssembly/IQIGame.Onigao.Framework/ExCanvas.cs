using System;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.Framework;

[RequireComponent(typeof(Canvas), typeof(GraphicRaycaster))]
[DisallowMultipleComponent]
[AddComponentMenu("UIEx/ExCanvas")]
public class ExCanvas : ExUIMono
{
	private Canvas _currCav;

	private GraphicRaycaster _currGRaycaster;

	public bool isCanAddOrderByParent;

	[HideInInspector]
	public short mAddOrderValue = 1;

	private ExCanvas _parentExCanvas;

	public string sortingLayerName => currCav.sortingLayerName;

	public int sortingLayerID => currCav.sortingLayerID;

	public int sortingOrder => currCav.sortingOrder;

	public int canvasSortingOrder => currCav?.sortingOrder ?? 0;

	public Canvas currCav
	{
		get
		{
			if (_currCav == null)
			{
				_currCav = GetComponent<Canvas>();
			}
			return _currCav;
		}
	}

	public GraphicRaycaster currGRaycaster
	{
		get
		{
			if (_currGRaycaster == null)
			{
				_currGRaycaster = GetComponent<GraphicRaycaster>();
			}
			return _currGRaycaster;
		}
	}

	public event Action<string, int> onOrderChanged;

	private void OnEnable()
	{
		if (isCanAddOrderByParent)
		{
			RefreshParent();
			UpdateSortingOrder();
		}
	}

	private void OnDisable()
	{
		ClearParent();
	}

	private void OnTransformParentChanged()
	{
		if (isCanAddOrderByParent && enabled)
		{
			RefreshParent();
			UpdateSortingOrder();
		}
	}

	public void SetParentCanvas(ExCanvas exCanvas)
	{
		ClearParent();
		_parentExCanvas = exCanvas;
		if (_parentExCanvas != null)
		{
			_parentExCanvas.onOrderChanged += OnParentOrderChanged;
		}
	}

	private void RefreshParent()
	{
		ClearParent();
		SetParentCanvas(transform.parent?.GetComponentInParent<ExCanvas>());
	}

	private void ClearParent()
	{
		if (_parentExCanvas != null)
		{
			_parentExCanvas.onOrderChanged -= OnParentOrderChanged;
			_parentExCanvas = null;
		}
	}

	private void OnParentOrderChanged(string sortingLayerName, int sortingOrder)
	{
		SetSortOrder(sortingLayerName, sortingOrder + mAddOrderValue);
	}

	public void UpdateSortingOrderByParent()
	{
		if (_parentExCanvas == null)
		{
			RefreshParent();
		}
		UpdateSortingOrder();
	}

	private void UpdateSortingOrder()
	{
		if (!(_parentExCanvas == null))
		{
			SetSortOrder(_parentExCanvas.sortingLayerName, _parentExCanvas.canvasSortingOrder + mAddOrderValue);
		}
	}

	public void SetSortOrder(string sortingLayerName, int sortingOrder)
	{
		currCav.overrideSorting = true;
		currCav.sortingLayerName = sortingLayerName;
		currCav.sortingOrder = sortingOrder;
		onOrderChanged?.Invoke(sortingLayerName, sortingOrder);
	}
}
