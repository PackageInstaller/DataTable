using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using SoftMasking;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Sprites;
using UnityEngine.UI;

namespace Lens.Framework.UI;

public class LRendererGroupSoftMask : UIBehaviour
{
	[Serializable]
	[Flags]
	public enum Errors
	{
		NoError = 0,
		UnsupportedShaders = 1,
		NestedMasks = 2,
		TightPackedSprite = 4,
		AlphaSplitSprite = 8,
		UnsupportedImageType = 0x10,
		UnreadableTexture = 0x20,
		UnreadableRenderTexture = 0x40
	}

	private struct MaterialParameters
	{
		private static class SoftMask_ShaderPropertyID
		{
			public static readonly int SoftMask_Rect = Shader.PropertyToID("_SoftMask_Rect");

			public static readonly int SoftMask_UVRect = Shader.PropertyToID("_SoftMask_UVRect");

			public static readonly int SoftMask_WorldToMask = Shader.PropertyToID("_SoftMask_WorldToMask");

			public static readonly int SoftMask_BorderRect = Shader.PropertyToID("_SoftMask_BorderRect");

			public static readonly int SoftMask_UVBorderRect = Shader.PropertyToID("_SoftMask_UVBorderRect");

			public static readonly int SoftMask_TileRepeat = Shader.PropertyToID("_SoftMask_TileRepeat");

			public static readonly int SoftMask_SDFParam = Shader.PropertyToID("_SoftMask_SDFParam");

			public static readonly int SoftMask0 = Shader.PropertyToID("_SoftMask0");

			public static readonly int SoftMask1 = Shader.PropertyToID("_SoftMask1");

			public static readonly int SoftMask2 = Shader.PropertyToID("_SoftMask2");

			public static readonly int SoftMask3 = Shader.PropertyToID("_SoftMask3");

			public static readonly int SoftMask_Rects = Shader.PropertyToID("_SoftMask_Rects");

			public static readonly int SoftMask_UVRects = Shader.PropertyToID("_SoftMask_UVRects");

			public static readonly int SoftMask_WorldToMasks = Shader.PropertyToID("_SoftMask_WorldToMasks");

			public static readonly int SoftMask_SDFParams = Shader.PropertyToID("_SoftMask_SDFParams");

			public static readonly int SoftMask_Depth = Shader.PropertyToID("_SoftMask_Depth");

			public static readonly int SoftMask_UIST = Shader.PropertyToID("_SoftMask_UIST");

			public static readonly int SoftMask_Effect = Shader.PropertyToID("_SoftMask_Effect");
		}

		public Vector4 maskRect;

		public Vector4[] maskRects;

		public Vector4 maskBorder;

		public Vector4 maskRectUV;

		public Vector4[] maskRectUVs;

		public Vector4 maskBorderUV;

		public Vector2 tileRepeat;

		public Matrix4x4 worldToMask;

		public Matrix4x4[] worldToMasks;

		public Texture texture;

		public Texture[] textures;

		public float sdfParam;

		public float[] sdfParams;

		public int depth;

		public Vector4 rectTransformST;

		private Texture activeTexture
		{
			get
			{
				if (!texture)
				{
					return Texture2D.whiteTexture;
				}
				return texture;
			}
		}

		private Texture activeTexture0
		{
			get
			{
				if (!textures[0])
				{
					return Texture2D.whiteTexture;
				}
				return textures[0];
			}
		}

		private Texture activeTexture1
		{
			get
			{
				if (!textures[1])
				{
					return Texture2D.whiteTexture;
				}
				return textures[1];
			}
		}

		private Texture activeTexture2
		{
			get
			{
				if (!textures[2])
				{
					return Texture2D.whiteTexture;
				}
				return textures[2];
			}
		}

		private Texture activeTexture3
		{
			get
			{
				if (!textures[3])
				{
					return Texture2D.whiteTexture;
				}
				return textures[3];
			}
		}

		public void Apply(Material mat)
		{
			mat.SetFloat(SoftMask_ShaderPropertyID.SoftMask_Depth, depth);
			mat.SetTexture(SoftMask_ShaderPropertyID.SoftMask0, activeTexture0);
			mat.SetVectorArray(SoftMask_ShaderPropertyID.SoftMask_Rects, maskRects);
			mat.SetVectorArray(SoftMask_ShaderPropertyID.SoftMask_UVRects, maskRectUVs);
			mat.SetMatrixArray(SoftMask_ShaderPropertyID.SoftMask_WorldToMasks, worldToMasks);
			mat.SetFloatArray(SoftMask_ShaderPropertyID.SoftMask_SDFParams, sdfParams);
			mat.SetVector(SoftMask_ShaderPropertyID.SoftMask_UIST, rectTransformST);
			mat.SetFloat(SoftMask_ShaderPropertyID.SoftMask_Effect, 1f);
		}

		public void Reset(Material mat)
		{
			if (!(mat == null))
			{
				mat.SetFloat(SoftMask_ShaderPropertyID.SoftMask_Depth, -1f);
				rectTransformST = new Vector4(1f, 1f, 0f, 0f);
				mat.SetVector(SoftMask_ShaderPropertyID.SoftMask_UIST, rectTransformST);
				mat.SetFloat(SoftMask_ShaderPropertyID.SoftMask_Effect, 0f);
			}
		}

		public void Apply(MaterialPropertyBlock block)
		{
			block.SetFloat(SoftMask_ShaderPropertyID.SoftMask_Depth, depth);
			block.SetTexture(SoftMask_ShaderPropertyID.SoftMask0, activeTexture0);
			block.SetVectorArray(SoftMask_ShaderPropertyID.SoftMask_Rects, maskRects);
			block.SetVectorArray(SoftMask_ShaderPropertyID.SoftMask_UVRects, maskRectUVs);
			block.SetMatrixArray(SoftMask_ShaderPropertyID.SoftMask_WorldToMasks, worldToMasks);
			block.SetFloatArray(SoftMask_ShaderPropertyID.SoftMask_SDFParams, sdfParams);
			block.SetVector(SoftMask_ShaderPropertyID.SoftMask_UIST, rectTransformST);
			block.SetFloat(SoftMask_ShaderPropertyID.SoftMask_Effect, 1f);
		}

		public void Reset(MaterialPropertyBlock block)
		{
			block.SetFloat(SoftMask_ShaderPropertyID.SoftMask_Depth, -1f);
			block.SetVector(SoftMask_ShaderPropertyID.SoftMask_UIST, new Vector4(1f, 1f, 0f, 0f));
			block.SetFloat(SoftMask_ShaderPropertyID.SoftMask_Effect, 0f);
		}
	}

	private struct SourceParameters
	{
		public Image image;

		public Sprite sprite;

		public float spritePixelsPerUnit;

		public Texture texture;

		public Rect textureUVRect;
	}

	private static class Mathr
	{
		public static Vector4 ToVector(Rect r)
		{
			return new Vector4(r.xMin, r.yMin, r.xMax, r.yMax);
		}

		public static Vector4 Div(Vector4 v, Vector2 s)
		{
			return new Vector4(v.x / s.x, v.y / s.y, v.z / s.x, v.w / s.y);
		}

		public static Vector2 Div(Vector2 v, Vector2 s)
		{
			return new Vector2(v.x / s.x, v.y / s.y);
		}

		public static Vector4 Mul(Vector4 v, Vector2 s)
		{
			return new Vector4(v.x * s.x, v.y * s.y, v.z * s.x, v.w * s.y);
		}

		public static Vector2 Size(Vector4 r)
		{
			return new Vector2(r.z - r.x, r.w - r.y);
		}

		public static Vector4 ApplyBorder(Vector4 v, Vector4 b)
		{
			return new Vector4(v.x + b.x, v.y + b.y, v.z - b.z, v.w - b.w);
		}

		private static Vector2 Min(Vector4 r)
		{
			return new Vector2(r.x, r.y);
		}

		private static Vector2 Max(Vector4 r)
		{
			return new Vector2(r.z, r.w);
		}

		public static Vector2 Remap(Vector2 c, Vector4 from, Vector4 to)
		{
			Vector2 s = Max(from) - Min(from);
			Vector2 b = Max(to) - Min(to);
			return Vector2.Scale(Div(c - Min(from), s), b) + Min(to);
		}

		public static bool Inside(Vector2 v, Vector4 r)
		{
			if (v.x >= r.x && v.y >= r.y && v.x <= r.z)
			{
				return v.y <= r.w;
			}
			return false;
		}
	}

	[StructLayout(LayoutKind.Sequential, Size = 1)]
	private struct Diagnostics
	{
		public static Errors CheckSprite(Sprite sprite)
		{
			Errors errors = Errors.NoError;
			if (!sprite)
			{
				return errors;
			}
			if (sprite.packed && sprite.packingMode == SpritePackingMode.Tight)
			{
				errors |= Errors.TightPackedSprite;
			}
			if ((bool)sprite.associatedAlphaSplitTexture)
			{
				errors |= Errors.AlphaSplitSprite;
			}
			return errors;
		}
	}

	private MaterialParameters _parameters;

	private SoftMask _softMask;

	private bool m_RenderersDirty = true;

	private List<Renderer> m_Renderers = new List<Renderer>();

	private readonly HashSet<Material> m_KeywordMaterials = new HashSet<Material>();

	private readonly HashSet<Material> m_DirectMaterials = new HashSet<Material>();

	private static readonly Dictionary<Material, List<LRendererGroupSoftMask>> s_DirectMaterialOwners = new Dictionary<Material, List<LRendererGroupSoftMask>>();

	private static readonly HashSet<Material> s_SeenMaterials = new HashSet<Material>();

	private static readonly List<Material> s_TempReleaseMaterials = new List<Material>();

	private static List<Renderer> s_TempList_Rdr = new List<Renderer>();

	[SerializeField]
	private bool m_UsePropertyBlock = true;

	private static MaterialPropertyBlock s_PropertyBlock;

	private RectTransform _maskTransform;

	private Graphic _graphic;

	private Canvas _canvas;

	public static int MaxDepth = 4;

	private Texture[] textures = new Texture[MaxDepth];

	private Vector4[] maskRects = new Vector4[MaxDepth];

	private Vector4[] maskRectUVs = new Vector4[MaxDepth];

	private Matrix4x4[] worldToMasks = new Matrix4x4[MaxDepth];

	private float[] sdfParams = new float[MaxDepth];

	[SerializeField]
	[Range(0f, 1f)]
	private float _sdfParam;

	private bool _dirty = true;

	private bool _graphicDirty = true;

	private bool _transformDirty = true;

	private int _lastUpdateFrame = -1;

	private bool _transformCacheInitialized;

	private Transform _trackedRootCanvasTransform;

	private Vector3 _lastMaskPosition;

	private Quaternion _lastMaskRotation;

	private Vector3 _lastMaskScale;

	private Vector3 _lastRootPosition;

	private Quaternion _lastRootRotation;

	private Vector3 _lastRootScale;

	private static readonly Rect DefaultUVRect = new Rect(0f, 0f, 1f, 1f);

	public static bool m_OnWillRenderOpt = true;

	private const float DefaultPixelsPerUnit = 100f;

	public List<Renderer> Renderers
	{
		get
		{
			if (m_RenderersDirty)
			{
				CollectRenderersInChildren();
				m_RenderersDirty = false;
			}
			return m_Renderers;
		}
	}

	public float sdfParam
	{
		get
		{
			return _sdfParam;
		}
		set
		{
			if (_sdfParam != value)
			{
				Set(ref _sdfParam, value);
			}
		}
	}

	private RectTransform maskTransform
	{
		get
		{
			if (!_maskTransform)
			{
				return GetComponent<RectTransform>();
			}
			return _maskTransform;
		}
	}

	private Canvas canvas
	{
		get
		{
			if (!_canvas)
			{
				return _canvas = NearestEnabledCanvas();
			}
			return _canvas;
		}
	}

	private bool isBasedOnGraphic => true;

	public bool isMaskingEnabled
	{
		get
		{
			if (isActiveAndEnabled)
			{
				return canvas;
			}
			return false;
		}
	}

	private static T Touch<T>(T obj)
	{
		return obj;
	}

	protected override void Awake()
	{
		base.Awake();
		if (m_OnWillRenderOpt)
		{
			MarkAllDirty();
		}
		else
		{
			CollectRenderersInChildren();
		}
	}

	private void RegisterSoftMask()
	{
		if (_softMask == null)
		{
			TryGetComponent<SoftMask>(out _softMask);
		}
		_softMask.RegisterSoftMask(() =>
		{
			CollectRenderersInChildren();
			GetSoftMaskParameters();
			GetRootCanvasTransform();
			ApplyValues();
		});
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		if (m_OnWillRenderOpt)
		{
			MarkAllDirty();
		}
		SubscribeOnWillRenderCanvases();
	}

	private void UpdateMaskParameters()
	{
		bool renderersDirty;
		int num;
		if (m_OnWillRenderOpt)
		{
			renderersDirty = m_RenderersDirty;
			if (renderersDirty)
			{
				CollectRenderersInChildren();
				m_RenderersDirty = false;
			}
			FindGraphic();
			if (!_dirty && !_graphicDirty)
			{
				num = (_transformDirty ? 1 : 0);
				if (num == 0)
				{
					goto IL_004e;
				}
			}
			else
			{
				num = 1;
			}
			if (isMaskingEnabled)
			{
				CalculateMaskParameters();
			}
			goto IL_004e;
		}
		CollectRenderersInChildren();
		FindGraphic();
		if (isMaskingEnabled)
		{
			CalculateMaskParameters();
		}
		GetRootCanvasTransform();
		ApplyValues();
		return;
		IL_004e:
		if (num != 0)
		{
			GetRootCanvasTransform();
		}
		if (((uint)num | (renderersDirty ? 1u : 0u)) != 0)
		{
			ApplyValues();
		}
		_dirty = false;
		_graphicDirty = false;
		_transformDirty = false;
		CacheTransformState();
	}

	protected override void OnCanvasHierarchyChanged()
	{
		base.OnCanvasHierarchyChanged();
		if (m_OnWillRenderOpt)
		{
			_canvas = null;
			MarkAllDirty();
		}
		else
		{
			UpdateMaskParameters();
		}
	}

	protected override void OnRectTransformDimensionsChange()
	{
		base.OnRectTransformDimensionsChange();
		MarkParametersDirty();
	}

	protected override void OnTransformParentChanged()
	{
		base.OnTransformParentChanged();
		_canvas = null;
		MarkAllDirty();
	}

	private void SubscribeOnWillRenderCanvases()
	{
		Touch(CanvasUpdateRegistry.instance);
		Canvas.willRenderCanvases += OnWillRenderCanvases;
	}

	private void UnsubscribeFromWillRenderCanvases()
	{
		Canvas.willRenderCanvases -= OnWillRenderCanvases;
	}

	private void OnWillRenderCanvases()
	{
		if (m_OnWillRenderOpt)
		{
			if (!isActiveAndEnabled || !isMaskingEnabled || _lastUpdateFrame == Time.frameCount)
			{
				return;
			}
			UpdateTransformDirtyState();
			if (!_dirty && !_graphicDirty && !_transformDirty && !m_RenderersDirty)
			{
				return;
			}
			_lastUpdateFrame = Time.frameCount;
		}
		UpdateMaskParameters();
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		UnsubscribeFromWillRenderCanvases();
		ResetValues();
		if (m_OnWillRenderOpt)
		{
			_lastUpdateFrame = -1;
			_transformCacheInitialized = false;
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		ResetValues();
	}

	public void ApplyValues()
	{
		if (_parameters.maskRects == null)
		{
			return;
		}
		if (m_UsePropertyBlock)
		{
			ReleaseDirectMaterials();
			if (s_PropertyBlock == null)
			{
				s_PropertyBlock = new MaterialPropertyBlock();
			}
			s_SeenMaterials.Clear();
			foreach (Renderer renderer in Renderers)
			{
				if (renderer == null)
				{
					m_RenderersDirty = true;
				}
				else if (!(renderer.sharedMaterial == null))
				{
					AcquireSoftMaskKeyword(renderer.sharedMaterial);
					s_SeenMaterials.Add(renderer.sharedMaterial);
					renderer.AZGetPropertyBlock("LRendererGroupSoftMask", s_PropertyBlock);
					_parameters.Apply(s_PropertyBlock);
					renderer.AZSetPropertyBlock("LRendererGroupSoftMask", s_PropertyBlock);
				}
			}
			ReleaseSoftMaskKeywordsNotIn(s_SeenMaterials);
			s_SeenMaterials.Clear();
			return;
		}
		s_SeenMaterials.Clear();
		foreach (Renderer renderer2 in Renderers)
		{
			if (renderer2 == null)
			{
				m_RenderersDirty = true;
			}
			else if (renderer2.sharedMaterial != null)
			{
				AcquireSoftMaskKeyword(renderer2.sharedMaterial);
				s_SeenMaterials.Add(renderer2.sharedMaterial);
				ApplyDirectMaterial(renderer2.sharedMaterial);
			}
		}
		ReleaseSoftMaskKeywordsNotIn(s_SeenMaterials);
		s_SeenMaterials.Clear();
	}

	public void ResetValues()
	{
		ReleaseDirectMaterials();
		ReleaseSoftMaskKeywords();
		if (Renderers.Count <= 0 || !m_UsePropertyBlock)
		{
			return;
		}
		if (s_PropertyBlock == null)
		{
			s_PropertyBlock = new MaterialPropertyBlock();
		}
		foreach (Renderer renderer in Renderers)
		{
			if (!(renderer == null) && !(renderer.sharedMaterial == null))
			{
				renderer.AZGetPropertyBlock("LRendererGroupSoftMask", s_PropertyBlock);
				_parameters.Reset(s_PropertyBlock);
				renderer.AZSetPropertyBlock("LRendererGroupSoftMask", s_PropertyBlock);
			}
		}
	}

	private void ApplyDirectMaterial(Material material)
	{
		if (!s_DirectMaterialOwners.TryGetValue(material, out var value))
		{
			value = new List<LRendererGroupSoftMask>();
			s_DirectMaterialOwners.Add(material, value);
		}
		m_DirectMaterials.Add(material);
		value.Remove(this);
		value.Add(this);
		_parameters.Apply(material);
	}

	private void ReleaseDirectMaterial(Material material)
	{
		if (!m_DirectMaterials.Remove(material) || !s_DirectMaterialOwners.TryGetValue(material, out var value))
		{
			return;
		}
		bool flag = value.Count > 0 && value.get_Item(value.Count - 1) == this;
		value.Remove(this);
		for (int num = value.Count - 1; num >= 0; num--)
		{
			LRendererGroupSoftMask lRendererGroupSoftMask = value.get_Item(num);
			if (lRendererGroupSoftMask == null || !lRendererGroupSoftMask.isActiveAndEnabled || lRendererGroupSoftMask.m_UsePropertyBlock)
			{
				value.RemoveAt(num);
			}
		}
		if (value.Count == 0)
		{
			s_DirectMaterialOwners.Remove(material);
			if (material != null)
			{
				_parameters.Reset(material);
			}
		}
		else if (flag && material != null)
		{
			value.get_Item(value.Count - 1)._parameters.Apply(material);
			LSoftMaskKeywordTracker.EnsureEnabled(material);
		}
	}

	private void ReleaseDirectMaterials()
	{
		while (m_DirectMaterials.Count > 0)
		{
			HashSet<Material>.Enumerator enumerator = m_DirectMaterials.GetEnumerator();
			enumerator.MoveNext();
			Material current = enumerator.Current;
			enumerator.Dispose();
			ReleaseDirectMaterial(current);
		}
	}

	private void AcquireSoftMaskKeyword(Material material)
	{
		if (!(material == null))
		{
			if (m_KeywordMaterials.Add(material))
			{
				LSoftMaskKeywordTracker.Acquire(material);
			}
			else
			{
				LSoftMaskKeywordTracker.EnsureEnabled(material);
			}
		}
	}

	private void ReleaseSoftMaskKeywords()
	{
		foreach (Material keywordMaterial in m_KeywordMaterials)
		{
			LSoftMaskKeywordTracker.Release(keywordMaterial);
		}
		m_KeywordMaterials.Clear();
	}

	private void ReleaseSoftMaskKeywordsNotIn(HashSet<Material> seen)
	{
		if (m_KeywordMaterials.Count == 0)
		{
			return;
		}
		s_TempReleaseMaterials.Clear();
		foreach (Material keywordMaterial in m_KeywordMaterials)
		{
			if (keywordMaterial == null || !seen.Contains(keywordMaterial))
			{
				s_TempReleaseMaterials.Add(keywordMaterial);
			}
		}
		for (int i = 0; i < s_TempReleaseMaterials.Count; i++)
		{
			Material material = s_TempReleaseMaterials.get_Item(i);
			ReleaseDirectMaterial(material);
			if (m_KeywordMaterials.Remove(material))
			{
				LSoftMaskKeywordTracker.Release(material);
			}
		}
		s_TempReleaseMaterials.Clear();
	}

	private void CollectRenderersInChildren()
	{
		m_Renderers.Clear();
		GetComponentsInChildren(includeInactive: true, s_TempList_Rdr);
		foreach (Renderer item in s_TempList_Rdr)
		{
			if (item.GetComponentInParent<LRendererGroupSoftMask>() == this && item.sharedMaterial != null && item.sharedMaterial.HasProperty("_SoftMask0"))
			{
				m_Renderers.Add(item);
			}
		}
		s_TempList_Rdr.Clear();
	}

	private void GetSoftMaskParameters()
	{
		if (_softMask == null)
		{
			TryGetComponent<SoftMask>(out _softMask);
		}
		_softMask.GetSoftMaskParameters(out _parameters.depth, out _parameters.maskRects, out _parameters.maskRectUVs, out _parameters.worldToMasks, out _parameters.textures, out _parameters.sdfParams);
	}

	private void GetRootCanvasTransform()
	{
		Canvas canvas = this.canvas;
		if (canvas != null)
		{
			Canvas rootCanvas = canvas.rootCanvas;
			if (rootCanvas != null && rootCanvas.TryGetComponent<RectTransform>(out var component))
			{
				_parameters.rectTransformST = new Vector4(component.localScale.x, component.localScale.y, component.position.x, component.position.y);
			}
		}
		else
		{
			_parameters.rectTransformST = new Vector4(1f, 1f, 0f, 0f);
		}
	}

	private void CalculateMaskParameters()
	{
		_parameters.depth = 0;
		CalculateMaskParametersRecurve(this);
		_parameters.maskRects = maskRects;
		_parameters.maskRectUVs = maskRectUVs;
		_parameters.worldToMasks = worldToMasks;
		_parameters.textures = textures;
		_parameters.sdfParams = sdfParams;
	}

	private void CalculateMaskParametersRecurve(LRendererGroupSoftMask mask)
	{
		if ((bool)mask)
		{
			SourceParameters sourceParameters = mask.DeduceSourceParameters();
			Errors errors = Diagnostics.CheckSprite(sourceParameters.sprite);
			if ((bool)sourceParameters.sprite && errors == Errors.NoError)
			{
				CalculateSpriteBased(mask, 0, sourceParameters.sprite, sourceParameters.spritePixelsPerUnit);
			}
		}
	}

	private SourceParameters DeduceSourceParameters()
	{
		SourceParameters result = default;
		if (_graphic is Image { sprite: var sprite } image)
		{
			result.image = image;
			result.sprite = sprite;
			if ((bool)sprite)
			{
				result.spritePixelsPerUnit = sprite.pixelsPerUnit * image.pixelsPerUnitMultiplier;
				result.texture = sprite.texture;
			}
			else
			{
				result.spritePixelsPerUnit = 100f;
			}
		}
		else if (_graphic is RawImage rawImage)
		{
			result.texture = rawImage.texture;
			result.textureUVRect = rawImage.uvRect;
		}
		return result;
	}

	private void CalculateSpriteBased(LRendererGroupSoftMask mask, int depth, Sprite sprite, float spritePixelsPerUnit)
	{
		FillCommonParameters(mask, depth);
		DataUtility.GetInnerUV(sprite);
		Vector4 outerUV = DataUtility.GetOuterUV(sprite);
		Vector4 padding = DataUtility.GetPadding(sprite);
		Vector4 vector = mask.LocalMaskRect(Vector4.zero);
		_parameters.maskRectUV = outerUV;
		maskRectUVs[depth] = outerUV;
		if (ShouldPreserveAspect())
		{
			vector = PreserveSpriteAspectRatio(vector, sprite.rect.size);
		}
		Vector4 v = Mathr.Div(padding, sprite.rect.size);
		_parameters.maskRect = Mathr.ApplyBorder(vector, Mathr.Mul(v, Mathr.Size(vector)));
		maskRects[depth] = Mathr.ApplyBorder(vector, Mathr.Mul(v, Mathr.Size(vector)));
		_parameters.texture = sprite.texture;
		textures[depth] = sprite.texture;
	}

	private bool ShouldPreserveAspect()
	{
		if (isBasedOnGraphic)
		{
			return (_graphic as Image).preserveAspect;
		}
		return false;
	}

	private void FillCommonParameters(LRendererGroupSoftMask mask, int depth)
	{
		worldToMasks[depth] = mask.WorldToMask();
		sdfParams[depth] = mask._sdfParam;
	}

	private Matrix4x4 WorldToMask()
	{
		return maskTransform.worldToLocalMatrix * canvas.rootCanvas.transform.localToWorldMatrix;
	}

	private Vector4 LocalMaskRect(Vector4 border)
	{
		return Mathr.ApplyBorder(Mathr.ToVector(maskTransform.rect), border);
	}

	private void Set<T>(ref T field, T value)
	{
		field = value;
		if (m_OnWillRenderOpt)
		{
			MarkParametersDirty();
		}
		else
		{
			_dirty = true;
		}
	}

	private void OnGraphicDirty()
	{
		if (m_OnWillRenderOpt)
		{
			if (isBasedOnGraphic)
			{
				_graphicDirty = true;
			}
		}
		else if (isBasedOnGraphic)
		{
			_dirty = true;
		}
	}

	private void FindGraphic()
	{
		if (!_graphic && isBasedOnGraphic)
		{
			_graphic = maskTransform.GetComponent<Graphic>();
			if ((bool)_graphic)
			{
				_graphic.RegisterDirtyVerticesCallback(OnGraphicDirty);
				_graphic.RegisterDirtyMaterialCallback(OnGraphicDirty);
			}
		}
	}

	private Canvas NearestEnabledCanvas()
	{
		Canvas[] componentsInParent = GetComponentsInParent<Canvas>(includeInactive: false);
		for (int i = 0; i < componentsInParent.Length; i++)
		{
			if (componentsInParent[i].isActiveAndEnabled)
			{
				return componentsInParent[i];
			}
		}
		return null;
	}

	private void MarkParametersDirty()
	{
		_dirty = true;
	}

	public void SetRenderersDirty()
	{
		m_RenderersDirty = true;
	}

	private void MarkAllDirty()
	{
		_dirty = true;
		_graphicDirty = true;
		_transformDirty = true;
		m_RenderersDirty = true;
		_lastUpdateFrame = -1;
		_transformCacheInitialized = false;
	}

	private void UpdateTransformDirtyState()
	{
		RectTransform rectTransform = maskTransform;
		Transform currentRootCanvasTransform = GetCurrentRootCanvasTransform();
		if (!_transformCacheInitialized || _trackedRootCanvasTransform != currentRootCanvasTransform)
		{
			_transformDirty = true;
			CacheTransformState(rectTransform, currentRootCanvasTransform);
			return;
		}
		if (_lastMaskPosition != rectTransform.position || _lastMaskRotation != rectTransform.rotation || _lastMaskScale != rectTransform.lossyScale)
		{
			_transformDirty = true;
		}
		if (currentRootCanvasTransform != null && (_lastRootPosition != currentRootCanvasTransform.position || _lastRootRotation != currentRootCanvasTransform.rotation || _lastRootScale != currentRootCanvasTransform.lossyScale))
		{
			_transformDirty = true;
		}
		if (_transformDirty)
		{
			CacheTransformState(rectTransform, currentRootCanvasTransform);
		}
	}

	private Transform GetCurrentRootCanvasTransform()
	{
		Canvas canvas = this.canvas;
		if (!canvas)
		{
			return null;
		}
		return canvas.rootCanvas.transform;
	}

	private void CacheTransformState()
	{
		CacheTransformState(maskTransform, GetCurrentRootCanvasTransform());
	}

	private void CacheTransformState(RectTransform currentMaskTransform, Transform currentRootTransform)
	{
		_trackedRootCanvasTransform = currentRootTransform;
		_lastMaskPosition = currentMaskTransform.position;
		_lastMaskRotation = currentMaskTransform.rotation;
		_lastMaskScale = currentMaskTransform.lossyScale;
		if (currentRootTransform != null)
		{
			_lastRootPosition = currentRootTransform.position;
			_lastRootRotation = currentRootTransform.rotation;
			_lastRootScale = currentRootTransform.lossyScale;
		}
		else
		{
			_lastRootPosition = Vector3.zero;
			_lastRootRotation = Quaternion.identity;
			_lastRootScale = Vector3.one;
		}
		_transformCacheInitialized = true;
	}

	private Vector4 PreserveSpriteAspectRatio(Vector4 rect, Vector2 spriteSize)
	{
		float num = spriteSize.x / spriteSize.y;
		float num2 = (rect.z - rect.x) / (rect.w - rect.y);
		if (num > num2)
		{
			float num3 = num2 / num;
			return new Vector4(rect.x, rect.y * num3, rect.z, rect.w * num3);
		}
		float num4 = num / num2;
		return new Vector4(rect.x * num4, rect.y, rect.z * num4, rect.w);
	}
}
