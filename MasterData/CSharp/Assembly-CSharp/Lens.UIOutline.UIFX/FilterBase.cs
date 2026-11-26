using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Internal;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace Lens.UIOutline.UIFX;

[ExecuteInEditMode]
[RequireComponent(typeof(CanvasRenderer))]
public abstract class FilterBase : UIBehaviour, IMaterialModifier, IMeshModifier
{
	protected static class ShaderProp
	{
		public static readonly int SourceTex = Shader.PropertyToID("_SourceTex");

		public static readonly int ResultTex = Shader.PropertyToID("_ResultTex");

		public static readonly int Strength = Shader.PropertyToID("_Strength");
	}

	protected float _strength = 1f;

	protected FilterRenderSpace _renderSpace = FilterRenderSpace.Screen;

	protected static readonly Vector4 Alpha8TextureAdd = new Vector4(1f, 1f, 1f, 0f);

	private bool _isGraphicText;

	private Graphic _graphic;

	private MaskableGraphic _maskableGraphic;

	private CanvasRenderer _canvasRenderer;

	private Material _baseMaterial;

	protected ScreenRectFromMeshes _screenRect = new ScreenRectFromMeshes();

	private Compositor _composite = new Compositor();

	protected Material _displayMaterial;

	private Mesh _mesh;

	private List<Color> _vertexColors;

	private Mesh _quadMesh;

	private Material _baseMaterialCopy;

	private Canvas _canvas;

	private bool _materialOutputPremultipliedAlpha;

	private bool _isFilterEnabled;

	protected float _userScale = 1f;

	protected bool _forceUpdate = true;

	protected RectAdjustOptions _rectAdjustOptions;

	internal const string DefaultBlendShaderPath = "Hidden/Lens Render Pipeline/UI/Blend";

	private const string ResolveShaderPath = "Hidden/Lens Render Pipeline/UI/Resolve";

	private RenderTexture _resolveTexture;

	private Material _resolveMaterial;

	private Texture2D _readableTexture;

	private Material _lastBaseMaterial;

	private bool _isLastMaterialTMPro;

	private bool _graphicMaterialDirtied;

	private Matrix4x4 _previousLocalToWorldMatrix;

	private Matrix4x4 _previousCameraMatrix;

	private float _lastRenderAlpha = -1f;

	internal Vector2Int _lastRenderAdjustLeftDown;

	internal Vector2Int _lastRenderAdjustRightUp;

	private Mesh _blitMesh;

	private CommandBuffer _blitCommands;

	private bool _isResolveTextureDirty = true;

	private static List<Canvas> s_canvasList;

	private static UIVertex s_vertex;

	private int _lastModifyMeshFrame = -1;

	private static bool _issuedModifyMeshWarning = false;

	protected Rect _rectRatio = new Rect(0f, 0f, 1f, 1f);

	public float Strength
	{
		get
		{
			return _strength;
		}
		set
		{
			ChangeProperty(ref _strength, Mathf.Clamp01(value));
		}
	}

	public float UserScale
	{
		get
		{
			return _userScale;
		}
		set
		{
			ChangeProperty(ref _userScale, value);
		}
	}

	public FilterRenderSpace RenderSpace => _renderSpace;

	internal Graphic GraphicComponent
	{
		get
		{
			if (!_graphic)
			{
				TryGetComponent<Graphic>(out _graphic);
				_isGraphicText = _graphic is Text;
			}
			return _graphic;
		}
	}

	private MaskableGraphic MaskableGraphicComponent
	{
		get
		{
			if (!_maskableGraphic)
			{
				_maskableGraphic = GraphicComponent as MaskableGraphic;
			}
			return _maskableGraphic;
		}
	}

	private CanvasRenderer CanvasRenderComponent
	{
		get
		{
			if (!_canvasRenderer)
			{
				if ((bool)GraphicComponent)
				{
					_canvasRenderer = _graphic.canvasRenderer;
				}
				else
				{
					TryGetComponent<CanvasRenderer>(out _canvasRenderer);
				}
			}
			return _canvasRenderer;
		}
	}

	internal RectAdjustOptions RectAdjustOptions => _rectAdjustOptions;

	internal float ResolutionScalingFactor { get; private set; }

	internal virtual bool CanApplyFilter()
	{
		if (!isActiveAndEnabled)
		{
			return false;
		}
		if (_canvas == null)
		{
			return false;
		}
		if (!_canvas.isActiveAndEnabled)
		{
			return false;
		}
		return DoParametersModifySource();
	}

	protected virtual bool DoParametersModifySource()
	{
		if (_strength <= 0f)
		{
			return false;
		}
		return true;
	}

	public virtual Material GetModifiedMaterial(Material baseMaterial)
	{
		Material result = baseMaterial;
		_isResolveTextureDirty = true;
		if (GraphicComponent != null && CanApplyFilter() && (bool)baseMaterial && (bool)baseMaterial.shader)
		{
			if (baseMaterial != _lastBaseMaterial)
			{
				_lastBaseMaterial = baseMaterial;
			}
			if (!_isLastMaterialTMPro)
			{
				if (_baseMaterial == null || _baseMaterialCopy == null || _baseMaterial != baseMaterial || _baseMaterialCopy.shader != baseMaterial.shader)
				{
					ObjectHelper.Destroy(ref _baseMaterialCopy);
					AssetManager.Instance.DestroyNewAsset(ref _baseMaterialCopy);
					_baseMaterial = baseMaterial;
					_baseMaterialCopy = AssetManager.Instance.NewMaterial("BaseMaterialCopy", baseMaterial);
					_materialOutputPremultipliedAlpha = MaterialHelper.MaterialOutputsPremultipliedAlpha(baseMaterial);
				}
				if ((bool)_baseMaterialCopy)
				{
					SetupMaterialForRendering(baseMaterial);
					if ((_graphicMaterialDirtied || _lastRenderAlpha > 0f) && RenderFilter(generateScreenRect: true))
					{
						result = _displayMaterial;
					}
					_graphicMaterialDirtied = false;
				}
			}
		}
		return result;
	}

	protected virtual string GetDisplayShaderPath()
	{
		return "Hidden/Lens Render Pipeline/UI/Blend";
	}

	protected void OnGraphicMaterialDirtied()
	{
		_graphicMaterialDirtied = true;
	}

	protected override void OnEnable()
	{
		_canvas = GetCanvas();
		if ((bool)GraphicComponent)
		{
			GraphicComponent.RegisterDirtyMaterialCallback(OnGraphicMaterialDirtied);
		}
		if (_displayMaterial == null)
		{
			string displayShaderPath = GetDisplayShaderPath();
			if (!string.IsNullOrEmpty(displayShaderPath))
			{
				Shader shader = Shader.Find(displayShaderPath);
				if ((bool)shader)
				{
					_displayMaterial = AssetManager.Instance.NewMaterial("FilterBase", shader);
				}
			}
		}
		ForceUpdate();
		base.OnEnable();
	}

	protected override void OnDisable()
	{
		if ((bool)GraphicComponent)
		{
			GraphicComponent.UnregisterDirtyMaterialCallback(OnGraphicMaterialDirtied);
		}
		ObjectHelper.Destroy(ref _blitMesh);
		if (_blitCommands != null)
		{
			_blitCommands.Release();
			_blitCommands = null;
		}
		RenderTextureHelper.ReleaseTemporary(ref _resolveTexture);
		ObjectHelper.Destroy(ref _resolveMaterial);
		ObjectHelper.Destroy(ref _readableTexture);
		ObjectHelper.Destroy(ref _quadMesh);
		ObjectHelper.Destroy(ref _mesh);
		_composite.FreeResources();
		_baseMaterial = null;
		ForceUpdate(force: true);
		base.OnDisable();
	}

	protected override void OnDestroy()
	{
		AssetManager.Instance.DestroyNewAsset(ref _baseMaterialCopy);
		AssetManager.Instance.DestroyNewAsset(ref _displayMaterial);
		base.OnDestroy();
	}

	protected override void OnDidApplyAnimationProperties()
	{
		base.OnDidApplyAnimationProperties();
		OnPropertyChange();
	}

	protected override void OnCanvasHierarchyChanged()
	{
		_canvas = GetCanvas();
		ForceUpdate();
		base.OnCanvasHierarchyChanged();
	}

	protected override void OnTransformParentChanged()
	{
		Canvas canvas = _canvas;
		_canvas = GetCanvas();
		if (canvas != _canvas)
		{
			ForceUpdate();
		}
		base.OnTransformParentChanged();
	}

	public void ForceUpdate(bool force = false)
	{
		_forceUpdate = true;
		if (force || isActiveAndEnabled)
		{
			Graphic graphicComponent = GraphicComponent;
			if (graphicComponent != null && graphicComponent.isActiveAndEnabled)
			{
				graphicComponent.SetMaterialDirty();
				graphicComponent.SetVerticesDirty();
				_forceUpdate = false;
			}
		}
		_lastModifyMeshFrame = -1;
	}

	protected void OnPropertyChange()
	{
		Graphic graphicComponent = GraphicComponent;
		if (!graphicComponent)
		{
			return;
		}
		Vector2Int leftDown = Vector2Int.zero;
		Vector2Int rightUp = Vector2Int.zero;
		GetFilterAdjustSize(ref leftDown, ref rightUp);
		if (leftDown != _lastRenderAdjustLeftDown || rightUp != _lastRenderAdjustRightUp)
		{
			graphicComponent.SetVerticesDirty();
			if (_isFilterEnabled != CanApplyFilter())
			{
				graphicComponent.SetMaterialDirty();
			}
		}
		else
		{
			if (_isFilterEnabled || CanApplyFilter())
			{
				graphicComponent.SetMaterialDirty();
			}
			if (_isFilterEnabled != CanApplyFilter() || _lastRenderAlpha != GetAlpha())
			{
				graphicComponent.SetVerticesDirty();
			}
		}
		_isResolveTextureDirty = true;
	}

	protected virtual void Update()
	{
		if (_isLastMaterialTMPro)
		{
			return;
		}
		bool flag = _forceUpdate;
		if (MathUtils.HasMatrixChanged(_previousLocalToWorldMatrix, transform.localToWorldMatrix, ignoreTranslation: false))
		{
			flag = true;
			_previousLocalToWorldMatrix = transform.localToWorldMatrix;
		}
		if ((bool)_canvas && _canvas.renderMode == RenderMode.WorldSpace)
		{
			Camera renderCamera = GetRenderCamera();
			if ((bool)renderCamera && MathUtils.HasMatrixChanged(_previousCameraMatrix, renderCamera.transform.localToWorldMatrix, ignoreTranslation: false))
			{
				flag = true;
				_previousCameraMatrix = renderCamera.transform.localToWorldMatrix;
			}
		}
		if (flag)
		{
			ForceUpdate();
		}
	}

	protected virtual float GetAlpha()
	{
		return 1f;
	}

	private Canvas GetCanvas()
	{
		Canvas result = null;
		if ((bool)GraphicComponent)
		{
			result = GraphicComponent.canvas;
		}
		else
		{
			if (s_canvasList == null)
			{
				s_canvasList = new List<Canvas>(4);
			}
			List<Canvas> list = s_canvasList;
			gameObject.GetComponentsInParent(includeInactive: false, list);
			if (list.Count > 0)
			{
				for (int i = 0; i < list.Count; i++)
				{
					if (list.get_Item(i).isActiveAndEnabled)
					{
						result = list.get_Item(i);
						break;
					}
				}
			}
		}
		return result;
	}

	private Camera GetRenderCamera()
	{
		Camera camera = null;
		if ((bool)_canvas)
		{
			camera = _canvas.worldCamera;
			if (camera == null && _canvas.renderMode == RenderMode.WorldSpace)
			{
				camera = Camera.main;
			}
			else if (camera == null || _canvas.renderMode == RenderMode.ScreenSpaceOverlay)
			{
				camera = null;
			}
		}
		return camera;
	}

	private bool HasMeshChanged(VertexHelper verts)
	{
		if (_mesh == null)
		{
			return true;
		}
		if (verts.currentVertCount != _mesh.vertexCount || verts.currentIndexCount != _mesh.GetIndexCount(0))
		{
			return true;
		}
		int currentVertCount = verts.currentVertCount;
		for (int i = 0; i < currentVertCount; i++)
		{
			verts.PopulateUIVertex(ref s_vertex, i);
			if (s_vertex.position != _mesh.vertices[i])
			{
				return true;
			}
			if (s_vertex.uv0.x != _mesh.uv[i].x)
			{
				return true;
			}
			if (s_vertex.uv0.y != _mesh.uv[i].y)
			{
				return true;
			}
		}
		return false;
	}

	private void GrabMesh(VertexHelper verts)
	{
		if (_mesh == null)
		{
			_mesh = AssetManager.Instance.NewMesh("FilterBase-GrabMesh");
		}
		verts.FillMesh(_mesh);
		if (QualitySettings.activeColorSpace == ColorSpace.Linear)
		{
			ColorUtils.ConvertMeshVertexColorsToLinear(_mesh, ref _vertexColors);
		}
	}

	private void BuildOutputQuad(VertexHelper verts)
	{
		Camera renderCamera = GetRenderCamera();
		_screenRect.BuildScreenQuad(renderCamera, transform, _lastRenderAlpha, verts);
	}

	[ExcludeFromDocs]
	public void ModifyMesh(VertexHelper verts)
	{
		_isFilterEnabled = false;
		_lastRenderAdjustLeftDown = (_lastRenderAdjustRightUp = Vector2Int.zero);
		_isResolveTextureDirty = true;
		if (!CanApplyFilter())
		{
			return;
		}
		_isFilterEnabled = true;
		if (GraphicComponent != null && GraphicComponent.canvas == null)
		{
			return;
		}
		_lastRenderAlpha = GetAlpha();
		if (_lastRenderAlpha > 0f)
		{
			if (_lastModifyMeshFrame != Time.frameCount || HasMeshChanged(verts))
			{
				_lastModifyMeshFrame = Time.frameCount;
				GrabMesh(verts);
				if (GenerateScreenRect())
				{
					BuildOutputQuad(verts);
					if (!_graphicMaterialDirtied)
					{
						RenderFilter(generateScreenRect: false);
					}
				}
				else
				{
					verts.Clear();
				}
			}
			else
			{
				BuildOutputQuad(verts);
			}
		}
		else
		{
			verts.Clear();
		}
	}

	[ExcludeFromDocs]
	public void ModifyMesh(Mesh mesh)
	{
		if (!_issuedModifyMeshWarning)
		{
			_issuedModifyMeshWarning = true;
		}
		VertexHelper vertexHelper = new VertexHelper(mesh);
		ModifyMesh(vertexHelper);
		vertexHelper.FillMesh(mesh);
		vertexHelper.Dispose();
	}

	protected void GetResolutionScalingFactor()
	{
		Camera renderCamera = GetRenderCamera();
		ResolutionScalingFactor = Filters.GetScaling(renderCamera) * _userScale;
	}

	protected bool GenerateScreenRect()
	{
		bool result = false;
		GetResolutionScalingFactor();
		Camera renderCamera = GetRenderCamera();
		_screenRect.Start(renderCamera);
		if ((bool)GraphicComponent)
		{
			_screenRect.AddMeshBounds(transform, _mesh);
		}
		_screenRect.End();
		_lastRenderAdjustLeftDown = Vector2Int.zero;
		_lastRenderAdjustRightUp = Vector2Int.zero;
		GetFilterAdjustSize(ref _lastRenderAdjustLeftDown, ref _lastRenderAdjustRightUp);
		_screenRect.Adjust(_lastRenderAdjustLeftDown, _lastRenderAdjustRightUp);
		_screenRect.OptimiseRects(_rectAdjustOptions);
		Rect rect = _screenRect.GetRect();
		RectInt textureRect = _screenRect.GetTextureRect();
		float xmin = Mathf.InverseLerp(textureRect.xMin, textureRect.xMax, rect.xMin);
		float xmax = Mathf.InverseLerp(textureRect.xMin, textureRect.xMax, rect.xMax);
		float ymin = Mathf.InverseLerp(textureRect.yMin, textureRect.yMax, rect.yMin);
		float ymax = Mathf.InverseLerp(textureRect.yMin, textureRect.yMax, rect.yMax);
		_rectRatio = Rect.MinMaxRect(xmin, ymin, xmax, ymax);
		if (_screenRect.GetRect().width > 0f && _screenRect.GetRect().height > 0f)
		{
			result = !(_screenRect.GetRect().width <= (float)Filters.GetMaxiumumTextureSize()) || !(_screenRect.GetRect().height <= (float)Filters.GetMaxiumumTextureSize()) || true;
		}
		return result;
	}

	private void SetupMaterialForRendering(Material baseMaterial)
	{
		_baseMaterialCopy.CopyPropertiesFromMaterial(baseMaterial);
		Texture mainTexture = GraphicComponent.mainTexture;
		if ((bool)mainTexture)
		{
			_baseMaterialCopy.mainTexture = mainTexture;
		}
		if ((bool)_baseMaterialCopy.mainTexture)
		{
			if (_isGraphicText)
			{
				_baseMaterialCopy.SetVector(UnityShaderProp.TextureAddSample, Alpha8TextureAdd);
			}
			else
			{
				_baseMaterialCopy.SetVector(UnityShaderProp.TextureAddSample, Vector4.zero);
			}
		}
		if ((bool)_displayMaterial && (bool)MaskableGraphicComponent)
		{
			if (MaskableGraphicComponent.maskable)
			{
				UnityShaderProp.CopyStencilProperties(_baseMaterialCopy, _displayMaterial);
			}
			else
			{
				UnityShaderProp.ResetStencilProperties(_displayMaterial);
			}
		}
	}

	protected virtual bool RenderFilter(bool generateScreenRect)
	{
		GetResolutionScalingFactor();
		Camera renderCamera = GetRenderCamera();
		if (generateScreenRect)
		{
			GenerateScreenRect();
		}
		if (_composite.Start(renderCamera, _screenRect.GetTextureRect()))
		{
			if ((bool)GraphicComponent)
			{
				if (!_graphicMaterialDirtied && (bool)_baseMaterial && (bool)_baseMaterialCopy)
				{
					SetupMaterialForRendering(_baseMaterial);
				}
				_composite.AddMesh(transform, _mesh, _baseMaterialCopy, _materialOutputPremultipliedAlpha);
			}
			_composite.End();
			RenderTexture texture = _composite.GetTexture();
			RenderTexture texture2 = _composite.GetTexture();
			SetupDisplayMaterial(texture, texture2);
		}
		return true;
	}

	protected virtual RenderTexture RenderFilters(RenderTexture source)
	{
		return source;
	}

	protected virtual void GetFilterAdjustSize(ref Vector2Int leftDown, ref Vector2Int rightUp)
	{
	}

	protected virtual void SetupDisplayMaterial(Texture source, Texture result)
	{
		if ((bool)_displayMaterial)
		{
			_displayMaterial.mainTexture = result;
			_displayMaterial.SetTexture(ShaderProp.SourceTex, source);
			_displayMaterial.SetTexture(ShaderProp.ResultTex, result);
		}
	}

	protected bool ChangeProperty<T>(ref T backing, T value) where T : struct
	{
		bool result = false;
		if (ObjectHelper.ChangeProperty(ref backing, value))
		{
			result = true;
			backing = value;
			OnPropertyChange();
		}
		return result;
	}
}
