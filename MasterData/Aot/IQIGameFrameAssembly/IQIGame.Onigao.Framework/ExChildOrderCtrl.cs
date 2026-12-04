using UnityEngine;

namespace IQIGame.Onigao.Framework;

public class ExChildOrderCtrl : MonoBehaviour
{
	public int addOrder;

	private ExCanvas _exCanvas;

	private Renderer[] _childRenderers;

	private int[] _originalOrders;

	private void OnEnable()
	{
		UpdateSortingOrderByParent();
	}

	private void OnDisable()
	{
		ClearParentCanvas();
		RestoreOriginalOrders();
		_childRenderers = null;
		_originalOrders = null;
	}

	private void OnTransformParentChanged()
	{
		UpdateSortingOrderByParent();
	}

	private void OnTransformChildrenChanged()
	{
		UpdateSortingOrderByParent();
	}

	private void RefreshParentCanvas()
	{
		ClearParentCanvas();
		_exCanvas = GetComponentInParent<ExCanvas>(includeInactive: true);
		if (_exCanvas != null)
		{
			_exCanvas.onOrderChanged += OnParentCanvasOrderChanged;
		}
	}

	private void ClearParentCanvas()
	{
		if (_exCanvas != null)
		{
			_exCanvas.onOrderChanged -= OnParentCanvasOrderChanged;
			_exCanvas = null;
		}
	}

	private void OnParentCanvasOrderChanged(string sortingLayerName, int sortingOrder)
	{
		UpdateOrderInChildren(sortingLayerName, sortingOrder);
	}

	public void UpdateSortingOrderByParent()
	{
		if (isActiveAndEnabled)
		{
			RestoreOriginalOrders();
			_childRenderers = GetComponentsInChildren<Renderer>(includeInactive: true);
			_originalOrders = new int[_childRenderers.Length];
			for (int i = 0; i < _childRenderers.Length; i++)
			{
				_originalOrders[i] = _childRenderers[i].sortingOrder;
			}
			RefreshParentCanvas();
			UpdateSortingOrder();
		}
	}

	private void RestoreOriginalOrders()
	{
		if (_childRenderers == null)
		{
			return;
		}
		for (int i = 0; i < _childRenderers.Length; i++)
		{
			if (_childRenderers[i] != null)
			{
				_childRenderers[i].sortingOrder = _originalOrders[i];
			}
		}
	}

	private void UpdateSortingOrder()
	{
		if (!(_exCanvas == null))
		{
			UpdateOrderInChildren(_exCanvas.sortingLayerName, _exCanvas.sortingOrder);
		}
	}

	private void UpdateOrderInChildren(string sortingLayerName, int sortingOrder)
	{
		if (_childRenderers == null)
		{
			return;
		}
		for (int i = 0; i < _childRenderers.Length; i++)
		{
			Renderer renderer = _childRenderers[i];
			if (renderer != null)
			{
				renderer.sortingLayerName = sortingLayerName;
				renderer.sortingOrder = sortingOrder + addOrder + _originalOrders[i];
			}
		}
	}
}
