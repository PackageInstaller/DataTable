using System.Collections.Generic;
using UnityEngine;

namespace IQIGame.Rendering;

[DisallowMultipleComponent]
[AddComponentMenu("IQIGame/Rendering/UI Camera Skinned Renderer Adapter")]
public sealed class UICameraSkinnedRendererAdapter : MonoBehaviour
{
	private sealed class RendererEntry
	{
		public readonly SkinnedMeshRenderer Source;

		private readonly bool _sourceForceRenderingOff;

		private readonly Mesh _bakedMesh;

		private readonly List<Material> _materials = new List<Material>();

		private readonly List<Color32> _colors = new List<Color32>();

		private readonly List<UICameraSkinnedRendererGraphic> _graphics = new List<UICameraSkinnedRendererGraphic>();

		public RendererEntry(SkinnedMeshRenderer source)
		{
			Source = source;
			if (source != null)
			{
				_sourceForceRenderingOff = source.forceRenderingOff;
				_bakedMesh = new Mesh
				{
					name = "UI Skinned Bake",
					hideFlags = HideFlags.DontSave
				};
				_bakedMesh.MarkDynamic();
			}
		}

		public void Update(float alpha)
		{
			if (Source == null)
			{
				return;
			}
			Canvas componentInParent = Source.GetComponentInParent<Canvas>();
			if (!(componentInParent != null) || !(Source.sharedMesh != null) || !Source.enabled || !Source.gameObject.activeInHierarchy || _sourceForceRenderingOff)
			{
				SetGraphicsEnabled(value: false);
				Source.forceRenderingOff = _sourceForceRenderingOff;
				return;
			}
			Source.GetSharedMaterials(_materials);
			while (_graphics.Count > _materials.Count)
			{
				int index = _graphics.Count - 1;
				DestroyGraphic(_graphics.get_Item(index));
				_graphics.RemoveAt(index);
			}
			while (_graphics.Count < _materials.Count)
			{
				GameObject gameObject = new GameObject("UI Skinned Submesh", typeof(RectTransform), typeof(CanvasRenderer));
				gameObject.hideFlags = HideFlags.DontSave;
				gameObject.transform.SetParent(Source.transform, worldPositionStays: false);
				RectTransform rectTransform = (RectTransform)gameObject.transform;
				RectTransform rectTransform2 = Source.transform as RectTransform;
				Vector2 anchorMin = (rectTransform.anchorMax = ((rectTransform2 != null) ? rectTransform2.pivot : Vector2.zero));
				rectTransform.anchorMin = anchorMin;
				rectTransform.localPosition = Vector3.zero;
				rectTransform.localRotation = Quaternion.identity;
				rectTransform.localScale = Vector3.one;
				UICameraSkinnedRendererGraphic uICameraSkinnedRendererGraphic = gameObject.AddComponent<UICameraSkinnedRendererGraphic>();
				uICameraSkinnedRendererGraphic.raycastTarget = false;
				_graphics.Add(uICameraSkinnedRendererGraphic);
			}
			Source.forceRenderingOff = true;
			Source.BakeMesh(_bakedMesh, useScale: true);
			_bakedMesh.GetColors(_colors);
			if (_colors.Count == 0)
			{
				for (int i = 0; i < _bakedMesh.vertexCount; i++)
				{
					_colors.Add(new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue));
				}
				_bakedMesh.SetColors(_colors);
			}
			if ((componentInParent.additionalShaderChannels & (AdditionalCanvasShaderChannels.Normal | AdditionalCanvasShaderChannels.Tangent)) != (AdditionalCanvasShaderChannels.Normal | AdditionalCanvasShaderChannels.Tangent))
			{
				componentInParent.additionalShaderChannels |= AdditionalCanvasShaderChannels.Normal | AdditionalCanvasShaderChannels.Tangent;
			}
			Canvas rootCanvas = componentInParent.rootCanvas;
			if ((rootCanvas.additionalShaderChannels & (AdditionalCanvasShaderChannels.Normal | AdditionalCanvasShaderChannels.Tangent)) != (AdditionalCanvasShaderChannels.Normal | AdditionalCanvasShaderChannels.Tangent))
			{
				rootCanvas.additionalShaderChannels |= AdditionalCanvasShaderChannels.Normal | AdditionalCanvasShaderChannels.Tangent;
			}
			for (int j = 0; j < _graphics.Count; j++)
			{
				UICameraSkinnedRendererGraphic uICameraSkinnedRendererGraphic2 = _graphics.get_Item(j);
				uICameraSkinnedRendererGraphic2.gameObject.layer = Source.gameObject.layer;
				uICameraSkinnedRendererGraphic2.enabled = _materials.get_Item(j) != null && _bakedMesh.subMeshCount > 0;
				if (uICameraSkinnedRendererGraphic2.enabled)
				{
					uICameraSkinnedRendererGraphic2.material = _materials.get_Item(j);
					uICameraSkinnedRendererGraphic2.SetMesh(_bakedMesh, Mathf.Min(j, _bakedMesh.subMeshCount - 1));
					uICameraSkinnedRendererGraphic2.canvasRenderer.SetAlpha(alpha);
				}
			}
		}

		public void SetAlpha(float alpha)
		{
			for (int i = 0; i < _graphics.Count; i++)
			{
				if (_graphics.get_Item(i) != null)
				{
					_graphics.get_Item(i).canvasRenderer.SetAlpha(alpha);
				}
			}
		}

		private void SetGraphicsEnabled(bool value)
		{
			for (int i = 0; i < _graphics.Count; i++)
			{
				if (_graphics.get_Item(i) != null)
				{
					_graphics.get_Item(i).enabled = value;
				}
			}
		}

		public void Dispose()
		{
			for (int i = 0; i < _graphics.Count; i++)
			{
				DestroyGraphic(_graphics.get_Item(i));
			}
			_graphics.Clear();
			if (Source != null)
			{
				Source.forceRenderingOff = _sourceForceRenderingOff;
			}
			if (_bakedMesh != null)
			{
				Object.Destroy(_bakedMesh);
			}
		}

		private static void DestroyGraphic(UICameraSkinnedRendererGraphic graphic)
		{
			if (graphic != null)
			{
				graphic.gameObject.SetActive(value: false);
				Object.Destroy(graphic.gameObject);
			}
		}
	}

	[Header("References")]
	[Tooltip("用于提供 UI Layer 的 Canvas。为空时自动查找父级 Canvas；绘制顺序始终由模型实际所在的 Canvas 和节点层级决定。")]
	[SerializeField]
	private Canvas _targetCanvas;

	[Tooltip("需要由 UI Camera 渲染的 SkinnedMeshRenderer。")]
	[SerializeField]
	private SkinnedMeshRenderer[] _renderers;

	[Tooltip("控制这些 SkinnedMeshRenderer 的 Animator。为空时自动从子节点查找。")]
	[SerializeField]
	private Animator _animator;

	[Tooltip("启用后会在刷新时自动收集所有子节点 SkinnedMeshRenderer。")]
	[SerializeField]
	private bool _autoCollectRenderers = true;

	[SerializeField]
	[HideInInspector]
	private int _sortingOrderOffset = 1;

	[Header("UGUI Rendering")]
	[Tooltip("将 Renderer 所在 GameObject 设置为目标 Canvas 的 Layer。")]
	[SerializeField]
	private bool _applyCanvasLayer = true;

	[Tooltip("运行时同步目标 Canvas 的 Layer。UGUI 排序始终自动跟随实际 Canvas 和节点层级。")]
	[SerializeField]
	private bool _syncCanvasSorting = true;

	[Header("Transparency")]
	[Tooltip("组件自身的透明度乘数。可通过 Alpha 属性或 SetAlpha 方法供 DOTween 动画控制。")]
	[Range(0f, 1f)]
	[SerializeField]
	private float _alpha = 1f;

	[Header("Skinned Mesh Culling")]
	[Tooltip("强制 SkinnedMeshRenderer 在离屏时继续更新蒙皮。适合少量 UI 模型，但会增加 CPU/GPU 开销。")]
	[SerializeField]
	private bool _updateWhenOffscreen = true;

	[Tooltip("强制 Animator 始终更新，避免 UI Camera 视锥变化导致动画停止。")]
	[SerializeField]
	private bool _forceAnimatorAlwaysAnimate = true;

	[Tooltip("运行时扩展 localBounds，降低薄片网格和骨骼动画被错误剔除的概率。不会修改源 Mesh。")]
	[SerializeField]
	private bool _expandLocalBounds = true;

	[Min(1f)]
	[SerializeField]
	private float _localBoundsScale = 1.2f;

	[Tooltip("localBounds 每个轴的最小半径，用于处理纸张等接近零厚度的网格。")]
	[SerializeField]
	private Vector3 _minimumLocalBoundsExtents = new Vector3(0.01f, 0.01f, 0.01f);

	[Header("Diagnostics")]
	[SerializeField]
	private bool _logWarnings = true;

	private Canvas _resolvedCanvas;

	private SkinnedMeshRenderer[] _boundsCacheRenderers;

	private Bounds[] _sourceLocalBounds;

	private readonly List<RendererEntry> _entries = new List<RendererEntry>();

	private bool _refreshing;

	public Canvas TargetCanvas => _resolvedCanvas;

	public int SortingOrderOffset => _sortingOrderOffset;

	public float Alpha
	{
		get
		{
			return _alpha;
		}
		set
		{
			float num = Mathf.Clamp01(value);
			if (!Mathf.Approximately(_alpha, num))
			{
				_alpha = num;
				ApplyTransparency();
			}
		}
	}

	private void Reset()
	{
		_targetCanvas = GetComponentInParent<Canvas>();
		_renderers = GetComponentsInChildren<SkinnedMeshRenderer>(includeInactive: true);
		_animator = GetComponentInChildren<Animator>(includeInactive: true);
	}

	private void OnEnable()
	{
		Refresh();
		Canvas.preWillRenderCanvases += UpdateCanvasRendering;
	}

	private void UpdateCanvasRendering()
	{
		if (!isActiveAndEnabled || _refreshing)
		{
			return;
		}
		if (_syncCanvasSorting)
		{
			_resolvedCanvas = ResolveCanvas();
			ApplyCanvasLayer();
		}
		_refreshing = true;
		try
		{
			for (int i = 0; i < _entries.Count; i++)
			{
				_entries.get_Item(i).Update(_alpha);
			}
		}
		finally
		{
			_refreshing = false;
		}
	}

	private void OnDisable()
	{
		Canvas.preWillRenderCanvases -= UpdateCanvasRendering;
		ReleaseGraphics();
	}

	private void OnTransformParentChanged()
	{
		Refresh();
	}

	private void OnTransformChildrenChanged()
	{
		if (_autoCollectRenderers)
		{
			Refresh();
		}
	}

	private void OnValidate()
	{
		_alpha = Mathf.Clamp01(_alpha);
		_localBoundsScale = Mathf.Max(1f, _localBoundsScale);
		_minimumLocalBoundsExtents.x = Mathf.Max(0f, _minimumLocalBoundsExtents.x);
		_minimumLocalBoundsExtents.y = Mathf.Max(0f, _minimumLocalBoundsExtents.y);
		_minimumLocalBoundsExtents.z = Mathf.Max(0f, _minimumLocalBoundsExtents.z);
	}

	public void Refresh()
	{
		if (!isActiveAndEnabled || _refreshing)
		{
			return;
		}
		_refreshing = true;
		try
		{
			_resolvedCanvas = ResolveCanvas();
			if (_autoCollectRenderers || _renderers == null || _renderers.Length == 0)
			{
				_renderers = GetComponentsInChildren<SkinnedMeshRenderer>(includeInactive: true);
			}
			if (_animator == null)
			{
				_animator = GetComponentInChildren<Animator>(includeInactive: true);
			}
			CacheSourceLocalBounds();
			ApplySkinnedMeshSettings();
			RefreshGraphics();
			ApplyCanvasLayer();
			for (int i = 0; i < _entries.Count; i++)
			{
				_entries.get_Item(i).Update(_alpha);
			}
			ValidateConfiguration();
		}
		finally
		{
			_refreshing = false;
		}
	}

	public void SetTargetCanvas(Canvas canvas)
	{
		_targetCanvas = canvas;
		Refresh();
	}

	public void SetSortingOrderOffset(int offset)
	{
		if (_sortingOrderOffset != offset)
		{
			_sortingOrderOffset = offset;
		}
	}

	public void SetAlpha(float alpha)
	{
		Alpha = alpha;
	}

	private Canvas ResolveCanvas()
	{
		if (!(_targetCanvas != null))
		{
			return GetComponentInParent<Canvas>();
		}
		return _targetCanvas;
	}

	private void ApplySkinnedMeshSettings()
	{
		if (_forceAnimatorAlwaysAnimate && _animator != null)
		{
			_animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
		}
		if (_renderers == null)
		{
			return;
		}
		for (int i = 0; i < _renderers.Length; i++)
		{
			SkinnedMeshRenderer skinnedMeshRenderer = _renderers[i];
			if (skinnedMeshRenderer == null)
			{
				continue;
			}
			skinnedMeshRenderer.updateWhenOffscreen = _updateWhenOffscreen;
			if (_sourceLocalBounds != null && i < _sourceLocalBounds.Length)
			{
				Bounds localBounds = _sourceLocalBounds[i];
				if (_expandLocalBounds)
				{
					Vector3 extents = localBounds.extents;
					extents.x = Mathf.Max(extents.x * _localBoundsScale, _minimumLocalBoundsExtents.x);
					extents.y = Mathf.Max(extents.y * _localBoundsScale, _minimumLocalBoundsExtents.y);
					extents.z = Mathf.Max(extents.z * _localBoundsScale, _minimumLocalBoundsExtents.z);
					localBounds.extents = extents;
				}
				skinnedMeshRenderer.localBounds = localBounds;
			}
		}
	}

	private void ApplyCanvasLayer()
	{
		if (!_applyCanvasLayer || _resolvedCanvas == null || _renderers == null)
		{
			return;
		}
		int layer = _resolvedCanvas.gameObject.layer;
		for (int i = 0; i < _renderers.Length; i++)
		{
			if (_renderers[i] != null && _renderers[i].gameObject.layer != layer)
			{
				_renderers[i].gameObject.layer = layer;
			}
		}
	}

	private void RefreshGraphics()
	{
		int num = ((_renderers != null) ? _renderers.Length : 0);
		bool flag = num == _entries.Count;
		int num2 = 0;
		while (flag && num2 < num)
		{
			flag = _entries.get_Item(num2).Source == _renderers[num2];
			num2++;
		}
		if (!flag)
		{
			ReleaseGraphics();
			for (int i = 0; i < num; i++)
			{
				_entries.Add(new RendererEntry(_renderers[i]));
			}
		}
	}

	private void ReleaseGraphics()
	{
		for (int i = 0; i < _entries.Count; i++)
		{
			_entries.get_Item(i).Dispose();
		}
		_entries.Clear();
	}

	private void ApplyTransparency()
	{
		for (int i = 0; i < _entries.Count; i++)
		{
			_entries.get_Item(i).SetAlpha(_alpha);
		}
	}

	private void CacheSourceLocalBounds()
	{
		if (IsBoundsCacheValid())
		{
			return;
		}
		int num = ((_renderers != null) ? _renderers.Length : 0);
		_boundsCacheRenderers = new SkinnedMeshRenderer[num];
		_sourceLocalBounds = new Bounds[num];
		for (int i = 0; i < num; i++)
		{
			SkinnedMeshRenderer skinnedMeshRenderer = _renderers[i];
			_boundsCacheRenderers[i] = skinnedMeshRenderer;
			if (skinnedMeshRenderer != null)
			{
				_sourceLocalBounds[i] = skinnedMeshRenderer.localBounds;
			}
		}
	}

	private bool IsBoundsCacheValid()
	{
		if (_renderers == null || _boundsCacheRenderers == null || _sourceLocalBounds == null || _boundsCacheRenderers.Length != _renderers.Length || _sourceLocalBounds.Length != _renderers.Length)
		{
			return false;
		}
		for (int i = 0; i < _renderers.Length; i++)
		{
			if (_boundsCacheRenderers[i] != _renderers[i])
			{
				return false;
			}
		}
		return true;
	}

	private void ValidateConfiguration()
	{
		if (!_logWarnings)
		{
			return;
		}
		if (_resolvedCanvas == null)
		{
			Debug.LogWarning("UI Camera Skinned Renderer Adapter 找不到目标 Canvas。", this);
			return;
		}
		if (_resolvedCanvas.renderMode == RenderMode.ScreenSpaceCamera && _resolvedCanvas.worldCamera == null)
		{
			Debug.LogWarning("目标 Canvas 是 Screen Space Camera，但没有设置 World Camera。", this);
		}
		if (_renderers == null || _renderers.Length == 0)
		{
			Debug.LogWarning("UI Camera Skinned Renderer Adapter 没有找到 SkinnedMeshRenderer。", this);
		}
	}
}
