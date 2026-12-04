using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace IQIGame.Rendering;

[ExecuteAlways]
public abstract class UIEffectBase : BaseMeshEffect, IMaterialModifier, IClippable
{
	public const string EffectShaderName = "UI/IQIGammaEffects";

	[SerializeField]
	[Tooltip("编辑器预览引用。运行时通过 GameRender.FindShader 获取项目已注册的 Shader。")]
	private Shader _effectShader;

	private static readonly int EffectRectId = Shader.PropertyToID("_EffectRect");

	private static readonly int SourceGeometryId = Shader.PropertyToID("_EffectSourceGeometry");

	private Vector4 _sourceGeometry = new Vector4(0f, 0f, 1f, 0f);

	private static readonly int OwnerId = Shader.PropertyToID("_UIEffectOwner");

	private readonly List<UIEffectBase> _effects = new List<UIEffectBase>();

	private readonly List<string> _knownKeywords = new List<string>();

	private Shader _renderShader;

	private bool _isGroupOwner;

	private bool _rendering;

	private bool _hasEffects;

	private Rect _expandedRect;

	private bool _hasExpandedBounds;

	private Mask _ownMask;

	private MaskableGraphic _maskable;

	private Material _material;

	private Material _lastDrawMaterial;

	private Vector4 _owner;

	private int _materialRevision;

	private int _lastDrawRevision;

	private bool _refresh = true;

	private RectMask2D _clipParent;

	private Rect _clipRect;

	private bool _validClip;

	public Shader EffectShader
	{
		get
		{
			return _effectShader;
		}
		set
		{
			if (!(_effectShader == value))
			{
				_effectShader = value;
				_refresh = true;
				if (graphic != null)
				{
					graphic.SetMaterialDirty();
					graphic.SetVerticesDirty();
				}
			}
		}
	}

	protected abstract string EffectKeyword { get; }

	protected abstract bool IsEffectEnabled { get; }

	RectTransform IClippable.rectTransform => (RectTransform)transform;

	protected abstract void ApplyEffectProperties(Material material);

	protected virtual bool UpdateEffectState()
	{
		return false;
	}

	protected virtual Rect ExpandEffectBounds(Rect rect)
	{
		return rect;
	}

	protected virtual void ModifyEffectMesh(VertexHelper vh)
	{
	}

	public void RequestRefresh()
	{
		_refresh = true;
	}

	internal void RefreshEffectGroup()
	{
		if (!(graphic == null))
		{
			GetComponents(_effects);
			UIEffectBase uIEffectBase = SelectOwner();
			if (!(uIEffectBase == null))
			{
				uIEffectBase._refresh = true;
				uIEffectBase.Refresh();
			}
		}
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		_refresh = true;
		if (graphic != null)
		{
			graphic.RegisterDirtyMaterialCallback(RequestRefresh);
			graphic.SetMaterialDirty();
		}
		Canvas.preWillRenderCanvases += Refresh;
		Refresh();
	}

	protected override void OnDisable()
	{
		Canvas.preWillRenderCanvases -= Refresh;
		if (graphic != null)
		{
			graphic.UnregisterDirtyMaterialCallback(RequestRefresh);
			graphic.SetMaterialDirty();
		}
		_rendering = false;
		RelinquishOwnership();
		base.OnDisable();
	}

	protected override void OnDestroy()
	{
		Canvas.preWillRenderCanvases -= Refresh;
		RelinquishOwnership();
		base.OnDestroy();
	}

	protected void LateUpdate()
	{
		Refresh();
	}

	protected override void OnRectTransformDimensionsChange()
	{
		base.OnRectTransformDimensionsChange();
		RequestRefresh();
	}

	protected override void OnTransformParentChanged()
	{
		base.OnTransformParentChanged();
		RecalculateClipping();
	}

	protected override void OnCanvasHierarchyChanged()
	{
		base.OnCanvasHierarchyChanged();
		RecalculateClipping();
	}

	protected override void OnDidApplyAnimationProperties()
	{
	}

	private UIEffectBase SelectOwner()
	{
		for (int i = 0; i < _effects.Count; i++)
		{
			UIEffectBase uIEffectBase = _effects.get_Item(i);
			if (uIEffectBase != null && uIEffectBase.IsActive())
			{
				return uIEffectBase;
			}
		}
		return null;
	}

	private bool IsKeywordActive(string keyword)
	{
		for (int i = 0; i < _effects.Count; i++)
		{
			UIEffectBase uIEffectBase = _effects.get_Item(i);
			if (uIEffectBase != null && uIEffectBase._rendering && uIEffectBase.EffectKeyword == keyword)
			{
				return true;
			}
		}
		return false;
	}

	private void RelinquishOwnership()
	{
		_isGroupOwner = false;
		_hasEffects = false;
		UnregisterClipper();
		ReleaseMaterial();
	}

	private void Refresh()
	{
		if (!IsActive() || graphic == null)
		{
			return;
		}
		bool refresh = _refresh;
		if (refresh)
		{
			GetComponents(_effects);
			for (int i = 0; i < _effects.Count; i++)
			{
				string effectKeyword = _effects.get_Item(i).EffectKeyword;
				if (!_knownKeywords.Contains(effectKeyword))
				{
					_knownKeywords.Add(effectKeyword);
				}
			}
			_ownMask = GetComponent<Mask>();
			_maskable = graphic as MaskableGraphic;
			_refresh = false;
		}
		if (SelectOwner() != this)
		{
			RelinquishOwnership();
			return;
		}
		bool flag = !_isGroupOwner;
		for (int j = 0; j < _effects.Count; j++)
		{
			UIEffectBase uIEffectBase = _effects.get_Item(j);
			if (uIEffectBase != null && uIEffectBase != this && uIEffectBase._isGroupOwner)
			{
				uIEffectBase.RelinquishOwnership();
			}
		}
		_isGroupOwner = true;
		Shader shader = _renderShader;
		if (shader == null)
		{
			shader = GameRender.Instance.FindShader("UI/IQIGammaEffects");
		}
		bool flag2 = flag || shader != _renderShader;
		if (shader != _renderShader && shader != null)
		{
			LocalKeyword[] keywords = shader.keywordSpace.keywords;
			for (int k = 0; k < keywords.Length; k++)
			{
				string text = keywords[k].name;
				if (text.StartsWith("IQI_UI_", StringComparison.Ordinal) && !_knownKeywords.Contains(text))
				{
					_knownKeywords.Add(text);
				}
			}
		}
		_renderShader = shader;
		bool flag3 = graphic.isActiveAndEnabled && IsSupportedMaterial(graphic.material) && (_ownMask == null || !_ownMask.IsActive());
		bool flag4 = false;
		bool flag5 = flag;
		Rect rect = (_expandedRect = graphic.rectTransform.rect);
		for (int l = 0; l < _effects.Count; l++)
		{
			UIEffectBase uIEffectBase2 = _effects.get_Item(l);
			if (!(uIEffectBase2 == null))
			{
				bool flag6 = flag3 && uIEffectBase2.IsActive() && uIEffectBase2.IsEffectEnabled;
				if (uIEffectBase2._rendering != flag6)
				{
					flag2 = true;
					flag5 = true;
				}
				uIEffectBase2._rendering = flag6;
				if (flag6)
				{
					flag4 = true;
					flag5 |= uIEffectBase2.UpdateEffectState();
					_expandedRect = uIEffectBase2.ExpandEffectBounds(_expandedRect);
				}
			}
		}
		flag2 |= flag4 != _hasEffects;
		_hasEffects = flag4;
		bool flag7 = _expandedRect != rect;
		bool flag8 = flag7 != _hasExpandedBounds;
		_hasExpandedBounds = flag7;
		if (flag2)
		{
			graphic.SetMaterialDirty();
		}
		if (flag2 | refresh | flag8)
		{
			RecalculateClipping();
		}
		if (flag5)
		{
			graphic.SetVerticesDirty();
		}
		if (!_hasEffects)
		{
			ReleaseMaterial();
		}
		else if (_material != null)
		{
			ApplyProperties(_material);
			SynchronizeDrawMaterial();
		}
	}

	private void SynchronizeDrawMaterial()
	{
		if (graphic.canvasRenderer.materialCount <= 0)
		{
			return;
		}
		Material material = graphic.canvasRenderer.GetMaterial(0);
		if (material != null && material != _material && material.shader == _renderShader && material.GetVector(OwnerId) == _owner)
		{
			if (material != _lastDrawMaterial || _materialRevision != _lastDrawRevision)
			{
				CopyToOwnedStencil(material);
				_lastDrawMaterial = material;
				_lastDrawRevision = _materialRevision;
			}
			ApplyProperties(material);
		}
	}

	private bool IsSupportedMaterial(Material source)
	{
		if (_renderShader == null || source == null || source.shader == null)
		{
			return false;
		}
		string text = source.shader.name;
		if (!(text == "UI/IQIGammaDefault") && !(text == "UI/Default"))
		{
			return text == "UI/IQIGammaEffects";
		}
		return true;
	}

	public Material GetModifiedMaterial(Material baseMaterial)
	{
		if (!IsActive() || !_isGroupOwner || !_hasEffects || !IsSupportedMaterial(baseMaterial))
		{
			return baseMaterial;
		}
		if (_material == null || _material.shader != _renderShader)
		{
			ReleaseMaterial();
			_material = new Material(_renderShader)
			{
				name = "UI Effects (Instance)",
				hideFlags = HideFlags.HideAndDontSave
			};
			uint instanceID = (uint)_material.GetInstanceID();
			_owner = new Vector4(instanceID & 0xFFFF, instanceID >> 16, 0f, 0f);
		}
		_material.CopyPropertiesFromMaterial(baseMaterial);
		if (!baseMaterial.HasProperty("_GammaBlendStrength"))
		{
			_material.SetFloat("_GammaBlendStrength", 0f);
		}
		_material.SetFloat("_UseSolidColorSentinel", (baseMaterial.shader.name == "UI/Default") ? 0f : 1f);
		ApplyProperties(_material);
		_materialRevision++;
		SynchronizeDrawMaterial();
		return _material;
	}

	private void ApplyProperties(Material targetMaterial)
	{
		targetMaterial.SetVector(OwnerId, _owner);
		for (int i = 0; i < _knownKeywords.Count; i++)
		{
			SetKeyword(targetMaterial, _knownKeywords.get_Item(i), IsKeywordActive(_knownKeywords.get_Item(i)));
		}
		Rect rect = graphic.rectTransform.rect;
		targetMaterial.SetVector(EffectRectId, new Vector4(rect.xMin, rect.yMin, rect.width, rect.height));
		targetMaterial.SetVector(SourceGeometryId, _sourceGeometry);
		for (int j = 0; j < _effects.Count; j++)
		{
			UIEffectBase uIEffectBase = _effects.get_Item(j);
			if (uIEffectBase != null && uIEffectBase._rendering)
			{
				uIEffectBase.ApplyEffectProperties(targetMaterial);
			}
		}
	}

	private static void SetKeyword(Material targetMaterial, string keyword, bool value)
	{
		if (targetMaterial.IsKeywordEnabled(keyword) != value)
		{
			if (value)
			{
				targetMaterial.EnableKeyword(keyword);
			}
			else
			{
				targetMaterial.DisableKeyword(keyword);
			}
		}
	}

	private void CopyToOwnedStencil(Material targetMaterial)
	{
		int value = targetMaterial.GetInt("_Stencil");
		int value2 = targetMaterial.GetInt("_StencilOp");
		int value3 = targetMaterial.GetInt("_StencilComp");
		int value4 = targetMaterial.GetInt("_StencilReadMask");
		int value5 = targetMaterial.GetInt("_StencilWriteMask");
		int value6 = targetMaterial.GetInt("_ColorMask");
		int value7 = targetMaterial.GetInt("_UseUIAlphaClip");
		bool value8 = targetMaterial.IsKeywordEnabled("UNITY_UI_ALPHACLIP");
		targetMaterial.CopyPropertiesFromMaterial(_material);
		targetMaterial.SetInt("_Stencil", value);
		targetMaterial.SetInt("_StencilOp", value2);
		targetMaterial.SetInt("_StencilComp", value3);
		targetMaterial.SetInt("_StencilReadMask", value4);
		targetMaterial.SetInt("_StencilWriteMask", value5);
		targetMaterial.SetInt("_ColorMask", value6);
		targetMaterial.SetInt("_UseUIAlphaClip", value7);
		SetKeyword(targetMaterial, "UNITY_UI_ALPHACLIP", value8);
	}

	private void ReleaseMaterial()
	{
		if (!(_material == null))
		{
			if (Application.isPlaying)
			{
				UnityEngine.Object.Destroy(_material);
			}
			else
			{
				UnityEngine.Object.DestroyImmediate(_material);
			}
			_material = null;
			_lastDrawMaterial = null;
		}
	}

	public sealed override void ModifyMesh(VertexHelper vh)
	{
		if (IsActive())
		{
			if (_isGroupOwner && _hasEffects)
			{
				PrepareEffectCoordinates(vh);
			}
			if (_rendering)
			{
				ModifyEffectMesh(vh);
			}
		}
	}

	private void PrepareEffectCoordinates(VertexHelper vh)
	{
		int currentVertCount = vh.currentVertCount;
		if (currentVertCount != 0)
		{
			UIVertex vertex = default;
			vh.PopulateUIVertex(ref vertex, 0);
			Vector2 vector = vertex.position;
			Vector2 vector2 = vector;
			for (int i = 1; i < currentVertCount; i++)
			{
				vh.PopulateUIVertex(ref vertex, i);
				Vector2 rhs = vertex.position;
				vector = Vector2.Min(vector, rhs);
				vector2 = Vector2.Max(vector2, rhs);
			}
			Vector2 vector3 = (vector + vector2) * 0.5f;
			float num = Mathf.Max(Mathf.Max(vector2.x - vector.x, vector2.y - vector.y), 1E-05f);
			_sourceGeometry = new Vector4(vector3.x, vector3.y, num, 0f);
			for (int j = 0; j < currentVertCount; j++)
			{
				vh.PopulateUIVertex(ref vertex, j);
				vertex.uv0.z = 0.5f + (vertex.position.x - vector3.x) / num;
				vertex.uv0.w = (vertex.position.y - vector3.y) / num;
				vh.SetUIVertex(vertex, j);
			}
			if (_material != null)
			{
				ApplyProperties(_material);
				SynchronizeDrawMaterial();
			}
		}
	}

	public void RecalculateClipping()
	{
		RectMask2D rectMask2D = null;
		if (IsActive() && _isGroupOwner && _hasExpandedBounds && _maskable != null && _maskable.isActiveAndEnabled && _maskable.maskable)
		{
			rectMask2D = MaskUtilities.GetRectMaskForClippable(this);
		}
		if (_clipParent != rectMask2D)
		{
			UnregisterClipper();
			_clipParent = rectMask2D;
		}
		if (_clipParent != null)
		{
			_clipParent.RemoveClippable(_maskable);
			_clipParent.AddClippable(this);
		}
	}

	private void UnregisterClipper()
	{
		Rect clipRect = _clipRect;
		bool validClip = _validClip;
		if (_clipParent != null)
		{
			_clipParent.RemoveClippable(this);
			if (_maskable != null)
			{
				_maskable.RecalculateClipping();
				if (_maskable.isActiveAndEnabled && _maskable.maskable && _clipParent.IsActive() && MaskUtilities.GetRectMaskForClippable(_maskable) == _clipParent)
				{
					_maskable.Cull(clipRect, validClip);
				}
			}
		}
		_clipParent = null;
		_validClip = false;
	}

	public void SetClipRect(Rect clipRect, bool validRect)
	{
		_clipRect = clipRect;
		_validClip = validRect;
		if (_maskable != null)
		{
			_maskable.SetClipRect(clipRect, validRect);
		}
	}

	public void Cull(Rect clipRect, bool validRect)
	{
		SetClipRect(clipRect, validRect);
		CorrectEffectCulling();
	}

	public void SetClipSoftness(Vector2 clipSoftness)
	{
		if (_maskable != null)
		{
			_maskable.SetClipSoftness(clipSoftness);
		}
		CorrectEffectCulling();
	}

	private void CorrectEffectCulling()
	{
		if (_isGroupOwner && _hasExpandedBounds && !(_maskable == null) && _maskable.maskable && !(graphic.canvas == null))
		{
			Vector2 min = _expandedRect.min;
			Vector2 max = _expandedRect.max;
			Matrix4x4 matrix4x = graphic.canvas.rootCanvas.transform.worldToLocalMatrix * transform.localToWorldMatrix;
			Vector3 lhs = matrix4x.MultiplyPoint3x4(new Vector3(min.x, min.y));
			Vector3 rhs = matrix4x.MultiplyPoint3x4(new Vector3(min.x, max.y));
			Vector3 lhs2 = matrix4x.MultiplyPoint3x4(new Vector3(max.x, max.y));
			Vector3 rhs2 = matrix4x.MultiplyPoint3x4(new Vector3(max.x, min.y));
			Vector3 vector = Vector3.Min(Vector3.Min(lhs, rhs), Vector3.Min(lhs2, rhs2));
			Vector3 vector2 = Vector3.Max(Vector3.Max(lhs, rhs), Vector3.Max(lhs2, rhs2));
			bool flag = !_validClip || !_clipRect.Overlaps(Rect.MinMaxRect(vector.x, vector.y, vector2.x, vector2.y), allowInverse: true);
			if (graphic.canvasRenderer.cull != flag)
			{
				graphic.canvasRenderer.cull = flag;
				_maskable.onCullStateChanged.Invoke(flag);
				graphic.OnCullingChanged();
			}
		}
	}
}
