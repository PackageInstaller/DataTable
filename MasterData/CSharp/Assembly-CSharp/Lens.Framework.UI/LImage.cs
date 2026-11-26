using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.UI;
using Cysharp.Threading.Tasks;
using Lens.Framework.Manager;
using Lens.Framework.Managers;
using Lens.Framework.UI.Utility;
using Lens.Framework.Utility;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Managers.I18NManager;
using UnityEngine;
using UnityEngine.Sprites;
using UnityEngine.U2D;
using UnityEngine.UI;
using YooAsset;

namespace Lens.Framework.UI;

[AddComponentMenu("LUI/LImage", 11)]
public class LImage : Image, II18NTranslator, IUnbindable
{
	private static MaterialInstanceManager<InstanceProperties> s_materialInstanceManager;

	internal AssetHandle matHandle;

	internal AssetOperation assetOperation;

	private static Material s_desaturateMaterial;

	private bool m_isSpriteLoaded;

	private TextureHandleWrapper m_resourceHandle;

	private string m_spriteLoadedPath;

	[SerializeField]
	private string m_spriteName;

	private bool m_NativeSizeDirty;

	private static Texture2D s_AlphaTexture;

	[SerializeField]
	[Tooltip("动态图集路径")]
	private string m_dynamicAtlasPath;

	[SerializeField]
	[Tooltip("原始图片路径")]
	private string m_originalImagePath;

	[SerializeField]
	[Tooltip("垂直翻转")]
	private bool m_flipVertical;

	[SerializeField]
	[Tooltip("水平翻转")]
	private bool m_flipHorizontal;

	[SerializeField]
	[Tooltip("反九宫：中间保持原生尺寸(居中不拉伸)，四周自适应拉伸。需要Sprite设置了Border")]
	private bool m_inverseSliced;

	[SerializeField]
	[Tooltip("显示描边")]
	private bool m_showOutline;

	[SerializeField]
	[Tooltip("自动NativeSize")]
	private bool m_autoNativeSize;

	[SerializeField]
	[Tooltip("运行时优化掉为精灵为空的图片")]
	private bool m_CullNoneSprite;

	[SerializeField]
	[Tooltip("去色")]
	private bool m_desaturate;

	[SerializeField]
	[Tooltip("圆形裁剪")]
	private bool m_circleClip;

	[SerializeField]
	[Tooltip("矩形裁剪")]
	private bool m_rectClip;

	[SerializeField]
	[Range(0f, 0.1f)]
	[Tooltip("圆形裁剪边缘平滑度")]
	private float m_circleClipSmoothness = 0.01f;

	[SerializeField]
	[Range(0.1f, 1f)]
	[Tooltip("圆形裁剪半径(1.0=内切圆,0.5=半径减半)")]
	private float m_circleClipRadius = 1f;

	[SerializeField]
	[Range(16f, 128f)]
	[Tooltip("圆形裁剪边缘分段数（越大越平滑，但性能开销越大）")]
	private int m_circleClipSegments = 64;

	[SerializeField]
	[Tooltip("圆形裁剪中心偏移（相对于UV中心，以图像尺寸为单位）")]
	private Vector2 m_circleClipOffset = Vector2.zero;

	[SerializeField]
	[Range(0f, 1f)]
	[Tooltip("椭圆裁剪水平半径幅度（1=与当前半径一致，0=水平方向收缩至消失）")]
	private float m_circleClipRadiusScaleX = 1f;

	[SerializeField]
	[Range(0f, 1f)]
	[Tooltip("椭圆裁剪竖直半径幅度（1=与当前半径一致，0=竖直方向收缩至消失）")]
	private float m_circleClipRadiusScaleY = 1f;

	[SerializeField]
	[Range(0f, 1f)]
	[Tooltip("矩形裁切上边距")]
	private float m_rectClipTop = 0.1f;

	[SerializeField]
	[Range(0f, 1f)]
	[Tooltip("矩形裁切下边距")]
	private float m_rectClipBottom = 0.1f;

	[SerializeField]
	[Range(0f, 1f)]
	[Tooltip("矩形裁切左边距")]
	private float m_rectClipLeft = 0.1f;

	[SerializeField]
	[Range(0f, 1f)]
	[Tooltip("矩形裁切右边距")]
	private float m_rectClipRight = 0.1f;

	[SerializeField]
	[Tooltip("圆角矩形裁剪")]
	private bool m_roundedClip;

	[SerializeField]
	[Min(0f)]
	[Tooltip("左上角圆角半径(像素)")]
	private float m_radiusTopLeft = 20f;

	[SerializeField]
	[Min(0f)]
	[Tooltip("右上角圆角半径(像素)")]
	private float m_radiusTopRight = 20f;

	[SerializeField]
	[Min(0f)]
	[Tooltip("右下角圆角半径(像素)")]
	private float m_radiusBottomRight = 20f;

	[SerializeField]
	[Min(0f)]
	[Tooltip("左下角圆角半径(像素)")]
	private float m_radiusBottomLeft = 20f;

	[SerializeField]
	[Range(1f, 32f)]
	[Tooltip("每个圆角的分段数（越大越平滑，性能开销越高）")]
	private int m_roundedCornerSegments = 8;

	[SerializeField]
	[Range(0f, 0.1f)]
	[Tooltip("圆角边缘平滑度（抗锯齿过渡带宽度，按短边比例，向内柔化；0=硬边）")]
	private float m_roundedClipSmoothness;

	[SerializeField]
	private bool m_useMaterialInstance;

	private Material m_instanceMaterial;

	[SerializeField]
	private InstanceProperties m_properties;

	[SerializeField]
	[Tooltip("异步加载")]
	protected bool m_isAsync;

	[SerializeField]
	[Tooltip("默认图片视为占位图")]
	private bool m_defaultIsPlaceholder;

	[SerializeField]
	[Tooltip("资源类型")]
	private ETextureReadType m_resourceType;

	[SerializeField]
	private SpriteAtlas m_atlasReference;

	private Action m_onDynamicTextureGC;

	public static int matCnt;

	[NonSerialized]
	private static readonly VertexHelper s_VertexHelper;

	private static readonly List<SpriteAtlas> s_LoadedSpriteAtlas;

	private Material m_NewMaterial;

	private static readonly List<UIVertex> s_RoundedOrigVerts;

	private static readonly List<Vector2> s_RoundedPerimeter;

	private static readonly List<Vector2> s_RoundedPerimeterNormal;

	private static readonly float[] s_InvSliceX;

	private static readonly float[] s_InvSliceY;

	private static readonly float[] s_InvSliceU;

	private static readonly float[] s_InvSliceV;

	private static Texture2D AlphaTexture
	{
		get
		{
			if (s_AlphaTexture == null)
			{
				s_AlphaTexture = CreateAlphaTexture();
			}
			return s_AlphaTexture;
		}
	}

	public string spriteName
	{
		get
		{
			return m_spriteName;
		}
		set
		{
			m_spriteName = value;
		}
	}

	public string dynamicAtlasPath
	{
		get
		{
			return m_dynamicAtlasPath;
		}
		set
		{
			m_dynamicAtlasPath = value;
		}
	}

	public string originalImagePath
	{
		get
		{
			return m_originalImagePath;
		}
		set
		{
			m_originalImagePath = value;
		}
	}

	public bool flipVertical
	{
		get
		{
			return m_flipVertical;
		}
		set
		{
			m_flipVertical = value;
		}
	}

	public bool flipHorizontal
	{
		get
		{
			return m_flipHorizontal;
		}
		set
		{
			m_flipHorizontal = value;
		}
	}

	public bool inverseSliced
	{
		get
		{
			return m_inverseSliced;
		}
		set
		{
			m_inverseSliced = value;
			SetVerticesDirty();
		}
	}

	public bool showOutline
	{
		get
		{
			return m_showOutline;
		}
		set
		{
			m_showOutline = value;
			if (value)
			{
				SetOutlineBounds();
			}
		}
	}

	public bool autoNativeSize
	{
		get
		{
			return m_autoNativeSize;
		}
		set
		{
			m_autoNativeSize = value;
			if (value)
			{
				SetNativeSize();
			}
		}
	}

	public bool cullNoneSprite
	{
		get
		{
			return m_CullNoneSprite;
		}
		set
		{
			m_CullNoneSprite = value;
		}
	}

	public bool desaturate
	{
		get
		{
			return m_desaturate;
		}
		set
		{
			bool flag = false;
			if (value)
			{
				flag = true;
			}
			else if (m_desaturate)
			{
				flag = true;
			}
			else if (material?.shader?.name == "UI-Desaturate")
			{
				flag = true;
			}
			m_desaturate = value;
			if (flag)
			{
				OnSetDesaturate();
			}
		}
	}

	public bool circleClip
	{
		get
		{
			return m_circleClip;
		}
		set
		{
			m_circleClip = value;
			OnSetCircleClip();
		}
	}

	public bool rectClip
	{
		get
		{
			return m_rectClip;
		}
		set
		{
			m_rectClip = value;
			OnSetCircleClip();
		}
	}

	public float circleClipSmoothness
	{
		get
		{
			return m_circleClipSmoothness;
		}
		set
		{
			m_circleClipSmoothness = Mathf.Clamp(value, 0f, 0.1f);
			if (m_circleClip)
			{
				OnSetCircleClip();
			}
		}
	}

	public float circleClipRadius
	{
		get
		{
			return m_circleClipRadius;
		}
		set
		{
			m_circleClipRadius = Mathf.Clamp(value, 0.1f, 2f);
			if (m_circleClip)
			{
				OnSetCircleClip();
			}
		}
	}

	public int circleClipSegments
	{
		get
		{
			return m_circleClipSegments;
		}
		set
		{
			m_circleClipSegments = Mathf.Clamp(value, 16, 128);
			if (m_circleClip)
			{
				OnSetCircleClip();
			}
		}
	}

	public Vector2 circleClipOffset
	{
		get
		{
			return m_circleClipOffset;
		}
		set
		{
			m_circleClipOffset = value;
			if (m_circleClip)
			{
				OnSetCircleClip();
			}
		}
	}

	public float circleClipRadiusScaleX
	{
		get
		{
			return m_circleClipRadiusScaleX;
		}
		set
		{
			m_circleClipRadiusScaleX = Mathf.Clamp01(value);
			if (m_circleClip)
			{
				OnSetCircleClip();
			}
		}
	}

	public float circleClipRadiusScaleY
	{
		get
		{
			return m_circleClipRadiusScaleY;
		}
		set
		{
			m_circleClipRadiusScaleY = Mathf.Clamp01(value);
			if (m_circleClip)
			{
				OnSetCircleClip();
			}
		}
	}

	public bool roundedClip
	{
		get
		{
			return m_roundedClip;
		}
		set
		{
			m_roundedClip = value;
			OnSetRoundedClip();
		}
	}

	public float radiusTopLeft
	{
		get
		{
			return m_radiusTopLeft;
		}
		set
		{
			m_radiusTopLeft = Mathf.Max(0f, value);
			if (m_roundedClip)
			{
				SetVerticesDirty();
			}
		}
	}

	public float radiusTopRight
	{
		get
		{
			return m_radiusTopRight;
		}
		set
		{
			m_radiusTopRight = Mathf.Max(0f, value);
			if (m_roundedClip)
			{
				SetVerticesDirty();
			}
		}
	}

	public float radiusBottomRight
	{
		get
		{
			return m_radiusBottomRight;
		}
		set
		{
			m_radiusBottomRight = Mathf.Max(0f, value);
			if (m_roundedClip)
			{
				SetVerticesDirty();
			}
		}
	}

	public float radiusBottomLeft
	{
		get
		{
			return m_radiusBottomLeft;
		}
		set
		{
			m_radiusBottomLeft = Mathf.Max(0f, value);
			if (m_roundedClip)
			{
				SetVerticesDirty();
			}
		}
	}

	public int roundedCornerSegments
	{
		get
		{
			return m_roundedCornerSegments;
		}
		set
		{
			m_roundedCornerSegments = Mathf.Clamp(value, 1, 32);
			if (m_roundedClip)
			{
				SetVerticesDirty();
			}
		}
	}

	public float roundedClipSmoothness
	{
		get
		{
			return m_roundedClipSmoothness;
		}
		set
		{
			m_roundedClipSmoothness = Mathf.Clamp(value, 0f, 0.1f);
			if (m_roundedClip)
			{
				SetVerticesDirty();
			}
		}
	}

	public bool useMaterialInstance
	{
		get
		{
			return m_useMaterialInstance;
		}
		set
		{
			if (m_useMaterialInstance != value)
			{
				m_useMaterialInstance = value;
				UpdateMaterialInstance();
			}
		}
	}

	public Material instanceMaterial
	{
		get
		{
			return m_instanceMaterial;
		}
		protected set
		{
			if (!(m_instanceMaterial == value))
			{
				m_instanceMaterial = value;
				SetMaterialDirty();
			}
		}
	}

	public InstanceProperties properties
	{
		get
		{
			return m_properties;
		}
		set
		{
			m_properties = value;
			UpdateMaterialInstance();
		}
	}

	public override Material material
	{
		get
		{
			if (useMaterialInstance)
			{
				return instanceMaterial;
			}
			return base.material;
		}
		set
		{
			base.material = value;
			UpdateMaterialInstance();
		}
	}

	public override Texture mainTexture
	{
		get
		{
			if (overrideSprite == null && IsLoading)
			{
				return AlphaTexture;
			}
			return base.mainTexture;
		}
	}

	public bool IsLoading
	{
		get
		{
			if (m_resourceHandle != null)
			{
				return m_resourceHandle.IsLoading;
			}
			return false;
		}
	}

	public ETextureReadType resourceType
	{
		get
		{
			return m_resourceType;
		}
		set
		{
			m_resourceType = value;
		}
	}

	public SpriteAtlas atlasReference
	{
		get
		{
			return m_atlasReference;
		}
		set
		{
			m_atlasReference = value;
		}
	}

	private Action onDynamicTextureGC => m_onDynamicTextureGC ?? (m_onDynamicTextureGC = OnDynamicTextureGC);

	public bool isAwake { get; set; }

	private static Texture2D CreateAlphaTexture()
	{
		Texture2D texture2D = new Texture2D(1, 1, TextureFormat.RGBA32, mipChain: false);
		texture2D.SetPixel(0, 0, new Color(0f, 0f, 0f, 0f));
		texture2D.Apply();
		return texture2D;
	}

	public void OnSetInverseSliced()
	{
		SetVerticesDirty();
	}

	public void SetUniformCornerRadius(float radius)
	{
		radius = Mathf.Max(0f, radius);
		m_radiusTopLeft = (m_radiusTopRight = (m_radiusBottomRight = (m_radiusBottomLeft = radius)));
		if (m_roundedClip)
		{
			SetVerticesDirty();
		}
	}

	public void UpdateMaterialInstance()
	{
		Material material = instanceMaterial;
		if (!useMaterialInstance || properties == null)
		{
			instanceMaterial = null;
		}
		else
		{
			instanceMaterial = s_materialInstanceManager.Get(base.material, properties);
		}
		if ((object)material != null)
		{
			s_materialInstanceManager.Release(material);
		}
	}

	static LImage()
	{
		s_materialInstanceManager = new MaterialInstanceManager<InstanceProperties>();
		matCnt = 0;
		s_VertexHelper = new VertexHelper();
		s_LoadedSpriteAtlas = new List<SpriteAtlas>();
		s_RoundedOrigVerts = new List<UIVertex>();
		s_RoundedPerimeter = new List<Vector2>();
		s_RoundedPerimeterNormal = new List<Vector2>();
		s_InvSliceX = new float[4];
		s_InvSliceY = new float[4];
		s_InvSliceU = new float[4];
		s_InvSliceV = new float[4];
		SpriteAtlasManager.atlasRegistered += RebuildImage;
	}

	protected override void OnPopulateMesh(VertexHelper toFill)
	{
		if (CullNoneSprite() || !spriteIsReady(overrideSprite))
		{
			toFill.Clear();
		}
		else if (m_circleClip)
		{
			GenerateCircleClipMesh(toFill);
		}
		else if (m_rectClip)
		{
			GenerateRectClipMesh(toFill);
			if (m_roundedClip && toFill.currentVertCount > 0)
			{
				SubdivideAndApplyRoundedClip(toFill);
			}
		}
		else if (m_roundedClip)
		{
			GenerateRoundedClipMesh(toFill);
		}
		else if (!m_inverseSliced || !TryGenerateInverseSlicedMesh(toFill))
		{
			base.OnPopulateMesh(toFill);
		}
	}

	protected override void UpdateGeometry()
	{
		if (m_flipHorizontal || m_flipVertical)
		{
			if (useLegacyMeshGeneration)
			{
				DoLegacyMeshGeneration();
			}
			else
			{
				DoMeshGeneration();
			}
		}
		else
		{
			base.UpdateGeometry();
		}
	}

	private void DoMeshGeneration()
	{
		if (rectTransform != null && rectTransform.rect.width >= 0f && rectTransform.rect.height >= 0f)
		{
			OnPopulateMesh(s_VertexHelper);
		}
		else
		{
			s_VertexHelper.Clear();
		}
		List<Component> list = ListPool2<Component>.Get();
		GetComponents(typeof(IMeshModifier), list);
		for (int i = 0; i < list.Count; i++)
		{
			((IMeshModifier)list.get_Item(i)).ModifyMesh(s_VertexHelper);
		}
		ListPool2<Component>.Release(list);
		s_VertexHelper.FillMesh(Graphic.workerMesh);
		ImageFlipUVUtility.CorrectMeshFlippedUV(Graphic.workerMesh, m_flipVertical, m_flipHorizontal);
		canvasRenderer.SetMesh(Graphic.workerMesh);
	}

	private void DoLegacyMeshGeneration()
	{
		if (rectTransform != null && rectTransform.rect.width >= 0f && rectTransform.rect.height >= 0f)
		{
			OnPopulateMesh(Graphic.workerMesh);
		}
		else
		{
			Graphic.workerMesh.Clear();
		}
		List<Component> list = ListPool2<Component>.Get();
		GetComponents(typeof(IMeshModifier), list);
		for (int i = 0; i < list.Count; i++)
		{
			((IMeshModifier)list.get_Item(i)).ModifyMesh(Graphic.workerMesh);
		}
		ListPool2<Component>.Release(list);
		ImageFlipUVUtility.CorrectMeshFlippedUV(Graphic.workerMesh, m_flipVertical, m_flipHorizontal);
		canvasRenderer.SetMesh(Graphic.workerMesh);
	}

	protected bool CullNoneSprite()
	{
		if (overrideSprite == null)
		{
			return m_CullNoneSprite;
		}
		return false;
	}

	private static void RebuildImage(SpriteAtlas spriteAtlas)
	{
		if (!s_LoadedSpriteAtlas.Contains(spriteAtlas))
		{
			s_LoadedSpriteAtlas.Add(spriteAtlas);
		}
	}

	protected static bool spriteIsReady(Sprite sprite)
	{
		if (sprite == null)
		{
			return true;
		}
		if (sprite.texture != null)
		{
			return true;
		}
		for (int num = s_LoadedSpriteAtlas.Count - 1; num >= 0; num--)
		{
			SpriteAtlas spriteAtlas = s_LoadedSpriteAtlas.get_Item(num);
			if (spriteAtlas != null)
			{
				if (spriteAtlas.CanBindTo(sprite))
				{
					return true;
				}
			}
			else
			{
				s_LoadedSpriteAtlas.RemoveAt(num);
			}
		}
		return false;
	}

	public void ClearLoadSpriteData()
	{
		m_spriteLoadedPath = string.Empty;
	}

	public void SetSprite(Sprite spr)
	{
		m_spriteLoadedPath = string.Empty;
		m_dynamicAtlasPath = string.Empty;
		DynamicAtlasManager.RemoveCollectListener(onDynamicTextureGC);
		if (m_resourceHandle != null)
		{
			TextureManager.Release(m_resourceHandle);
			m_resourceHandle = null;
		}
		sprite = spr;
	}

	public void SyncSpriteFrom(LImage source)
	{
		if (!(source == null))
		{
			if (source.m_isSpriteLoaded && !string.IsNullOrEmpty(source.m_spriteLoadedPath))
			{
				LoadSpriteByType(source.m_spriteLoadedPath, source.m_resourceType, ELImageLoadType.ForceSync);
			}
			else if (source.overrideSprite != null)
			{
				overrideSprite = source.overrideSprite;
			}
			else if (source.sprite != sprite)
			{
				sprite = source.sprite;
			}
		}
	}

	public void LoadSprite(string path, bool isAtlas = true, ELImageLoadType loadType = ELImageLoadType.None, Action callback = null)
	{
		LoadSpriteInternal(path, isAtlas, loadType, callback, resolveRuntimePlatformPath: true);
	}

	private void LoadSpriteInternal(string path, bool isAtlas, ELImageLoadType loadType, Action callback, bool resolveRuntimePlatformPath)
	{
		ETextureReadType loadTextureReadType = GetLoadTextureReadType(isAtlas);
		string spritePath = (resolveRuntimePlatformPath ? ResolveRuntimeLoadPath(path, loadTextureReadType) : path);
		LoadSpriteByType(spritePath, loadTextureReadType, loadType, callback);
	}

	private ETextureReadType GetLoadTextureReadType(bool isAtlas)
	{
		if (!isAtlas)
		{
			return ETextureReadType.DefaultSprite;
		}
		if (m_resourceType != ETextureReadType.DynamicAtlas)
		{
			return ETextureReadType.SpriteAtlas;
		}
		return ETextureReadType.DynamicAtlas;
	}

	private string ResolveRuntimeLoadPath(string path, ETextureReadType resourceType)
	{
		string runtimeImageBasePath = MultiPlatformMgr.GetRuntimeImageBasePath(path);
		string runtimeImagePath = MultiPlatformMgr.GetRuntimeImagePath(runtimeImageBasePath);
		if (string.IsNullOrEmpty(runtimeImagePath) || string.Equals(runtimeImagePath, runtimeImageBasePath, StringComparison.Ordinal))
		{
			return runtimeImageBasePath;
		}
		if (!HasRuntimeLoadAsset(runtimeImagePath, resourceType))
		{
			return runtimeImageBasePath;
		}
		return runtimeImagePath;
	}

	private static bool HasRuntimeLoadAsset(string path, ETextureReadType resourceType)
	{
		if (string.IsNullOrEmpty(path) || AssetManager.Instance == null)
		{
			return false;
		}
		string assetCheckPath = TextureManager.GetAssetCheckPath(path, resourceType);
		if (string.IsNullOrEmpty(assetCheckPath))
		{
			return false;
		}
		return AssetManager.Instance.HasAsset(assetCheckPath);
	}

	protected void LoadSpriteByType(string spritePath, ETextureReadType resourceType, ELImageLoadType loadType = ELImageLoadType.None, Action callback = null, bool highPriority = true)
	{
		LoadSpriteByTypeAsync(spritePath, resourceType, loadType, callback).Forget();
	}

	private async UniTask LoadSpriteByTypeAsync(string spritePath, ETextureReadType resourceType, ELImageLoadType loadType, Action callback)
	{
		if (!string.IsNullOrEmpty(m_spriteLoadedPath) && m_spriteLoadedPath.Equals(spritePath) && m_isSpriteLoaded)
		{
			callback?.Invoke();
			return;
		}
		m_resourceType = resourceType;
		m_isSpriteLoaded = true;
		m_spriteLoadedPath = spritePath;
		if (string.IsNullOrEmpty(spritePath))
		{
			dynamicAtlasPath = string.Empty;
			DynamicAtlasManager.RemoveCollectListener(onDynamicTextureGC);
			InternalSetSprite(null);
			callback?.Invoke();
			return;
		}
		TextureHandleWrapper oldRes = m_resourceHandle;
		if ((UIManager.isAsyncLoadImage && loadType != ELImageLoadType.ForceSync) || loadType == ELImageLoadType.ForceAsync || (m_isAsync && loadType == ELImageLoadType.None))
		{
			TextureHandleWrapper handle = (m_resourceHandle = TextureManager.LoadAsync(spritePath, resourceType, AssetLoadPriority.GetPriority("UI_Page")));
			await handle.Task;
			if (m_resourceHandle != handle)
			{
				TextureManager.Release(handle);
				TextureManager.Release(oldRes);
				return;
			}
		}
		else
		{
			m_resourceHandle = TextureManager.Load(spritePath, resourceType);
		}
		TextureManager.Release(oldRes);
		Sprite sp = m_resourceHandle?.sprite;
		InternalSetSprite(sp);
		callback?.Invoke();
		if (m_resourceHandle?.dynamicHandle != null)
		{
			dynamicAtlasPath = m_resourceHandle.path;
			DynamicAtlasManager.RemoveCollectListener(onDynamicTextureGC);
			DynamicAtlasManager.AddCollectListener(onDynamicTextureGC);
		}
		else
		{
			DynamicAtlasManager.RemoveCollectListener(onDynamicTextureGC);
		}
	}

	protected virtual void OnDynamicTextureGC()
	{
		if (this == null)
		{
			ClearBindings();
			return;
		}
		if (string.IsNullOrEmpty(dynamicAtlasPath))
		{
			DynamicAtlasManager.RemoveCollectListener(onDynamicTextureGC);
			return;
		}
		m_isSpriteLoaded = false;
		m_spriteLoadedPath = null;
		LoadSpriteByType(dynamicAtlasPath, ETextureReadType.DynamicAtlas, ELImageLoadType.ForceSync);
	}

	protected void InternalSetSprite(Sprite sp)
	{
		if (m_defaultIsPlaceholder)
		{
			overrideSprite = sp;
		}
		else
		{
			sprite = sp;
		}
		if (sp == null)
		{
			TextureManager.Release(m_resourceHandle);
			m_resourceHandle = null;
			return;
		}
		if (m_showOutline)
		{
			SetOutlineBounds();
		}
		if (m_autoNativeSize || m_NativeSizeDirty)
		{
			SetNativeSize();
		}
	}

	public void SetOutlineBounds()
	{
		Sprite sprite = base.sprite;
		if (m_defaultIsPlaceholder)
		{
			sprite = overrideSprite;
		}
		if (sprite != null && material != null && material.HasProperty("_ShowBound"))
		{
			Rect textureRect = sprite.textureRect;
			Texture2D texture = sprite.texture;
			Vector2 vector = new Vector2(texture.width, texture.height);
			Vector4 value = new Vector4(textureRect.x / vector.x, textureRect.y / vector.y, (textureRect.x + textureRect.width) / vector.x, (textureRect.y + textureRect.height) / vector.y);
			if (m_NewMaterial != null)
			{
				AssetManager.Instance.DestroyNewAsset(ref m_NewMaterial);
			}
			if (Application.isPlaying)
			{
				m_NewMaterial = AssetManager.Instance.NewMaterial("LImage", material);
			}
			material.SetVector("_ShowBound", value);
		}
	}

	public void OnSetDesaturate()
	{
		if (m_desaturate)
		{
			if (!s_desaturateMaterial)
			{
				s_desaturateMaterial = Resources.Load<Material>("UI-Desaturate");
			}
			material = s_desaturateMaterial;
		}
		else
		{
			material = null;
		}
	}

	public void OnSetCircleClip()
	{
		SetVerticesDirty();
	}

	public void OnSetRectClip()
	{
		SetVerticesDirty();
	}

	public void OnSetRoundedClip()
	{
		SetVerticesDirty();
	}

	private void GenerateCircleClipMesh(VertexHelper vh)
	{
		base.OnPopulateMesh(vh);
		if (vh.currentVertCount != 0)
		{
			SubdivideAndApplyCircleClip(vh);
		}
	}

	private void GenerateRectClipMesh(VertexHelper vh)
	{
		base.OnPopulateMesh(vh);
		if (vh.currentVertCount != 0)
		{
			SubdivideAndApplyRectClip(vh);
		}
	}

	private void GenerateRoundedClipMesh(VertexHelper vh)
	{
		base.OnPopulateMesh(vh);
		if (vh.currentVertCount != 0)
		{
			SubdivideAndApplyRoundedClip(vh);
		}
	}

	private void SubdivideAndApplyRoundedClip(VertexHelper vh)
	{
		s_RoundedOrigVerts.Clear();
		int currentVertCount = vh.currentVertCount;
		for (int i = 0; i < currentVertCount; i++)
		{
			UIVertex vertex = default;
			vh.PopulateUIVertex(ref vertex, i);
			s_RoundedOrigVerts.Add(vertex);
		}
		if (s_RoundedOrigVerts.Count == 0)
		{
			return;
		}
		Vector2 vector = new Vector2(float.MaxValue, float.MaxValue);
		Vector2 vector2 = new Vector2(float.MinValue, float.MinValue);
		Vector2 minUV = new Vector2(float.MaxValue, float.MaxValue);
		Vector2 maxUV = new Vector2(float.MinValue, float.MinValue);
		foreach (UIVertex s_RoundedOrigVert in s_RoundedOrigVerts)
		{
			vector.x = Mathf.Min(vector.x, s_RoundedOrigVert.position.x);
			vector.y = Mathf.Min(vector.y, s_RoundedOrigVert.position.y);
			vector2.x = Mathf.Max(vector2.x, s_RoundedOrigVert.position.x);
			vector2.y = Mathf.Max(vector2.y, s_RoundedOrigVert.position.y);
			minUV.x = Mathf.Min(minUV.x, s_RoundedOrigVert.uv0.x);
			minUV.y = Mathf.Min(minUV.y, s_RoundedOrigVert.uv0.y);
			maxUV.x = Mathf.Max(maxUV.x, s_RoundedOrigVert.uv0.x);
			maxUV.y = Mathf.Max(maxUV.y, s_RoundedOrigVert.uv0.y);
		}
		float num = vector2.x - vector.x;
		float num2 = vector2.y - vector.y;
		if (num <= 0f || num2 <= 0f)
		{
			return;
		}
		float num3 = Mathf.Min(num, num2) * 0.5f;
		float num4 = Mathf.Clamp(m_radiusTopLeft, 0f, num3);
		float num5 = Mathf.Clamp(m_radiusTopRight, 0f, num3);
		float num6 = Mathf.Clamp(m_radiusBottomRight, 0f, num3);
		float num7 = Mathf.Clamp(m_radiusBottomLeft, 0f, num3);
		s_RoundedPerimeter.Clear();
		s_RoundedPerimeterNormal.Clear();
		int segments = m_roundedCornerSegments;
		AddRoundedCornerArc(vector.x + num7, vector.y + num7, num7, 180f, 270f, segments, new Vector2(vector.x, vector.y), new Vector2(-1f, -1f));
		AddRoundedCornerArc(vector2.x - num6, vector.y + num6, num6, 270f, 360f, segments, new Vector2(vector2.x, vector.y), new Vector2(1f, -1f));
		AddRoundedCornerArc(vector2.x - num5, vector2.y - num5, num5, 0f, 90f, segments, new Vector2(vector2.x, vector2.y), new Vector2(1f, 1f));
		AddRoundedCornerArc(vector.x + num4, vector2.y - num4, num4, 90f, 180f, segments, new Vector2(vector.x, vector2.y), new Vector2(-1f, 1f));
		int count = s_RoundedPerimeter.Count;
		if (count < 3)
		{
			return;
		}
		Color32 color = this.color;
		Vector2 pos = (vector + vector2) * 0.5f;
		float num8 = num3 * 0.9f;
		float num9 = float.MaxValue;
		if (num7 > 0.0001f)
		{
			num9 = Mathf.Min(num9, num7);
		}
		if (num6 > 0.0001f)
		{
			num9 = Mathf.Min(num9, num6);
		}
		if (num5 > 0.0001f)
		{
			num9 = Mathf.Min(num9, num5);
		}
		if (num4 > 0.0001f)
		{
			num9 = Mathf.Min(num9, num4);
		}
		if (num9 < float.MaxValue)
		{
			num8 = Mathf.Min(num8, num9 * 0.9f);
		}
		float num10 = Mathf.Min(m_roundedClipSmoothness * Mathf.Min(num, num2), num8);
		bool flag = num10 > 0.0001f;
		vh.Clear();
		UIVertex simpleVert = UIVertex.simpleVert;
		simpleVert.position = new Vector3(pos.x, pos.y, 0f);
		simpleVert.uv0 = RoundedPosToUV(pos, vector, vector2, minUV, maxUV);
		simpleVert.color = color;
		vh.AddVert(simpleVert);
		if (!flag)
		{
			for (int j = 0; j < count; j++)
			{
				Vector2 pos2 = s_RoundedPerimeter.get_Item(j);
				UIVertex simpleVert2 = UIVertex.simpleVert;
				simpleVert2.position = new Vector3(pos2.x, pos2.y, 0f);
				simpleVert2.uv0 = RoundedPosToUV(pos2, vector, vector2, minUV, maxUV);
				simpleVert2.color = color;
				vh.AddVert(simpleVert2);
			}
			for (int k = 0; k < count; k++)
			{
				int num11 = (k + 1) % count;
				vh.AddTriangle(0, 1 + k, 1 + num11);
			}
			return;
		}
		for (int l = 0; l < count; l++)
		{
			Vector2 pos3 = s_RoundedPerimeter.get_Item(l) - s_RoundedPerimeterNormal.get_Item(l) * num10;
			UIVertex simpleVert3 = UIVertex.simpleVert;
			simpleVert3.position = new Vector3(pos3.x, pos3.y, 0f);
			simpleVert3.uv0 = RoundedPosToUV(pos3, vector, vector2, minUV, maxUV);
			simpleVert3.color = color;
			vh.AddVert(simpleVert3);
		}
		for (int m = 0; m < count; m++)
		{
			Vector2 pos4 = s_RoundedPerimeter.get_Item(m);
			UIVertex simpleVert4 = UIVertex.simpleVert;
			simpleVert4.position = new Vector3(pos4.x, pos4.y, 0f);
			simpleVert4.uv0 = RoundedPosToUV(pos4, vector, vector2, minUV, maxUV);
			Color32 color2 = color;
			color2.a = 0;
			simpleVert4.color = color2;
			vh.AddVert(simpleVert4);
		}
		for (int n = 0; n < count; n++)
		{
			int num12 = (n + 1) % count;
			vh.AddTriangle(0, 1 + n, 1 + num12);
		}
		int num13 = 1 + count;
		for (int num14 = 0; num14 < count; num14++)
		{
			int num15 = (num14 + 1) % count;
			int idx = 1 + num14;
			int num16 = 1 + num15;
			int idx2 = num13 + num14;
			int idx3 = num13 + num15;
			vh.AddTriangle(idx, idx2, num16);
			vh.AddTriangle(num16, idx2, idx3);
		}
	}

	private static void AddRoundedCornerArc(float cx, float cy, float r, float startDeg, float endDeg, int segments, Vector2 cornerIfZero, Vector2 sharpCornerNormal)
	{
		if (r <= 0.0001f)
		{
			s_RoundedPerimeter.Add(cornerIfZero);
			s_RoundedPerimeterNormal.Add(sharpCornerNormal.normalized);
			return;
		}
		for (int i = 0; i <= segments; i++)
		{
			float t = (float)i / (float)segments;
			float f = MathF.PI / 180f * Mathf.Lerp(startDeg, endDeg, t);
			float num = Mathf.Cos(f);
			float num2 = Mathf.Sin(f);
			s_RoundedPerimeter.Add(new Vector2(cx + num * r, cy + num2 * r));
			s_RoundedPerimeterNormal.Add(new Vector2(num, num2));
		}
	}

	private static Vector2 RoundedPosToUV(Vector2 pos, Vector2 minPos, Vector2 maxPos, Vector2 minUV, Vector2 maxUV)
	{
		float x = Mathf.LerpUnclamped(minUV.x, maxUV.x, Mathf.InverseLerp(minPos.x, maxPos.x, pos.x));
		float y = Mathf.LerpUnclamped(minUV.y, maxUV.y, Mathf.InverseLerp(minPos.y, maxPos.y, pos.y));
		return new Vector2(x, y);
	}

	private void SubdivideAndApplyRectClip(VertexHelper vh)
	{
		List<UIVertex> list = new List<UIVertex>();
		for (int i = 0; i < vh.currentVertCount; i++)
		{
			UIVertex vertex = default;
			vh.PopulateUIVertex(ref vertex, i);
			list.Add(vertex);
		}
		if (list.Count < 4)
		{
			return;
		}
		float num = Mathf.Clamp01(m_rectClipTop / 2f);
		float num2 = Mathf.Clamp01(m_rectClipBottom / 2f);
		float num3 = Mathf.Clamp01(m_rectClipLeft / 2f);
		float num4 = Mathf.Clamp01(m_rectClipRight / 2f);
		if (num == 0f && num2 == 0f && num3 == 0f && num4 == 0f)
		{
			return;
		}
		Rect pixelAdjustedRect = GetPixelAdjustedRect();
		Vector2 vector = new Vector2(float.MaxValue, float.MaxValue);
		Vector2 vector2 = new Vector2(float.MinValue, float.MinValue);
		foreach (UIVertex item in list)
		{
			vector.x = Mathf.Min(vector.x, item.position.x);
			vector.y = Mathf.Min(vector.y, item.position.y);
			vector2.x = Mathf.Max(vector2.x, item.position.x);
			vector2.y = Mathf.Max(vector2.y, item.position.y);
		}
		float num5 = vector2.x - vector.x;
		float num6 = vector2.y - vector.y;
		if (num5 <= 0f || num6 <= 0f)
		{
			vh.Clear();
			return;
		}
		float num7 = pixelAdjustedRect.xMin + pixelAdjustedRect.width * num3;
		float num8 = pixelAdjustedRect.xMax - pixelAdjustedRect.width * num4;
		float num9 = pixelAdjustedRect.yMin + pixelAdjustedRect.height * num2;
		float num10 = pixelAdjustedRect.yMax - pixelAdjustedRect.height * num;
		if (num7 >= num8 || num9 >= num10)
		{
			vh.Clear();
			return;
		}
		num7 = Mathf.Max(num7, vector.x);
		num8 = Mathf.Min(num8, vector2.x);
		num9 = Mathf.Max(num9, vector.y);
		num10 = Mathf.Min(num10, vector2.y);
		if (num7 >= num8 || num9 >= num10)
		{
			vh.Clear();
			return;
		}
		Vector2[] array = new Vector2[4];
		for (int j = 0; j < Mathf.Min(4, list.Count); j++)
		{
			array[j] = list.get_Item(j).uv0;
		}
		float num11 = Mathf.Min(array[0].x, array[1].x, array[2].x, array[3].x);
		float num12 = Mathf.Max(array[0].x, array[1].x, array[2].x, array[3].x);
		float num13 = Mathf.Min(array[0].y, array[1].y, array[2].y, array[3].y);
		float num14 = Mathf.Max(array[0].y, array[1].y, array[2].y, array[3].y);
		float x = num11 + (num12 - num11) * ((num7 - vector.x) / num5);
		float x2 = num11 + (num12 - num11) * ((num8 - vector.x) / num5);
		float y = num13 + (num14 - num13) * ((num9 - vector.y) / num6);
		float y2 = num13 + (num14 - num13) * ((num10 - vector.y) / num6);
		vh.Clear();
		UIVertex simpleVert = UIVertex.simpleVert;
		simpleVert.position = new Vector3(num7, num9, 0f);
		simpleVert.uv0 = new Vector2(x, y);
		simpleVert.color = color;
		vh.AddVert(simpleVert);
		UIVertex simpleVert2 = UIVertex.simpleVert;
		simpleVert2.position = new Vector3(num8, num9, 0f);
		simpleVert2.uv0 = new Vector2(x2, y);
		simpleVert2.color = color;
		vh.AddVert(simpleVert2);
		UIVertex simpleVert3 = UIVertex.simpleVert;
		simpleVert3.position = new Vector3(num8, num10, 0f);
		simpleVert3.uv0 = new Vector2(x2, y2);
		simpleVert3.color = color;
		vh.AddVert(simpleVert3);
		UIVertex simpleVert4 = UIVertex.simpleVert;
		simpleVert4.position = new Vector3(num7, num10, 0f);
		simpleVert4.uv0 = new Vector2(x, y2);
		simpleVert4.color = color;
		vh.AddVert(simpleVert4);
		vh.AddTriangle(0, 1, 2);
		vh.AddTriangle(2, 3, 0);
	}

	private void SubdivideAndApplyCircleClip(VertexHelper vh)
	{
		Rect pixelAdjustedRect = GetPixelAdjustedRect();
		float width = pixelAdjustedRect.width;
		float height = pixelAdjustedRect.height;
		int num = m_circleClipSegments;
		List<UIVertex> list = new List<UIVertex>();
		for (int i = 0; i < vh.currentVertCount; i++)
		{
			UIVertex vertex = default;
			vh.PopulateUIVertex(ref vertex, i);
			list.Add(vertex);
		}
		Vector2 vector = new Vector2(float.MaxValue, float.MaxValue);
		Vector2 vector2 = new Vector2(float.MinValue, float.MinValue);
		foreach (UIVertex item in list)
		{
			vector.x = Mathf.Min(vector.x, item.position.x);
			vector.y = Mathf.Min(vector.y, item.position.y);
			vector2.x = Mathf.Max(vector2.x, item.position.x);
			vector2.y = Mathf.Max(vector2.y, item.position.y);
		}
		float num2 = vector2.x - vector.x;
		float num3 = vector2.y - vector.y;
		float num4 = width;
		float num5 = height;
		Vector2 vector3 = new Vector2((vector.x + vector2.x) * 0.5f, (vector.y + vector2.y) * 0.5f);
		Vector2 center = pixelAdjustedRect.center;
		Vector4 vector4 = ((overrideSprite != null) ? DataUtility.GetOuterUV(overrideSprite) : new Vector4(0f, 0f, 1f, 1f));
		float num6 = (vector4.x + vector4.z) * 0.5f;
		float num7 = (vector4.y + vector4.w) * 0.5f;
		float num8 = (vector4.z - vector4.x) / num2;
		float num9 = (vector4.w - vector4.y) / num3;
		Vector2 vector5 = new Vector2(center.x + m_circleClipOffset.x * num4, center.y + m_circleClipOffset.y * num5);
		Vector2 vector6 = vector3 - vector5;
		Vector2 vector7 = new Vector2(vector6.x * num8, vector6.y * num9);
		Vector2 vector8 = new Vector2(m_circleClipOffset.x * (vector4.z - vector4.x), m_circleClipOffset.y * (vector4.w - vector4.y));
		float num10 = Mathf.Min(num4, num5) * 0.5f * m_circleClipRadius;
		float num11 = m_circleClipSmoothness * num10;
		float num12 = num10 + num11;
		vh.Clear();
		UIVertex simpleVert = UIVertex.simpleVert;
		simpleVert.position = new Vector3(vector5.x, vector5.y, 0f);
		simpleVert.uv0 = new Vector2(num6 - vector7.x + vector8.x, num7 - vector7.y + vector8.y);
		simpleVert.color = this.color;
		vh.AddVert(simpleVert);
		float num13 = MathF.PI * 2f / (float)num;
		for (int j = 0; j < num; j++)
		{
			float f = (float)j * num13;
			float num14 = Mathf.Cos(f);
			float num15 = Mathf.Sin(f);
			Vector2 vector9 = new Vector2(num14 * num10 * m_circleClipRadiusScaleX, num15 * num10 * m_circleClipRadiusScaleY);
			Vector3 position = new Vector3(vector5.x + vector9.x, vector5.y + vector9.y, 0f);
			Vector2 vector10 = new Vector2(num6 - vector7.x + vector9.x * num8 + vector8.x, num7 - vector7.y + vector9.y * num9 + vector8.y);
			UIVertex simpleVert2 = UIVertex.simpleVert;
			simpleVert2.position = position;
			simpleVert2.uv0 = vector10;
			simpleVert2.color = this.color;
			vh.AddVert(simpleVert2);
		}
		for (int k = 0; k < num; k++)
		{
			float f2 = (float)k * num13;
			float num16 = Mathf.Cos(f2);
			float num17 = Mathf.Sin(f2);
			Vector2 vector11 = new Vector2(num16 * num12 * m_circleClipRadiusScaleX, num17 * num12 * m_circleClipRadiusScaleY);
			Vector3 position2 = new Vector3(vector5.x + vector11.x, vector5.y + vector11.y, 0f);
			Vector2 vector12 = new Vector2(num6 - vector7.x + vector11.x * num8 + vector8.x, num7 - vector7.y + vector11.y * num9 + vector8.y);
			Color32 color = this.color;
			color.a = 0;
			UIVertex simpleVert3 = UIVertex.simpleVert;
			simpleVert3.position = position2;
			simpleVert3.uv0 = vector12;
			simpleVert3.color = color;
			vh.AddVert(simpleVert3);
		}
		for (int l = 0; l < num; l++)
		{
			int num18 = (l + 1) % num;
			vh.AddTriangle(0, l + 1, num18 + 1);
		}
		for (int m = 0; m < num; m++)
		{
			int num19 = (m + 1) % num;
			int idx = m + 1;
			int num20 = num19 + 1;
			int idx2 = m + 1 + num;
			int idx3 = num19 + 1 + num;
			vh.AddTriangle(idx, idx2, num20);
			vh.AddTriangle(num20, idx2, idx3);
		}
	}

	private static void ComputeInverseSliceAxis(float axisMin, float axisMax, float centerNative, float outerLo, float innerLo, float innerHi, float outerHi, float[] pos, float[] uv)
	{
		float num = axisMax - axisMin;
		if (num >= centerNative)
		{
			float num2 = (num - centerNative) * 0.5f;
			pos[0] = axisMin;
			pos[1] = axisMin + num2;
			pos[2] = pos[1] + centerNative;
			pos[3] = axisMax;
			uv[0] = outerLo;
			uv[1] = innerLo;
			uv[2] = innerHi;
			uv[3] = outerHi;
		}
		else
		{
			float num3 = ((centerNative > 0f) ? ((centerNative - num) * 0.5f / centerNative) : 0f);
			float num4 = innerHi - innerLo;
			float num5 = innerLo + num4 * num3;
			float num6 = innerHi - num4 * num3;
			pos[0] = (pos[1] = axisMin);
			pos[2] = (pos[3] = axisMax);
			uv[0] = (uv[1] = num5);
			uv[2] = (uv[3] = num6);
		}
	}

	private bool TryGenerateInverseSlicedMesh(VertexHelper vh)
	{
		Sprite sprite = overrideSprite;
		if (sprite == null)
		{
			return false;
		}
		Vector4 border = sprite.border;
		if (border.sqrMagnitude <= 0.0001f)
		{
			return false;
		}
		float num = pixelsPerUnit;
		num *= pixelsPerUnitMultiplier;
		if (num <= 0f)
		{
			num = 1f;
		}
		float num2 = (sprite.rect.width - border.x - border.z) / num;
		float num3 = (sprite.rect.height - border.y - border.w) / num;
		if (num2 < 0f)
		{
			num2 = 0f;
		}
		if (num3 < 0f)
		{
			num3 = 0f;
		}
		Rect pixelAdjustedRect = GetPixelAdjustedRect();
		Vector4 outerUV = DataUtility.GetOuterUV(sprite);
		Vector4 innerUV = DataUtility.GetInnerUV(sprite);
		ComputeInverseSliceAxis(pixelAdjustedRect.xMin, pixelAdjustedRect.xMax, num2, outerUV.x, innerUV.x, innerUV.z, outerUV.z, s_InvSliceX, s_InvSliceU);
		ComputeInverseSliceAxis(pixelAdjustedRect.yMin, pixelAdjustedRect.yMax, num3, outerUV.y, innerUV.y, innerUV.w, outerUV.w, s_InvSliceY, s_InvSliceV);
		vh.Clear();
		Color32 color = this.color;
		for (int i = 0; i < 4; i++)
		{
			for (int j = 0; j < 4; j++)
			{
				UIVertex simpleVert = UIVertex.simpleVert;
				simpleVert.position = new Vector3(s_InvSliceX[j], s_InvSliceY[i], 0f);
				simpleVert.uv0 = new Vector2(s_InvSliceU[j], s_InvSliceV[i]);
				simpleVert.color = color;
				vh.AddVert(simpleVert);
			}
		}
		for (int k = 0; k < 3; k++)
		{
			if (s_InvSliceY[k + 1] - s_InvSliceY[k] <= 0f)
			{
				continue;
			}
			for (int l = 0; l < 3; l++)
			{
				if (!(s_InvSliceX[l + 1] - s_InvSliceX[l] <= 0f))
				{
					int num4 = k * 4 + l;
					int idx = num4 + 1;
					int num5 = num4 + 4;
					int num6 = num5 + 1;
					vh.AddTriangle(num4, num5, num6);
					vh.AddTriangle(num4, num6, idx);
				}
			}
		}
		return true;
	}

	public void LoadMaterial(string path)
	{
		matHandle?.Release();
		if (assetOperation.IsValid)
		{
			assetOperation.Dispose();
		}
		string address = path + ".mat";
		assetOperation = AssetManager.Instance.LoadAssetAsync<Material>(address, EAssetOperationModule.UI, CallBack, AssetLoadPriority.GetPriority("UI_Page"));
	}

	private void CallBack(AssetOperation operation)
	{
		Material asset = assetOperation.GetAsset<Material>();
		if (!(asset == null) && !(this == null) && !(transform.gameObject == null))
		{
			material = asset;
		}
	}

	protected override void OnDestroy()
	{
		isAwake = false;
		base.OnDestroy();
		I18NManager.UnregisterI18NEvent(this);
		ClearBindings();
	}

	public virtual void ClearBindings()
	{
		if (!isAwake)
		{
			m_isSpriteLoaded = false;
			m_spriteLoadedPath = null;
			if (m_NewMaterial != null)
			{
				AssetManager.Instance.DestroyNewAsset(ref m_NewMaterial);
			}
			if (m_resourceHandle != null)
			{
				TextureManager.Release(m_resourceHandle);
				m_resourceHandle = null;
			}
			matHandle?.Release();
			DynamicAtlasManager.RemoveCollectListener(onDynamicTextureGC);
			assetOperation.Dispose();
			if ((object)instanceMaterial != null)
			{
				s_materialInstanceManager.Release(instanceMaterial);
				instanceMaterial = null;
			}
		}
	}

	public bool ShouldCheckRegion()
	{
		return false;
	}

	public object GetLanguageResource()
	{
		return sprite;
	}

	public string GetResourcePath()
	{
		return m_originalImagePath;
	}

	public void SetResourcePath(string path)
	{
		originalImagePath = path;
		if (sprite == null)
		{
			material = null;
		}
		sprite = null;
		overrideSprite = null;
	}

	public void OnLanguageChange(I18NConst.ELanguage language)
	{
		m_isSpriteLoaded = false;
		m_spriteLoadedPath = "";
		string language2 = I18NConst.LanguageEnum2Tag.get_Item(language);
		UpdateSprite(language2);
	}

	public void UpdateSprite(string language = null)
	{
		if (!string.IsNullOrEmpty(m_originalImagePath))
		{
			bool flag = I18NManager.IsI18NSpriteAtlas(m_originalImagePath);
			if (flag || I18NManager.IsI18NAsset(m_originalImagePath))
			{
				LoadSpriteInternal(m_originalImagePath, flag, ELImageLoadType.None, null, resolveRuntimePlatformPath: false);
			}
		}
	}

	private void LoadDynamicAtlasSprite()
	{
		if (Application.isPlaying && !string.IsNullOrEmpty(m_dynamicAtlasPath))
		{
			LoadSpriteByType(m_dynamicAtlasPath, ETextureReadType.DynamicAtlas);
		}
	}

	protected override void Awake()
	{
		base.Awake();
		I18NManager.RegisterI18NEvent(this);
		if (!m_isSpriteLoaded)
		{
			UpdateSprite();
			LoadDynamicAtlasSprite();
		}
		if (m_properties != null)
		{
			m_properties.Sort();
		}
		UpdateMaterialInstance();
		isAwake = true;
	}

	public void RecoverSprite()
	{
		if (!m_isSpriteLoaded)
		{
			LoadDynamicAtlasSprite();
		}
	}

	public override void SetNativeSize()
	{
		if (IsLoading)
		{
			m_NativeSizeDirty = true;
			return;
		}
		m_NativeSizeDirty = false;
		base.SetNativeSize();
	}
}
