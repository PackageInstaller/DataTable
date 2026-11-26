using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Story.ResStream;
using UnityEngine;
using UnityEngine.Pool;

[ExecuteInEditMode]
[DefaultExecutionOrder(10)]
public class ImmuneBuffHelper : SubEffectBase, ITImelineRetarget, ITImelineRetarget<MonoBehaviour>, ISubEffect, IStreamRefHolder
{
	public enum RendererMode
	{
		CharacterSkinnedMesh,
		NonCharacterMesh,
		NonCharacterSkinnedMesh
	}

	public enum DissolveType
	{
		TextureDissolve,
		CustomDirDissolve
	}

	public enum FresnelMode
	{
		Normal,
		Additive,
		Solid,
		Mask
	}

	private struct PropSnapshot
	{
		public bool useVertexColor;

		public float onePassZOffset;

		public Texture baseMap;

		public bool basePanner;

		public Vector4 baseTilingOffset;

		public Color baseColor;

		public Texture screenMap;

		public bool screenPanner;

		public Vector4 screenTilingOffset;

		public Color screenColor;

		public float rotation;

		public Vector2 size;

		public Texture matcapMap;

		public Color matcapColor;

		public bool useDissolve;

		public Texture dissolveMap;

		public float dissolveRange;

		public bool dissolvePanner;

		public Vector4 dissolveTilingOffset;

		public Color dissolveOutColor;

		public Color dissolveInnColor;

		public float dissolveEdgeWide;

		public float dissolveInnWide;

		public float dissolveHardness;

		public float dissolveClip;

		public bool dissolveReversed;

		public Texture dissolveMap01;

		public Vector4 dissolveMapTilingOffset;

		public Color dissolveColor;

		public bool useReversed;

		public DissolveType dissolveType;

		public float dissolveValue;

		public float texDissolveRange;

		public float disMin;

		public float disMax;

		public Vector3 disRotateXYZ;

		public float dissolveStartY;

		public float dissolveEmissionEdge;

		public Texture maskMap;

		public float maskIntensity;

		public bool useSmoothNormal;

		public Color outlineColor;

		public float outlineWidth;

		public bool useOutLineOffset;

		public Texture outlineMaskMap;

		public Vector4 offsetMapTilingOffset;

		public float offsetScale;

		public Vector4 offsetDir;

		public float offsetSpeed;

		public bool useOutLineRamp;

		public Texture noiseMap;

		public Texture rampTex;

		public Vector4 noiseMapTilingOffset;

		public Vector4 rampOffsetDir;

		public float rampSpeed;

		public float rampDisturbanceScale;

		public float disturbanceSpeed;

		public float fresnelPower;

		public float fresnelScale;

		public Color fresnelColor;

		public FresnelMode fresnelMode;

		public float alpha;

		public float starLinkFxActive;

		public bool useFurAlpha;

		public float furAlpha;

		public void Capture(ImmuneBuffHelper h)
		{
			useVertexColor = h.useVertexColor;
			onePassZOffset = h.onePassZOffset;
			baseMap = h.baseMap;
			basePanner = h.basePanner;
			baseTilingOffset = h.baseTilingOffset;
			baseColor = h.baseColor;
			screenMap = h.screenMap;
			screenPanner = h.screenPanner;
			screenTilingOffset = h.screenTilingOffset;
			screenColor = h.screenColor;
			rotation = h.rotation;
			size = h.size;
			matcapMap = h.matcapMap;
			matcapColor = h.matcapColor;
			useDissolve = h.UseDissolve;
			dissolveMap = h.dissolveMap;
			dissolveRange = h.dissolveRange;
			dissolvePanner = h.dissolvePanner;
			dissolveTilingOffset = h.dissolveTilingOffset;
			dissolveOutColor = h.dissolveOutColor;
			dissolveInnColor = h.dissolveInnColor;
			dissolveEdgeWide = h.dissolveEdgeWide;
			dissolveInnWide = h.dissolveInnWide;
			dissolveHardness = h.dissolveHardness;
			dissolveClip = h.dissolveClip;
			dissolveReversed = h.dissolveReversed;
			dissolveMap01 = h.dissolveMap01;
			dissolveMapTilingOffset = h.dissolveMapTilingOffset;
			dissolveColor = h._DissolveColor;
			useReversed = h.UseReversed;
			dissolveType = h.DissolveEnum;
			dissolveValue = h.DissolveValue;
			texDissolveRange = h.TexDissolveRange;
			disMin = h.DisMin;
			disMax = h.DisMax;
			disRotateXYZ = h.DisRotateXYZ;
			dissolveStartY = h.DissolveStartY;
			dissolveEmissionEdge = h.DissolveEmissionEdge;
			maskMap = h.MaskMap;
			maskIntensity = h.MaskIntensity;
			useSmoothNormal = h.useSmoothNormal;
			outlineColor = h.outlineColor;
			outlineWidth = h.outlineWidth;
			useOutLineOffset = h.useOutLineOffset;
			outlineMaskMap = h.outlineMaskMap;
			offsetMapTilingOffset = h.offsetMapTilingOffset;
			offsetScale = h.offsetScale;
			offsetDir = h.offsetDir;
			offsetSpeed = h.offsetSpeed;
			useOutLineRamp = h.useOutLineRamp;
			noiseMap = h.noiseMap;
			rampTex = h.rampTex;
			noiseMapTilingOffset = h.noiseMapTilingOffset;
			rampOffsetDir = h.rampOffsetDir;
			rampSpeed = h.rampSpeed;
			rampDisturbanceScale = h.rampDisturbanceScale;
			disturbanceSpeed = h.disturbanceSpeed;
			fresnelPower = h.fresnelPower;
			fresnelScale = h.fresnelScale;
			fresnelColor = h.fresnelColor;
			fresnelMode = h.fresnelMode;
			alpha = h.alpha;
			starLinkFxActive = h.starLinkFxActive;
			useFurAlpha = h.useFurAlpha;
			furAlpha = h.furAlpha;
		}

		public bool IsChanged(ImmuneBuffHelper h)
		{
			if (useVertexColor == h.useVertexColor && onePassZOffset == h.onePassZOffset && !(baseMap != h.baseMap) && basePanner == h.basePanner && !(baseTilingOffset != h.baseTilingOffset) && !(baseColor != h.baseColor) && !(screenMap != h.screenMap) && screenPanner == h.screenPanner && !(screenTilingOffset != h.screenTilingOffset) && !(screenColor != h.screenColor) && rotation == h.rotation && !(size != h.size) && !(matcapMap != h.matcapMap) && !(matcapColor != h.matcapColor) && useDissolve == h.UseDissolve && !(dissolveMap != h.dissolveMap) && dissolveRange == h.dissolveRange && dissolvePanner == h.dissolvePanner && !(dissolveTilingOffset != h.dissolveTilingOffset) && !(dissolveOutColor != h.dissolveOutColor) && !(dissolveInnColor != h.dissolveInnColor) && dissolveEdgeWide == h.dissolveEdgeWide && dissolveInnWide == h.dissolveInnWide && dissolveHardness == h.dissolveHardness && dissolveClip == h.dissolveClip && dissolveReversed == h.dissolveReversed && !(dissolveMap01 != h.dissolveMap01) && !(dissolveMapTilingOffset != h.dissolveMapTilingOffset) && !(dissolveColor != h._DissolveColor) && useReversed == h.UseReversed && dissolveType == h.DissolveEnum && dissolveValue == h.DissolveValue && texDissolveRange == h.TexDissolveRange && disMin == h.DisMin && disMax == h.DisMax && !(disRotateXYZ != h.DisRotateXYZ) && dissolveStartY == h.DissolveStartY && dissolveEmissionEdge == h.DissolveEmissionEdge && !(maskMap != h.MaskMap) && maskIntensity == h.MaskIntensity && useSmoothNormal == h.useSmoothNormal && !(outlineColor != h.outlineColor) && outlineWidth == h.outlineWidth && useOutLineOffset == h.useOutLineOffset && !(outlineMaskMap != h.outlineMaskMap) && !(offsetMapTilingOffset != h.offsetMapTilingOffset) && offsetScale == h.offsetScale && !(offsetDir != h.offsetDir) && offsetSpeed == h.offsetSpeed && useOutLineRamp == h.useOutLineRamp && !(noiseMap != h.noiseMap) && !(rampTex != h.rampTex) && !(noiseMapTilingOffset != h.noiseMapTilingOffset) && !(rampOffsetDir != h.rampOffsetDir) && rampSpeed == h.rampSpeed && rampDisturbanceScale == h.rampDisturbanceScale && disturbanceSpeed == h.disturbanceSpeed && fresnelPower == h.fresnelPower && fresnelScale == h.fresnelScale && !(fresnelColor != h.fresnelColor) && fresnelMode == h.fresnelMode && alpha == h.alpha && starLinkFxActive == h.starLinkFxActive && useFurAlpha == h.useFurAlpha)
			{
				return furAlpha != h.furAlpha;
			}
			return true;
		}
	}

	private const string Owner = "ImmuneBuffHelper";

	private const string ImmuneBuffShaderToken = "ImmuneBuff";

	private static readonly int IBUseVertexColorID = Shader.PropertyToID("_IB_UseVertexColor");

	private static readonly int IBForwardID = Shader.PropertyToID("_IB_Forward");

	private static readonly int IBBaseMapID = Shader.PropertyToID("_IB_BaseMap");

	private static readonly int IBBasePannerID = Shader.PropertyToID("_IB_BasePanner");

	private static readonly int IBBaseMapSTID = Shader.PropertyToID("_IB_BaseMap_ST");

	private static readonly int IBColorID = Shader.PropertyToID("_IB_Color");

	private static readonly int IBScreenMapID = Shader.PropertyToID("_IB_ScreenMap");

	private static readonly int IBScreenPannerID = Shader.PropertyToID("_IB_ScreenPanner");

	private static readonly int IBScreenMapSTID = Shader.PropertyToID("_IB_ScreenMap_ST");

	private static readonly int IBColor2ID = Shader.PropertyToID("_IB_Color2");

	private static readonly int IBRotationID = Shader.PropertyToID("_IB_Rotation");

	private static readonly int IBSizeID = Shader.PropertyToID("_IB_Size");

	private static readonly int IBMatcapID = Shader.PropertyToID("_IB_Matcap");

	private static readonly int IBColor3ID = Shader.PropertyToID("_IB_Color3");

	private static readonly int DissolveID = Shader.PropertyToID("_Dissolve");

	private static readonly int DissolveMapID = Shader.PropertyToID("_DissolveMap");

	private static readonly int DissolvePannerID = Shader.PropertyToID("_DissolvePanner");

	private static readonly int DissolveMapSTID = Shader.PropertyToID("_DissolveMap_ST");

	private static readonly int DissolveOuterColorID = Shader.PropertyToID("_DissolveOuterColor");

	private static readonly int DissolveInnerColorID = Shader.PropertyToID("_DissolveInnerColor");

	private static readonly int DissolveEdgeWideID = Shader.PropertyToID("_DissolveEdgeWide");

	private static readonly int DissolveInnerWideID = Shader.PropertyToID("_DissolveInnerWide");

	private static readonly int DissolveHardnessID = Shader.PropertyToID("_DissolveHardness");

	private static readonly int DissolveClipID = Shader.PropertyToID("_DissolveClip");

	private static readonly int DissolveReversedID = Shader.PropertyToID("_DissolveReversed");

	private static readonly int DissolveTexSTID = Shader.PropertyToID("_DissolveTex_ST");

	private static readonly int UseReverseID = Shader.PropertyToID("_UseReverse");

	private static readonly int DissolveModessID = Shader.PropertyToID("_DissolveModess");

	private static readonly int DisMinID = Shader.PropertyToID("_DisMin");

	private static readonly int DisMaxID = Shader.PropertyToID("_DisMax");

	private static readonly int DisRotateXYZID = Shader.PropertyToID("_DisRotateXYZ");

	private static readonly int DissolveStartYID = Shader.PropertyToID("_DissolveStartY");

	private static readonly int YDissolveValueID = Shader.PropertyToID("_YDissolveValue");

	private static readonly int DissolveModeID = Shader.PropertyToID("_DissolveMode");

	private static readonly int TexDissolveValue01ID = Shader.PropertyToID("_TexDissolveValue01");

	private static readonly int MaskIntensityID = Shader.PropertyToID("_MaskIntensity");

	private static readonly int IBUseSmoothNormalID = Shader.PropertyToID("_IB_UseSmoothNormal");

	private static readonly int OnePassZOffsetID = Shader.PropertyToID("_OnePassZOffset");

	private static readonly int IBOutlineColorID = Shader.PropertyToID("_IB_OutlineColor");

	private static readonly int IBOutlineWidthID = Shader.PropertyToID("_IB_OutlineWidth");

	private static readonly int OutlineOffsetID = Shader.PropertyToID("_Outline_Offset");

	private static readonly int OutlineMaskMapID = Shader.PropertyToID("_OutlineMaskMap");

	private static readonly int OutlineMaskMapSTID = Shader.PropertyToID("_OutlineMaskMap_ST");

	private static readonly int OffsetScaleID = Shader.PropertyToID("_OffsetScale");

	private static readonly int OffsetDirID = Shader.PropertyToID("_OffsetDir");

	private static readonly int SpeedID = Shader.PropertyToID("_Speed");

	private static readonly int OutlineRampID = Shader.PropertyToID("_Outline_Ramp");

	private static readonly int FireNoiseMapID = Shader.PropertyToID("_FireNoiseMap");

	private static readonly int RampTexID = Shader.PropertyToID("_RampTex");

	private static readonly int FireNoiseMapSTID = Shader.PropertyToID("_FireNoiseMap_ST");

	private static readonly int RampOffsetDirID = Shader.PropertyToID("_RampOffsetDir");

	private static readonly int RampSpeed1ID = Shader.PropertyToID("_RampSpeed1");

	private static readonly int RampDisturbanceScaleID = Shader.PropertyToID("_RampDisturbanceScale");

	private static readonly int DisturbanceSpeedID = Shader.PropertyToID("_DisturbanceSpeed");

	private static readonly int StarLinkFxActiveID = Shader.PropertyToID("_StarLinkFxActive");

	[Header("Renderer")]
	public GameObject characterRoot;

	public RendererMode rendererMode;

	public List<SkinnedMeshRenderer> renderers = new List<SkinnedMeshRenderer>();

	public List<MeshRenderer> meshrenderers = new List<MeshRenderer>();

	public string[] cullings = new string[0];

	public bool cullWeapon;

	public string[] weaponCullings = new string[0];

	public bool cullNonWeapon;

	public string[] nonWeaponCullings = new string[0];

	[Tooltip("默认剔除名称包含 mesh_bodyeffect 的 Renderer（如 mesh_bodyeffect01、mesh_bodyeffect02），勾选后保留")]
	public bool keepBodyFace;

	[Tooltip("默认剔除名称包含 mesh_bodytrans 的 Renderer（如 mesh_bodytrans、mesh_bodytrans01），勾选后保留")]
	public bool keepBodyTrans;

	[Header("Property")]
	public bool useVertexColor = true;

	[Tooltip("第一个Pass的Clip空间Z偏移，用于调整主体层与其他层的深度关系")]
	[Range(-10f, 10f)]
	public float onePassZOffset;

	[Header("标准高度: 根据BaseSkinMeshRenderer计算")]
	public float baseHeight = 1f;

	public SkinnedMeshRenderer baseSkinMeshRenderer;

	[Header("当前高度: 根据SelfSkinMeshRenderer计算")]
	public SkinnedMeshRenderer selfSkinMeshRenderer;

	public float curHeight = 1f;

	public bool setScaleToTiling;

	public Vector4 baseTextureTiling = new Vector4(1f, 1f, 0f, 0f);

	public Vector4 screenTextureTiling = new Vector4(1f, 1f, 0f, 0f);

	[Space(10f)]
	[Header("Base")]
	public Texture2D baseMap;

	public bool baseMapUseUV1;

	public bool basePanner;

	public Vector4 baseTilingOffset = new Vector4(1f, 1f, 0f, 0f);

	[ColorUsage(true, true)]
	public Color baseColor = Color.white;

	[Space(10f)]
	[Header("Screen")]
	public Texture2D screenMap;

	public bool screenMapUseUV1;

	public bool screenPanner;

	public Vector4 screenTilingOffset = new Vector4(1f, 1f, 0f, 0f);

	[ColorUsage(true, true)]
	public Color screenColor = Color.white;

	[Space(10f)]
	[Header("Setting")]
	public float rotation;

	public Vector2 size = Vector2.one;

	[Space(10f)]
	[Header("Alpha Fade")]
	[Range(0f, 1f)]
	public float alpha = 1f;

	private float starLinkFxActive = 1f;

	[Space(10f)]
	[Header("Fur Alpha")]
	[Tooltip("控制毛发材质的 _FurAlpha，仅对拥有该参数的材质生效，没有这个参数的材质不受影响")]
	public bool useFurAlpha;

	[Range(0f, 1f)]
	public float furAlpha = 1f;

	[Space(10f)]
	[Header("Matcap")]
	public Texture2D matcapMap;

	[ColorUsage(true, true)]
	public Color matcapColor = Color.white;

	[Space(10f)]
	[Header("Dissolve")]
	public Texture2D dissolveMap;

	public bool dissolvePanner;

	public Vector4 dissolveTilingOffset = new Vector4(1f, 1f, 0f, 0f);

	[Range(0f, 1f)]
	public float dissolveRange = 1f;

	[ColorUsage(true, true)]
	public Color dissolveOutColor = Color.white;

	[ColorUsage(true, true)]
	public Color dissolveInnColor = Color.white;

	public float dissolveEdgeWide;

	public float dissolveInnWide;

	public float dissolveHardness = 1f;

	[Range(0f, 1f)]
	public float dissolveClip = 1f;

	public bool dissolveReversed;

	[Space(10f)]
	[Header("TextureOrDirectDissolve")]
	public DissolveType DissolveEnum;

	public bool UseDissolve;

	public Texture2D dissolveMap01;

	public Vector4 dissolveMapTilingOffset = new Vector4(1f, 1f, 0f, 0f);

	[ColorUsage(true, true)]
	public Color _DissolveColor = Color.white;

	[Range(0f, 1f)]
	public float DissolveValue;

	public bool UseReversed;

	[Range(0f, 1f)]
	public float TexDissolveRange;

	[Space(10f)]
	[Header("Dir Dissolve")]
	[Range(0f, 1f)]
	public float DisMin;

	[Range(0f, 1f)]
	public float DisMax;

	public Vector3 DisRotateXYZ;

	public float DissolveStartY;

	[Range(0f, 1f)]
	public float DissolveEmissionEdge;

	[Space(10f)]
	[Header("Mask")]
	public Texture2D MaskMap;

	[Range(0f, 1f)]
	public float MaskIntensity = 1f;

	[Space(10f)]
	[Header("Outline")]
	public bool useSmoothNormal;

	[ColorUsage(true, true)]
	public Color outlineColor = Color.white;

	public float outlineWidth = 1f;

	[Space(10f)]
	[Header("Outline Offset")]
	public bool useOutLineOffset;

	public Texture2D outlineMaskMap;

	public Vector4 offsetMapTilingOffset = new Vector4(1f, 1f, 0f, 0f);

	public float offsetScale = 1f;

	public Vector4 offsetDir = new Vector4(1f, 1f, 0f, 0f);

	public float offsetSpeed = 1f;

	[Space(10f)]
	[Header("Outline Ramp")]
	public bool useOutLineRamp;

	public Texture2D noiseMap;

	public Texture2D rampTex;

	public Vector4 noiseMapTilingOffset = new Vector4(1f, 1f, 0f, 0f);

	public Vector4 rampOffsetDir = new Vector4(0f, 0f, 0f, 0f);

	public float rampSpeed = 1f;

	public float rampDisturbanceScale = 0.2f;

	public float disturbanceSpeed = 0.01f;

	[Space(10f)]
	[Header("Fresnel")]
	public float fresnelPower;

	public float fresnelScale = 5f;

	[ColorUsage(true, true)]
	public Color fresnelColor = Color.white;

	public FresnelMode fresnelMode;

	private MaterialPropertyBlock props;

	private float fadeClip;

	private static readonly int FurAlphaID = Shader.PropertyToID("_FurAlpha");

	private const string FurAlphaOwner = "ImmuneBuffHelper";

	private bool forceRatio;

	private readonly List<Material> furSharedMaterials = new List<Material>();

	private readonly List<Material> furWritableMaterials = new List<Material>();

	private readonly Dictionary<Material, float> furOriginAlphas = new Dictionary<Material, float>();

	private readonly List<int> matIdxs = new List<int>();

	private readonly List<int> matCount = new List<int>();

	private readonly List<Material> tempSharedMaterials = new List<Material>();

	private string matName;

	private bool propsApplied;

	private bool pendingForceRewrite;

	private Vector3 lastForward;

	private PropSnapshot appliedSnapshot;

	private readonly List<float> appliedFadeClips = new List<float>();

	private readonly List<List<Material>> cachedSharedMats = new List<List<Material>>();

	private string lastSearchedMatName;

	private readonly List<bool> firstMatHasFadeClip = new List<bool>();

	public bool IsTimelineMainCharacter
	{
		get
		{
			if (characterRoot != null)
			{
				return characterRoot.name.Equals("pre_1_15_199002");
			}
			return false;
		}
	}

	private bool IsUsingNewCullingMode
	{
		get
		{
			if (!cullWeapon && !cullNonWeapon && (weaponCullings == null || weaponCullings.Length == 0))
			{
				if (nonWeaponCullings != null)
				{
					return nonWeaponCullings.Length != 0;
				}
				return false;
			}
			return true;
		}
	}

	private bool IsMeshMode => rendererMode == RendererMode.NonCharacterMesh;

	private int ActiveRendererCount
	{
		get
		{
			if (!IsMeshMode)
			{
				if (renderers == null)
				{
					return 0;
				}
				return renderers.Count;
			}
			if (meshrenderers == null)
			{
				return 0;
			}
			return meshrenderers.Count;
		}
	}

	public EStreamRefHolder HolderKind => EStreamRefHolder.ImmuneBuffHelper;

	public void ReTarget(GameObject newTarget)
	{
		ClearProps();
		ClearLists();
		characterRoot = newTarget;
		CollectRenderer();
		UpdateSelfSkinMeshRenderer();
	}

	public GameObject GetCharacterRoot()
	{
		return characterRoot;
	}

	private new void OnEnable()
	{
		if (characterRoot == null)
		{
			characterRoot = gameObject;
		}
		if (renderers != null)
		{
			EnsurePropertyBlock();
			if (matName == null)
			{
				matName = GetMatName();
			}
			CollectRenderer();
			UpdateSelfSkinMeshRenderer();
			SetProps();
		}
	}

	private void OnDisable()
	{
		RestoreFurAlpha();
		ClearProps();
		ClearLists();
	}

	protected override void Bind(IModel model)
	{
		UnBind();
		characterRoot = model.gameObject;
		if (gameObject.activeSelf)
		{
			if (matName == null)
			{
				matName = GetMatName();
			}
			CollectRenderer();
			UpdateSelfSkinMeshRenderer();
			SetProps();
			StarLinkFxShow();
		}
	}

	protected override void UnBind()
	{
		RestoreFurAlpha();
		ClearProps();
		ClearLists();
		characterRoot = null;
		selfSkinMeshRenderer = null;
	}

	void ISubEffect.StarLinkFxShow()
	{
		starLinkFxActive = 1f;
	}

	void ISubEffect.StarLinkFxHidden()
	{
		starLinkFxActive = 0f;
	}

	private void LateUpdate()
	{
		if (ActiveRendererCount != 0)
		{
			if (pendingForceRewrite)
			{
				pendingForceRewrite = false;
				SetProps();
			}
			else
			{
				SetProps(force: false);
			}
			if (setScaleToTiling && selfSkinMeshRenderer != null)
			{
				SetAdaption(selfSkinMeshRenderer);
			}
		}
	}

	private void UpdateSelfSkinMeshRenderer()
	{
		selfSkinMeshRenderer = null;
		if (characterRoot == null)
		{
			return;
		}
		List<SkinnedMeshRenderer> list = CollectionPool<List<SkinnedMeshRenderer>, SkinnedMeshRenderer>.Get();
		characterRoot.GetComponents(list);
		foreach (SkinnedMeshRenderer item in list)
		{
			if (!(item == null) && item.name.StartsWith("mesh_body") && item.name.Length == 9)
			{
				selfSkinMeshRenderer = item;
				break;
			}
		}
		list.Clear();
		CollectionPool<List<SkinnedMeshRenderer>, SkinnedMeshRenderer>.Release(list);
	}

	[ContextMenu("离线使用：设置基准体积;")]
	public void SetAll()
	{
		SetBaseSkinMeshRenderer();
		SetAdaption(selfSkinMeshRenderer);
	}

	public void SetBaseSkinMeshRenderer()
	{
		if (!(baseSkinMeshRenderer == null))
		{
			baseHeight = baseSkinMeshRenderer.bounds.size.y;
		}
	}

	public void SetAdaption(SkinnedMeshRenderer selfSkinMeshRenderer)
	{
		if (!(selfSkinMeshRenderer == null))
		{
			curHeight = selfSkinMeshRenderer.bounds.size.y;
			float textureTiling = curHeight / baseHeight;
			SetTextureTiling(textureTiling);
		}
	}

	public void SetTextureTiling(float ratio)
	{
		if (setScaleToTiling)
		{
			baseTilingOffset.x = 1f / ratio * baseTextureTiling.x;
			baseTilingOffset.y = 1f / ratio * baseTextureTiling.y;
			baseTilingOffset.z = baseTextureTiling.z;
			baseTilingOffset.w = baseTextureTiling.w;
			screenTilingOffset.x = 1f / ratio * screenTextureTiling.x;
			screenTilingOffset.y = 1f / ratio * screenTextureTiling.y;
			screenTilingOffset.z = screenTextureTiling.z;
			screenTilingOffset.w = screenTextureTiling.w;
		}
	}

	private string GetMatName()
	{
		string result = null;
		EffectMaterialHelper component = GetComponent<EffectMaterialHelper>();
		if (component != null && component.material != null)
		{
			result = component.material.name;
		}
		return result;
	}

	private int FindMaterialIndex(List<Material> materials, string shaderName, string matName)
	{
		for (int i = 0; i < materials.Count; i++)
		{
			if (!(materials.get_Item(i) == null) && !string.IsNullOrEmpty(shaderName) && !string.IsNullOrEmpty(matName) && materials.get_Item(i).shader != null && materials.get_Item(i).name.Contains(matName) && materials.get_Item(i).shader.name.Contains(shaderName))
			{
				return i;
			}
		}
		return -1;
	}

	private bool IsCulledByName(string rendererName)
	{
		if (!keepBodyFace && rendererName.Contains("mesh_bodyeffect"))
		{
			return true;
		}
		if (!keepBodyTrans && rendererName.Contains("mesh_bodytrans"))
		{
			return true;
		}
		int length = rendererName.Length;
		bool flag = rendererName.Contains("mesh_weapon");
		if (IsUsingNewCullingMode)
		{
			if (flag)
			{
				if (cullWeapon)
				{
					return true;
				}
				if (weaponCullings != null)
				{
					for (int i = 0; i < weaponCullings.Length; i++)
					{
						string text = weaponCullings[i];
						if (!string.IsNullOrEmpty(text) && length <= text.Length && rendererName.Contains(text))
						{
							return true;
						}
					}
				}
			}
			else
			{
				if (cullNonWeapon)
				{
					return true;
				}
				if (nonWeaponCullings != null)
				{
					for (int j = 0; j < nonWeaponCullings.Length; j++)
					{
						string text2 = nonWeaponCullings[j];
						if (!string.IsNullOrEmpty(text2) && length <= text2.Length && rendererName.Contains(text2))
						{
							return true;
						}
					}
				}
			}
			return false;
		}
		if (cullings != null)
		{
			for (int k = 0; k < cullings.Length; k++)
			{
				if (rendererName.MEquals(cullings[k]))
				{
					return true;
				}
			}
		}
		return false;
	}

	private Renderer GetActiveRenderer(int i)
	{
		if (!IsMeshMode)
		{
			return renderers.get_Item(i);
		}
		return meshrenderers.get_Item(i);
	}

	private void RemoveActiveRendererAt(int i)
	{
		if (IsMeshMode)
		{
			meshrenderers.RemoveAt(i);
		}
		else
		{
			renderers.RemoveAt(i);
		}
	}

	private bool ContainsRenderer(Renderer r)
	{
		if (r is MeshRenderer item)
		{
			if (meshrenderers != null)
			{
				return meshrenderers.Contains(item);
			}
			return false;
		}
		if (r is SkinnedMeshRenderer item2)
		{
			if (renderers != null)
			{
				return renderers.Contains(item2);
			}
			return false;
		}
		return false;
	}

	public void CollectRenderer()
	{
		renderers.Clear();
		meshrenderers.Clear();
		matIdxs.Clear();
		matCount.Clear();
		cachedSharedMats.Clear();
		firstMatHasFadeClip.Clear();
		if (matName == null)
		{
			matName = GetMatName();
		}
		if (characterRoot == null)
		{
			return;
		}
		switch (rendererMode)
		{
		case RendererMode.NonCharacterMesh:
		{
			List<MeshRenderer> list3 = CollectionPool<List<MeshRenderer>, MeshRenderer>.Get();
			characterRoot.GetComponentsInChildren(list3);
			for (int k = 0; k < list3.Count; k++)
			{
				MeshRenderer meshRenderer = list3.get_Item(k);
				if (!(meshRenderer == null) && !IsCulledByName(meshRenderer.name))
				{
					meshrenderers.Add(meshRenderer);
					CacheRendererMaterials(meshRenderer);
				}
			}
			CollectionPool<List<MeshRenderer>, MeshRenderer>.Release(list3);
			break;
		}
		case RendererMode.NonCharacterSkinnedMesh:
		{
			List<SkinnedMeshRenderer> list2 = CollectionPool<List<SkinnedMeshRenderer>, SkinnedMeshRenderer>.Get();
			characterRoot.GetComponentsInChildren(list2);
			for (int j = 0; j < list2.Count; j++)
			{
				SkinnedMeshRenderer skinnedMeshRenderer2 = list2.get_Item(j);
				if (!(skinnedMeshRenderer2 == null) && !IsCulledByName(skinnedMeshRenderer2.name))
				{
					renderers.Add(skinnedMeshRenderer2);
					CacheRendererMaterials(skinnedMeshRenderer2);
				}
			}
			CollectionPool<List<SkinnedMeshRenderer>, SkinnedMeshRenderer>.Release(list2);
			break;
		}
		default:
		{
			List<SkinnedMeshRenderer> list = CollectionPool<List<SkinnedMeshRenderer>, SkinnedMeshRenderer>.Get();
			characterRoot.GetComponentsInChildren(list);
			for (int i = 0; i < list.Count; i++)
			{
				SkinnedMeshRenderer skinnedMeshRenderer = list.get_Item(i);
				if (!(skinnedMeshRenderer == null))
				{
					string text = skinnedMeshRenderer.name;
					if (text.Contains("mesh_") && !IsCulledByName(text))
					{
						renderers.Add(skinnedMeshRenderer);
						CacheRendererMaterials(skinnedMeshRenderer);
					}
				}
			}
			CollectionPool<List<SkinnedMeshRenderer>, SkinnedMeshRenderer>.Release(list);
			break;
		}
		}
		lastSearchedMatName = matName;
	}

	private void CacheRendererMaterials(Renderer r)
	{
		tempSharedMaterials.Clear();
		r.GetSharedMaterials(tempSharedMaterials);
		matIdxs.Add(FindMaterialIndex(tempSharedMaterials, "ImmuneBuff", matName));
		matCount.Add(tempSharedMaterials.Count);
		firstMatHasFadeClip.Add(tempSharedMaterials.Count > 0 && tempSharedMaterials.get_Item(0) != null && tempSharedMaterials.get_Item(0).HasProperty(MaterialPropId.FadeClip));
		List<Material> list = new List<Material>(tempSharedMaterials.Count);
		list.AddRange(tempSharedMaterials);
		cachedSharedMats.Add(list);
	}

	private bool TryUpdateMaterialIndex(int i)
	{
		int activeRendererCount = ActiveRendererCount;
		if (activeRendererCount == 0 || i < 0 || i >= activeRendererCount || matCount == null || i >= matCount.Count || matIdxs == null || i >= matIdxs.Count || i >= cachedSharedMats.Count)
		{
			return false;
		}
		Renderer activeRenderer = GetActiveRenderer(i);
		if (activeRenderer == null)
		{
			return false;
		}
		tempSharedMaterials.Clear();
		activeRenderer.GetSharedMaterials(tempSharedMaterials);
		List<Material> list = cachedSharedMats.get_Item(i);
		bool flag = tempSharedMaterials.Count != list.Count || (object)matName != lastSearchedMatName;
		if (!flag)
		{
			for (int j = 0; j < tempSharedMaterials.Count; j++)
			{
				if (tempSharedMaterials.get_Item(j) != list.get_Item(j))
				{
					flag = true;
					break;
				}
			}
		}
		if (flag)
		{
			list.Clear();
			list.AddRange(tempSharedMaterials);
			matCount.set_Item(i, tempSharedMaterials.Count);
			matIdxs.set_Item(i, (tempSharedMaterials.Count == 0) ? (-1) : FindMaterialIndex(tempSharedMaterials, "ImmuneBuff", matName));
			lastSearchedMatName = matName;
			bool flag2 = tempSharedMaterials.Count > 0 && tempSharedMaterials.get_Item(0) != null && tempSharedMaterials.get_Item(0).HasProperty(MaterialPropId.FadeClip);
			while (firstMatHasFadeClip.Count < i)
			{
				firstMatHasFadeClip.Add(item: false);
			}
			if (firstMatHasFadeClip.Count == i)
			{
				firstMatHasFadeClip.Add(flag2);
			}
			else
			{
				firstMatHasFadeClip.set_Item(i, flag2);
			}
		}
		if (matIdxs.get_Item(i) > 0 && matIdxs.get_Item(i) < tempSharedMaterials.Count)
		{
			return tempSharedMaterials.get_Item(matIdxs.get_Item(i)) != null;
		}
		return false;
	}

	private void SetProps(bool force = true)
	{
		MaterialPropertyBlock materialPropertyBlock = EnsurePropertyBlock();
		if (ActiveRendererCount == 0)
		{
			return;
		}
		bool flag = force || !propsApplied;
		int activeRendererCount = ActiveRendererCount;
		if (activeRendererCount != matCount.Count || activeRendererCount != matIdxs.Count)
		{
			matIdxs.Clear();
			matCount.Clear();
			appliedFadeClips.Clear();
			cachedSharedMats.Clear();
			firstMatHasFadeClip.Clear();
			for (int i = 0; i < activeRendererCount; i++)
			{
				Renderer activeRenderer = GetActiveRenderer(i);
				if (activeRenderer == null)
				{
					matIdxs.Add(-1);
					matCount.Add(0);
					appliedFadeClips.Add(float.NaN);
					cachedSharedMats.Add(new List<Material>());
					firstMatHasFadeClip.Add(item: false);
				}
				else
				{
					CacheRendererMaterials(activeRenderer);
					appliedFadeClips.Add(float.NaN);
				}
			}
			lastSearchedMatName = matName;
			flag = true;
		}
		if (!flag)
		{
			flag = appliedSnapshot.IsChanged(this);
			if (!flag && characterRoot != null && characterRoot.transform.forward != lastForward)
			{
				flag = true;
			}
		}
		activeRendererCount = ActiveRendererCount;
		for (int num = activeRendererCount - 1; num >= 0; num--)
		{
			if (GetActiveRenderer(num) == null)
			{
				RemoveActiveRendererAt(num);
				if (num < matIdxs.Count)
				{
					matIdxs.RemoveAt(num);
				}
				if (num < matCount.Count)
				{
					matCount.RemoveAt(num);
				}
				if (num < appliedFadeClips.Count)
				{
					appliedFadeClips.RemoveAt(num);
				}
				if (num < cachedSharedMats.Count)
				{
					cachedSharedMats.RemoveAt(num);
				}
				if (num < firstMatHasFadeClip.Count)
				{
					firstMatHasFadeClip.RemoveAt(num);
				}
				flag = true;
			}
			else
			{
				int num2 = ((num < matIdxs.Count) ? matIdxs.get_Item(num) : int.MinValue);
				if (!TryUpdateMaterialIndex(num))
				{
					if (num < matIdxs.Count && matIdxs.get_Item(num) != num2)
					{
						flag = true;
					}
				}
				else
				{
					if (matIdxs.get_Item(num) != num2)
					{
						flag = true;
					}
					float num3;
					if (tempSharedMaterials.Count <= 0 || !tempSharedMaterials.get_Item(0))
					{
						num3 = 1f;
					}
					else
					{
						num3 = ((num < firstMatHasFadeClip.Count && firstMatHasFadeClip.get_Item(num)) ? tempSharedMaterials.get_Item(0).GetFloat(MaterialPropId.FadeClip) : 0f);
					}
					while (appliedFadeClips.Count < num)
					{
						appliedFadeClips.Add(float.NaN);
					}
					if (appliedFadeClips.Count == num)
					{
						appliedFadeClips.Add(num3);
						flag = true;
					}
					else
					{
						if (appliedFadeClips.get_Item(num) != num3)
						{
							flag = true;
						}
						appliedFadeClips.set_Item(num, num3);
					}
				}
			}
		}
		if (!flag)
		{
			if (!useFurAlpha && furOriginAlphas.Count > 0)
			{
				RestoreFurAlpha();
			}
			return;
		}
		activeRendererCount = ActiveRendererCount;
		for (int num4 = activeRendererCount - 1; num4 >= 0; num4--)
		{
			Renderer activeRenderer2 = GetActiveRenderer(num4);
			if (!(activeRenderer2 == null) && TryUpdateMaterialIndex(num4))
			{
				activeRenderer2.AZGetPropertyBlock("ImmuneBuffHelper", materialPropertyBlock, 0);
				fadeClip = ((num4 < appliedFadeClips.Count) ? appliedFadeClips.get_Item(num4) : 1f);
				materialPropertyBlock.SetFloat(MaterialPropId.FadeClip, fadeClip);
				materialPropertyBlock.SetFloat(IBUseVertexColorID, useVertexColor ? 1 : 0);
				materialPropertyBlock.SetFloat(OnePassZOffsetID, onePassZOffset);
				if (characterRoot != null)
				{
					materialPropertyBlock.SetVector(IBForwardID, characterRoot.transform.forward);
				}
				if ((bool)baseMap)
				{
					materialPropertyBlock.SetTexture(IBBaseMapID, baseMap);
				}
				else
				{
					materialPropertyBlock.SetTexture(IBBaseMapID, Texture2D.blackTexture);
				}
				materialPropertyBlock.SetInt(IBBasePannerID, basePanner ? 1 : 0);
				materialPropertyBlock.SetVector(IBBaseMapSTID, baseTilingOffset);
				materialPropertyBlock.SetColor(IBColorID, baseColor);
				if ((bool)screenMap)
				{
					materialPropertyBlock.SetTexture(IBScreenMapID, screenMap);
				}
				else
				{
					materialPropertyBlock.SetTexture(IBScreenMapID, Texture2D.whiteTexture);
				}
				materialPropertyBlock.SetInt(IBScreenPannerID, screenPanner ? 1 : 0);
				materialPropertyBlock.SetVector(IBScreenMapSTID, screenTilingOffset);
				materialPropertyBlock.SetColor(IBColor2ID, screenColor);
				materialPropertyBlock.SetFloat(IBRotationID, rotation);
				materialPropertyBlock.SetVector(IBSizeID, size);
				if ((bool)matcapMap)
				{
					materialPropertyBlock.SetTexture(IBMatcapID, matcapMap);
				}
				else
				{
					materialPropertyBlock.SetTexture(IBMatcapID, Texture2D.blackTexture);
				}
				materialPropertyBlock.SetColor(IBColor3ID, matcapColor);
				materialPropertyBlock.SetInt(DissolveID, UseDissolve ? 1 : 0);
				if ((bool)dissolveMap)
				{
					materialPropertyBlock.SetTexture(DissolveMapID, dissolveMap);
				}
				else
				{
					materialPropertyBlock.SetTexture(DissolveMapID, Texture2D.blackTexture);
				}
				materialPropertyBlock.SetFloat(MaterialPropId.DissolveRange, dissolveRange);
				materialPropertyBlock.SetInt(DissolvePannerID, dissolvePanner ? 1 : 0);
				materialPropertyBlock.SetVector(DissolveMapSTID, dissolveTilingOffset);
				materialPropertyBlock.SetColor(DissolveOuterColorID, dissolveOutColor);
				materialPropertyBlock.SetColor(DissolveInnerColorID, dissolveInnColor);
				materialPropertyBlock.SetFloat(DissolveEdgeWideID, dissolveEdgeWide);
				materialPropertyBlock.SetFloat(DissolveInnerWideID, dissolveInnWide);
				materialPropertyBlock.SetFloat(DissolveHardnessID, dissolveHardness);
				materialPropertyBlock.SetFloat(DissolveClipID, dissolveClip);
				materialPropertyBlock.SetInt(DissolveReversedID, dissolveReversed ? 1 : 0);
				if ((bool)dissolveMap01)
				{
					materialPropertyBlock.SetTexture(MaterialPropId.DissolveTex, dissolveMap01);
				}
				materialPropertyBlock.SetVector(DissolveTexSTID, dissolveMapTilingOffset);
				materialPropertyBlock.SetColor(MaterialPropId.DissolveColor, _DissolveColor);
				materialPropertyBlock.SetInt(UseReverseID, UseReversed ? 1 : 0);
				if (DissolveEnum == DissolveType.CustomDirDissolve)
				{
					materialPropertyBlock.SetInt(DissolveModessID, 4);
					materialPropertyBlock.SetFloat(DisMinID, DisMin);
					materialPropertyBlock.SetFloat(DisMaxID, DisMax);
					materialPropertyBlock.SetVector(DisRotateXYZID, DisRotateXYZ);
					materialPropertyBlock.SetFloat(DissolveStartYID, DissolveStartY);
					materialPropertyBlock.SetFloat(YDissolveValueID, DissolveEmissionEdge);
				}
				else
				{
					materialPropertyBlock.SetInt(DissolveModeID, 0);
					materialPropertyBlock.SetFloat(MaterialPropId.TexDissolveRange, TexDissolveRange);
				}
				materialPropertyBlock.SetFloat(TexDissolveValue01ID, DissolveValue);
				if ((bool)MaskMap)
				{
					materialPropertyBlock.SetTexture(MaterialPropId.MaskMap, MaskMap);
				}
				else
				{
					materialPropertyBlock.SetTexture(MaterialPropId.MaskMap, Texture2D.whiteTexture);
				}
				materialPropertyBlock.SetFloat(MaskIntensityID, MaskIntensity);
				materialPropertyBlock.SetInt(IBUseSmoothNormalID, useSmoothNormal ? 1 : 0);
				materialPropertyBlock.SetColor(IBOutlineColorID, outlineColor);
				materialPropertyBlock.SetFloat(IBOutlineWidthID, outlineWidth);
				materialPropertyBlock.SetFloat(OutlineOffsetID, useOutLineOffset ? 1 : 0);
				if ((bool)outlineMaskMap)
				{
					materialPropertyBlock.SetTexture(OutlineMaskMapID, outlineMaskMap);
				}
				else
				{
					materialPropertyBlock.SetTexture(OutlineMaskMapID, Texture2D.blackTexture);
				}
				materialPropertyBlock.SetVector(OutlineMaskMapSTID, offsetMapTilingOffset);
				materialPropertyBlock.SetFloat(OffsetScaleID, offsetScale);
				materialPropertyBlock.SetVector(OffsetDirID, offsetDir);
				materialPropertyBlock.SetFloat(SpeedID, offsetSpeed);
				materialPropertyBlock.SetFloat(OutlineRampID, useOutLineRamp ? 1 : 0);
				if ((bool)noiseMap)
				{
					materialPropertyBlock.SetTexture(FireNoiseMapID, noiseMap);
				}
				else
				{
					materialPropertyBlock.SetTexture(FireNoiseMapID, Texture2D.blackTexture);
				}
				if ((bool)rampTex)
				{
					materialPropertyBlock.SetTexture(RampTexID, rampTex);
				}
				else
				{
					materialPropertyBlock.SetTexture(RampTexID, Texture2D.blackTexture);
				}
				materialPropertyBlock.SetVector(FireNoiseMapSTID, noiseMapTilingOffset);
				materialPropertyBlock.SetVector(RampOffsetDirID, rampOffsetDir);
				materialPropertyBlock.SetFloat(RampSpeed1ID, rampSpeed);
				materialPropertyBlock.SetFloat(RampDisturbanceScaleID, rampDisturbanceScale);
				materialPropertyBlock.SetFloat(DisturbanceSpeedID, disturbanceSpeed);
				materialPropertyBlock.SetFloat(MaterialPropId.FresnelPower, fresnelPower);
				materialPropertyBlock.SetFloat(MaterialPropId.FresnelScale, fresnelScale);
				materialPropertyBlock.SetColor(MaterialPropId.FresnelColor, fresnelColor);
				materialPropertyBlock.SetInt(MaterialPropId.FresnelMode, (int)fresnelMode);
				materialPropertyBlock.SetFloat(MaterialPropId.AlphaIntensity, alpha);
				materialPropertyBlock.SetFloat(StarLinkFxActiveID, starLinkFxActive);
				activeRenderer2.AZSetPropertyBlock("ImmuneBuffHelper", materialPropertyBlock, matIdxs.get_Item(num4));
			}
		}
		appliedSnapshot.Capture(this);
		lastForward = ((characterRoot != null) ? characterRoot.transform.forward : Vector3.zero);
		propsApplied = true;
		SetFurAlpha();
	}

	private void SetFurAlpha()
	{
		if (!useFurAlpha)
		{
			RestoreFurAlpha();
		}
		else
		{
			if (renderers == null && meshrenderers == null)
			{
				return;
			}
			int activeRendererCount = ActiveRendererCount;
			for (int i = 0; i < activeRendererCount; i++)
			{
				Renderer activeRenderer = GetActiveRenderer(i);
				if (activeRenderer == null || !HasFurAlphaMaterial(activeRenderer) || !RendererMaterialInstanceManager.TryGetWritableMaterials(activeRenderer, "ImmuneBuffHelper", furWritableMaterials))
				{
					continue;
				}
				foreach (Material furWritableMaterial in furWritableMaterials)
				{
					if (!(furWritableMaterial == null) && furWritableMaterial.HasProperty(FurAlphaID))
					{
						if (!furOriginAlphas.ContainsKey(furWritableMaterial))
						{
							furOriginAlphas.Add(furWritableMaterial, furWritableMaterial.GetFloat(FurAlphaID));
						}
						furWritableMaterial.SetFloat(FurAlphaID, furAlpha);
					}
				}
				furWritableMaterials.Clear();
			}
		}
	}

	private bool HasFurAlphaMaterial(Renderer r)
	{
		furSharedMaterials.Clear();
		r.GetSharedMaterials(furSharedMaterials);
		bool result = false;
		foreach (Material furSharedMaterial in furSharedMaterials)
		{
			if (furSharedMaterial != null && furSharedMaterial.HasProperty(FurAlphaID))
			{
				result = true;
				break;
			}
		}
		furSharedMaterials.Clear();
		return result;
	}

	private void RestoreFurAlpha()
	{
		if (furOriginAlphas.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<Material, float> furOriginAlpha in furOriginAlphas)
		{
			if ((bool)furOriginAlpha.Key)
			{
				furOriginAlpha.Key.SetFloat(FurAlphaID, furOriginAlpha.Value);
			}
		}
		furOriginAlphas.Clear();
	}

	private void ClearProps()
	{
		int activeRendererCount = ActiveRendererCount;
		if (activeRendererCount == 0 || props == null)
		{
			return;
		}
		ImmuneBuffHelper[] array = ((characterRoot != null) ? characterRoot.GetComponentsInChildren<ImmuneBuffHelper>() : null);
		for (int i = 0; i < activeRendererCount; i++)
		{
			Renderer activeRenderer = GetActiveRenderer(i);
			if (i == 0 || !(activeRenderer != null))
			{
				continue;
			}
			if (array != null)
			{
				bool flag = false;
				ImmuneBuffHelper immuneBuffHelper = null;
				foreach (ImmuneBuffHelper immuneBuffHelper2 in array)
				{
					if (!(immuneBuffHelper2 == null) && (object)immuneBuffHelper2 != this && immuneBuffHelper2.isActiveAndEnabled && !(immuneBuffHelper2.matName != matName) && immuneBuffHelper2.ContainsRenderer(activeRenderer))
					{
						flag = true;
						immuneBuffHelper = immuneBuffHelper2;
						break;
					}
				}
				if (flag)
				{
					immuneBuffHelper.pendingForceRewrite = true;
					continue;
				}
			}
			if (TryUpdateMaterialIndex(i))
			{
				props.Clear();
				activeRenderer.AZSetPropertyBlock("ImmuneBuffHelper", props, matIdxs.get_Item(i));
			}
		}
	}

	private void ClearLists()
	{
		renderers?.Clear();
		meshrenderers?.Clear();
		matIdxs.Clear();
		matCount.Clear();
		tempSharedMaterials.Clear();
		furSharedMaterials.Clear();
		furWritableMaterials.Clear();
		appliedFadeClips.Clear();
		cachedSharedMats.Clear();
		firstMatHasFadeClip.Clear();
		propsApplied = false;
		pendingForceRewrite = false;
	}

	private MaterialPropertyBlock EnsurePropertyBlock()
	{
		return props ?? (props = new MaterialPropertyBlock());
	}

	private float ParamRemap(float ori, AnimationCurve curve, float min, float max)
	{
		if (forceRatio)
		{
			return 1f;
		}
		return Mathf.Clamp(curve.Evaluate(ori), min, max);
	}

	public void CaptureStreamRefs(List<StreamRefSlot> outSlots)
	{
		if (!(characterRoot == null) && !(characterRoot == gameObject))
		{
			outSlots.Add(new StreamRefSlot
			{
				slot = 0,
				target = characterRoot.transform
			});
		}
	}

	public void RestoreStreamRef(int slot, Transform target)
	{
		if (slot == 0)
		{
			ReTarget(target.gameObject);
		}
	}
}
