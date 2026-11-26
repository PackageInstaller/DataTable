using Azur.Gameplay.UI;
using Gameplay.World.MonoUpdateHostManager;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Rendering;

namespace Lens.Framework.UI;

[ExecuteInEditMode]
[RequireComponent(typeof(SortingGroup))]
public class LSortingOrderFromCanvas : MonoManualUpdate
{
	public Canvas parentCanvas;

	public bool ignoreParentLayer;

	public SortingGroup sortingGroup;

	public Canvas selfCanvas;

	[Range(-9f, 9f)]
	public int additionalOrderOffset;

	private int _lastParentLayer;

	private int _lastTargetOrder;

	private int _lastParentSortingLayerID;

	private bool _bHasCanvas;

	private bool _bHasSortingGroup;

	private GameObject _parentCanvasGO;

	private bool _isLayerOrderDirty;

	private bool _isLayerIDDirty;

	private bool _isParentLayerDirty;

	public override string ClassName => "LSortingOrderFromCanvas";

	public override int UpdateInterval { get; set; } = 1;

	protected override void OnEnable()
	{
		EnsureNativeFallbackDriver();
		if (parentCanvas == null && (bool)transform.parent)
		{
			parentCanvas = transform.parent.GetComponentInParent<Canvas>();
		}
		if (parentCanvas != null)
		{
			_parentCanvasGO = parentCanvas.gameObject;
		}
		if (sortingGroup == null)
		{
			sortingGroup = GetComponent<SortingGroup>();
		}
		_bHasSortingGroup = sortingGroup != null;
		if (selfCanvas == null)
		{
			selfCanvas = GetComponent<Canvas>();
		}
		_bHasCanvas = selfCanvas != null;
		if (!(parentCanvas == null) && (_bHasSortingGroup || _bHasCanvas))
		{
			if (CheckDirty())
			{
				CheckUpdate();
			}
			base.OnEnable();
			MarkDirty();
			UIManager.RegisterLSortingOrder(this);
		}
	}

	public void SetMarkDirty()
	{
		MarkDirty();
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		UIManager.UnregisterLSortingOrder(this);
	}

	private void OnDestroy()
	{
	}

	private void EnsureNativeFallbackDriver()
	{
		ManualUpdateNativeFallbackDriver.EnsureDriver<LSortingOrderFromCanvas, LSortingOrderFromCanvasFallbackDriver>(this);
	}

	internal void MonoUpdate()
	{
		if (!Macro._OPEN_MANUALUPDATE && !(parentCanvas == null) && (_bHasSortingGroup || _bHasCanvas))
		{
			_isLayerOrderDirty = parentCanvas.sortingOrder + additionalOrderOffset != _lastTargetOrder;
			_isLayerIDDirty = parentCanvas.sortingLayerID != _lastParentSortingLayerID;
			_isParentLayerDirty = !ignoreParentLayer && _parentCanvasGO.layer != _lastParentLayer;
			CheckUpdate();
		}
	}

	private void OnUpdate(float dt)
	{
		_ = Macro._OPEN_MANUALUPDATE;
	}

	public override void ManualUpdate()
	{
		CheckUpdate();
	}

	protected override bool CheckDirty()
	{
		if (parentCanvas == null || (!_bHasSortingGroup && !_bHasCanvas))
		{
			return false;
		}
		_isLayerOrderDirty = parentCanvas.sortingOrder + additionalOrderOffset != _lastTargetOrder;
		_isLayerIDDirty = parentCanvas.sortingLayerID != _lastParentSortingLayerID;
		_isParentLayerDirty = !ignoreParentLayer && _parentCanvasGO.layer != _lastParentLayer;
		if (!_isLayerOrderDirty && !_isLayerIDDirty)
		{
			return _isParentLayerDirty;
		}
		return true;
	}

	private Canvas GetParentCanvas(Transform trans)
	{
		if (trans == null)
		{
			return null;
		}
		if (trans.parent == null)
		{
			return null;
		}
		if (trans.parent.GetComponent<Canvas>() != null)
		{
			return trans.parent.GetComponent<Canvas>();
		}
		return GetParentCanvas(trans.parent);
	}

	private void OnTransformParentChanged()
	{
		if ((bool)transform.parent)
		{
			parentCanvas = GetParentCanvas(transform);
		}
		if (parentCanvas != null)
		{
			_parentCanvasGO = parentCanvas.gameObject;
		}
		_lastParentLayer = 0;
		_lastTargetOrder = 0;
		_lastParentSortingLayerID = 0;
		if (CheckDirty())
		{
			CheckUpdate();
		}
		MarkDirty();
	}

	private void OnTransformChildrenChanged()
	{
		if (!ignoreParentLayer)
		{
			MarkDirty();
		}
	}

	public void Refresh()
	{
		_lastParentLayer = 0;
		_lastTargetOrder = 0;
		_lastParentSortingLayerID = 0;
		if (CheckDirty())
		{
			CheckUpdate();
		}
	}

	private void CheckUpdate()
	{
		if (_isLayerOrderDirty)
		{
			int num = parentCanvas.sortingOrder + additionalOrderOffset;
			if (_lastTargetOrder != num)
			{
				if (_bHasSortingGroup)
				{
					sortingGroup.sortingOrder = num;
				}
				if (_bHasCanvas)
				{
					selfCanvas.sortingOrder = num;
				}
				_lastTargetOrder = num;
			}
		}
		if (_isLayerIDDirty)
		{
			if (_bHasSortingGroup)
			{
				sortingGroup.sortingLayerID = parentCanvas.sortingLayerID;
			}
			if (_bHasCanvas)
			{
				selfCanvas.sortingLayerID = parentCanvas.sortingLayerID;
			}
			_lastParentSortingLayerID = parentCanvas.sortingLayerID;
		}
		if (_isParentLayerDirty)
		{
			SetGameObjectLayer(transform, _parentCanvasGO.layer, recursively: true);
			_lastParentLayer = _parentCanvasGO.layer;
		}
	}

	private void SetGameObjectLayer(Transform node, int layer, bool recursively)
	{
		if (node == null)
		{
			return;
		}
		node.gameObject.layer = layer;
		if (recursively)
		{
			for (int i = 0; i < node.childCount; i++)
			{
				Transform child = node.GetChild(i);
				SetGameObjectLayer(child, layer, recursively: true);
			}
		}
	}
}
