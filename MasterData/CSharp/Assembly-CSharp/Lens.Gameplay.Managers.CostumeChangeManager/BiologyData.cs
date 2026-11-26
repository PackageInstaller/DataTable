using System;
using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Log;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using Lens.Gameplay.Tools.MagicaCloth;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering.Azur;
using UnityEngine.Rendering.Azur.Quality;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

[ExecuteAlways]
public class BiologyData : MonoBehaviour
{
	[Serializable]
	public class BoneTransform
	{
		public bool isBaseBone;

		public Transform tran;

		public bool isSkinBone;

		public int nameHash;

		public int parentHash;
	}

	public struct BlendShapeInfo
	{
		public string blendShapeName;

		public int blendShapeIndex;

		public int rendererIndex;
	}

	[Serializable]
	public class MagicaClothCollider
	{
		public int nameHash;

		public ColliderComponent Component;
	}

	[Serializable]
	public class MagicaClothData
	{
		public int nameHash;

		public BaseCloth component;

		public float DefBlendWeight { get; set; }
	}

	public enum EUpdateWhenScreenOffLayer
	{
		Default,
		Render,
		Battle,
		Lod,
		Timeline,
		Editor
	}

	public enum ELodLayer
	{
		Default,
		GameplayQuality,
		Preview
	}

	public string raceType;

	private bool m_hide;

	public PartAsset.LodLv theoryLodLv;

	public bool lockLod;

	public int theoryShadowLodLv;

	public bool isSync;

	public float capsuleAOIntensity = 1f;

	public float capsuleCompress = 1f;

	private float m_cameraFade = 1f;

	private float m_skillFade = 1f;

	private float m_otherFade = 1f;

	private float m_dissolveValue;

	private float m_outlineFadeValue = 1f;

	private bool m_fadeOn;

	public float animDissolveValue;

	public int entityId;

	public EEntityType entityType;

	private bool updateBone;

	private bool m_MagicaClothActive = true;

	public bool m_DisableShadow;

	public Action<PartAsset.PartType, PartAsset.LodLv> updateLodAction;

	public Bounds m_characterbounds;

	public bool canFrusturmCull = true;

	public bool useMagicaCloth = true;

	[Header("MagicaCloth2配置")]
	private bool useMagica2;

	private QualityAgent<AzurCharacterLodSettings> _lodSetting;

	private bool m_iceOn;

	private int m_layerIndex = 7;

	public List<float> lodSections = new List<float> { 0.5f, 0.25f, 0.1f, 0f };

	public List<float> shadowLodSections = new List<float> { 0.8f, 0.5f, 0.05f, 0f };

	public List<string> partNames = new List<string>();

	public List<PartData> prePartList = new List<PartData>();

	public List<BoneTransform> preBoneHashList = new List<BoneTransform>();

	public List<SkinnedMeshRenderer> preRenderers = new List<SkinnedMeshRenderer>();

	public CustomMatParamAsset matParamAsset;

	public Dictionary<string, PartData> partDict = new Dictionary<string, PartData>();

	public Dictionary<int, BoneTransform> boneHashDict = new Dictionary<int, BoneTransform>();

	public Dictionary<string, SkinnedMeshRenderer> rendererDict = new Dictionary<string, SkinnedMeshRenderer>();

	public UnityEvent<BiologyData> biologyBoneUpdatedEvent = new UnityEvent<BiologyData>();

	public List<BoneData> customBoneList = new List<BoneData>();

	public PlayableAnimator animator;

	public ModelControl modelControl;

	public bool decorateInitialed;

	public ClothesControl m_decorateControl;

	private bool isInit;

	private bool m_isRegister;

	private Dictionary<PartAsset.PartType, List<CustomBase>> dict = new Dictionary<PartAsset.PartType, List<CustomBase>>();

	private Dictionary<int, List<CustomBase>> eyeDict = new Dictionary<int, List<CustomBase>>();

	private int m_tempPartType;

	private int m_tempPartIndex;

	public bool isDestroy;

	[SerializeField]
	private Camera m_camera;

	private bool m_isChange = true;

	private PartAsset.PartType m_faceType;

	public Vector3 centerOffset = new Vector3(0f, 1f, 0f);

	public float halfHeight = 0.5f;

	public float shadowHalfLength = 1.5f;

	[SerializeField]
	[Range(0f, 100f)]
	private int m_priority;

	private CharacterShadowFeature.ShadowParam m_param;

	private CharacterShadowFeature.ShadowParam m_selfShadowParam;

	[SerializeField]
	private bool m_enableSelfShadow;

	public Transform globalTran;

	private Transform m_rootRecordTran;

	private Transform m_headTran;

	private int m_globalHash;

	private int m_rootRecordHash;

	private int m_headHash;

	private int m_hipsHash;

	private Vector3 m_forwardWS;

	private Vector3 m_leftWS;

	public bool isUpdateBone = true;

	private List<int> tempBoneHashList = new List<int>();

	private Dictionary<string, MatParamAssetData> m_matParamAssetDict = new Dictionary<string, MatParamAssetData>();

	private Dictionary<int, MatParamAssetData> m_eyeMatParamAssetDict = new Dictionary<int, MatParamAssetData>();

	public List<MagicaClothCollider> preColliders = new List<MagicaClothCollider>();

	public Dictionary<int, MagicaClothCollider> colliderDict = new Dictionary<int, MagicaClothCollider>();

	private float m_MagicBlendWeight = 1f;

	public Dictionary<int, float> magicClothTypeWeights = Enum.GetValues(typeof(EMagicClothType)).Cast<EMagicClothType>().ToDictionary((EMagicClothType item) => (int)item, (EMagicClothType item) => 1f);

	public List<MagicaClothData> preMagicaCloths = new List<MagicaClothData>();

	public Dictionary<int, MagicaClothData> magicaClothDict = new Dictionary<int, MagicaClothData>();

	public List<MagicaClothPartData> preMagicaClothPartData = new List<MagicaClothPartData>();

	public Dictionary<string, MagicaClothPartData> magicaClothPartDict = new Dictionary<string, MagicaClothPartData>();

	private EnumSetter<bool, EUpdateWhenScreenOffLayer> m_updateWhenScreenSetter;

	private EnumSetter<PartAsset.LodLv, ELodLayer> m_lodSetter;

	private int m_tickCount = -1;

	public QualityAgent<AzurCharacterLodSettings> LodSetting
	{
		get
		{
			if (_lodSetting == null)
			{
				_lodSetting = AzurQuality.RegisterAgent<AzurCharacterLodSettings>("Character LOD");
			}
			return _lodSetting;
		}
	}

	public bool disableShadow
	{
		get
		{
			return m_DisableShadow;
		}
		set
		{
			m_DisableShadow = value;
			param.enableShow = !m_DisableShadow;
		}
	}

	public bool magicaClothActive
	{
		get
		{
			if (m_MagicaClothActive)
			{
				return ModelManager.EnableMagicCloth;
			}
			return false;
		}
		set
		{
			if (m_MagicaClothActive != value)
			{
				m_MagicaClothActive = value;
				UpdateMagicaClothActive();
			}
		}
	}

	public float fade => Mathf.Min(Mathf.Min(m_cameraFade, m_skillFade), m_otherFade);

	public float CameraFade
	{
		get
		{
			return m_cameraFade;
		}
		set
		{
			if (!Mathf.Approximately(m_cameraFade, value))
			{
				m_cameraFade = value;
				UpdateAllPartFade();
			}
		}
	}

	public float SkillFade
	{
		get
		{
			return m_skillFade;
		}
		set
		{
			if (!Mathf.Approximately(m_skillFade, value))
			{
				m_skillFade = value;
				UpdateAllPartFade();
			}
		}
	}

	public float otherFade
	{
		get
		{
			return m_otherFade;
		}
		set
		{
			if (!Mathf.Approximately(m_otherFade, value))
			{
				m_otherFade = value;
				UpdateAllPartFade();
			}
		}
	}

	public float dissolveValue
	{
		get
		{
			return m_dissolveValue;
		}
		set
		{
			if (!Mathf.Approximately(m_dissolveValue, value))
			{
				m_dissolveValue = value;
				animDissolveValue = value;
				UpdateAllPartDissolve();
			}
		}
	}

	public float outlineFadeValue
	{
		get
		{
			return m_outlineFadeValue;
		}
		set
		{
			if (!Mathf.Approximately(m_outlineFadeValue, value))
			{
				m_outlineFadeValue = value;
				UpdateAllPartOutlineFade();
			}
		}
	}

	public bool fadeOn
	{
		get
		{
			return m_fadeOn;
		}
		set
		{
			if (m_fadeOn != value)
			{
				m_fadeOn = value;
				UpdateAllPartFadeOn();
			}
		}
	}

	public bool iceOn
	{
		get
		{
			return m_iceOn;
		}
		set
		{
			if (m_iceOn != value)
			{
				m_iceOn = value;
				UpdateAllPartIceOn();
			}
		}
	}

	public int layerIndex
	{
		get
		{
			return m_layerIndex;
		}
		set
		{
			m_layerIndex = value;
			UpdateLayerIndex();
		}
	}

	public bool hide
	{
		get
		{
			return m_hide;
		}
		set
		{
			if (m_hide == value)
			{
				return;
			}
			m_hide = value;
			foreach (PartData value2 in partDict.Values)
			{
				value2.UpdateHide(m_hide);
			}
			SetRenderEnable(!value);
		}
	}

	private bool isRegister
	{
		set
		{
			if (m_isRegister == value)
			{
				return;
			}
			m_isRegister = value;
			if (value)
			{
				UpdateRendererUnit();
				RenderDataHub.Instance.CharacterShadowData.RegisterCharacter(param, priority > 0);
				if (enableSelfShadow)
				{
					RenderDataHub.Instance.CharacterShadowData.RegisterCharacter(selfShadowParam, reorder: true);
				}
			}
			else
			{
				RenderDataHub.Instance.CharacterShadowData.UnregisterCharacter(param);
				if (enableSelfShadow)
				{
					RenderDataHub.Instance.CharacterShadowData.UnregisterCharacter(selfShadowParam);
				}
			}
		}
	}

	public Camera camera
	{
		get
		{
			if (m_camera == null)
			{
				if (!Application.isPlaying)
				{
					m_camera = Camera.main;
					if (m_camera == null)
					{
						Debug.LogError("请在场景中添加主相机");
					}
				}
				else
				{
					m_camera = CameraManager.mainCamera;
					if (m_camera == null)
					{
						m_camera = Camera.main;
					}
				}
			}
			return m_camera;
		}
	}

	public CharacterShadowFeature.ShadowParam param
	{
		get
		{
			if (m_param == null)
			{
				m_param = new CharacterShadowFeature.ShadowParam
				{
					renderUnits = new List<CharacterShadowFeature.RenderUnit>(),
					offset = centerOffset,
					halfLength = shadowHalfLength,
					characterbounds = m_characterbounds,
					canFrusturmCull = canFrusturmCull,
					transform = transform,
					priority = priority,
					lodLevel = theoryShadowLodLv,
					isSelfShadow = false,
					enableShow = !m_DisableShadow
				};
			}
			m_param.characterbounds = m_characterbounds;
			return m_param;
		}
	}

	public CharacterShadowFeature.ShadowParam selfShadowParam
	{
		get
		{
			if (m_selfShadowParam == null && enableSelfShadow)
			{
				m_selfShadowParam = new CharacterShadowFeature.ShadowParam
				{
					offset = centerOffset,
					halfLength = shadowHalfLength * 0.5f,
					characterbounds = m_characterbounds,
					transform = transform,
					priority = 100,
					canFrusturmCull = canFrusturmCull,
					isSelfShadow = true,
					lodLevel = theoryShadowLodLv,
					renderUnits = param.renderUnits
				};
				m_selfShadowParam.characterbounds = m_characterbounds;
				foreach (CharacterShadowFeature.RenderUnit renderUnit in param.renderUnits)
				{
					Material material = renderUnit.material;
					if ((bool)material)
					{
						EffectUtility.SetReceiveSelfShadow(material, enable: true);
					}
				}
			}
			return m_selfShadowParam;
		}
	}

	public int priority
	{
		get
		{
			return m_priority;
		}
		set
		{
			if (m_priority != value)
			{
				m_priority = value;
				m_param.priority = value;
				RenderDataHub.Instance.CharacterShadowData.SortByPriority();
			}
		}
	}

	public bool enableSelfShadow
	{
		get
		{
			return m_enableSelfShadow;
		}
		set
		{
			if (m_enableSelfShadow == value)
			{
				return;
			}
			m_enableSelfShadow = value;
			foreach (CharacterShadowFeature.RenderUnit renderUnit in param.renderUnits)
			{
				Material material = renderUnit.material;
				if ((bool)material)
				{
					EffectUtility.SetReceiveSelfShadow(material, value);
				}
			}
			if (m_isRegister)
			{
				if (value)
				{
					RenderDataHub.Instance.CharacterShadowData.RegisterCharacter(selfShadowParam, reorder: true);
				}
				else
				{
					RenderDataHub.Instance.CharacterShadowData.UnregisterCharacter(selfShadowParam);
				}
			}
		}
	}

	public float MagicBlendWeight
	{
		get
		{
			return m_MagicBlendWeight;
		}
		set
		{
			m_MagicBlendWeight = math.clamp(value, 0f, 1f);
			foreach (KeyValuePair<int, MagicaClothData> item in magicaClothDict)
			{
				BaseCloth component = item.Value.component;
				component.BlendWeight = m_MagicBlendWeight * item.Value.DefBlendWeight * magicClothTypeWeights.get_Item((int)component.magicClothType);
			}
		}
	}

	public EnumSetter<bool, EUpdateWhenScreenOffLayer> updateWhenScreenSetter
	{
		get
		{
			if (m_updateWhenScreenSetter == null)
			{
				m_updateWhenScreenSetter = SetterStorage.GetEnumSetter<bool, EUpdateWhenScreenOffLayer>(defVal: false);
				m_updateWhenScreenSetter.TryApply(val: false, EUpdateWhenScreenOffLayer.Default);
				if (GameStartNew.Instance == null)
				{
					m_updateWhenScreenSetter.TryApply(val: true, EUpdateWhenScreenOffLayer.Editor);
				}
				m_updateWhenScreenSetter.onValueChanged += OnSetterChanged_UpdateWhenScreenOff;
			}
			return m_updateWhenScreenSetter;
		}
	}

	public EnumSetter<PartAsset.LodLv, ELodLayer> lodSetter
	{
		get
		{
			if (m_lodSetter == null)
			{
				m_lodSetter = SetterStorage.GetEnumSetter<PartAsset.LodLv, ELodLayer>(PartAsset.LodLv.lod0);
				if (lockLod)
				{
					m_lodSetter.TryApply(theoryLodLv, ELodLayer.Preview);
				}
				else
				{
					m_lodSetter.TryApply(theoryLodLv, ELodLayer.Default);
				}
				m_lodSetter.onValueChanged += OnSetterChanged_Lod;
			}
			return m_lodSetter;
		}
	}

	private void UpdateLayerIndex()
	{
		foreach (KeyValuePair<string, SkinnedMeshRenderer> item in rendererDict)
		{
			item.Value.gameObject.layer = m_layerIndex;
		}
	}

	public void SetRendererLayer(string layerName)
	{
		foreach (SkinnedMeshRenderer value in rendererDict.Values)
		{
			value.gameObject.layer = LayerMask.NameToLayer(layerName);
		}
	}

	private void Awake()
	{
		UpdateBounds();
	}

	private void Start()
	{
		Init();
	}

	private void OnEnable()
	{
		SetRenderEnable(isEnable: true);
		ResetRendererBlendShape();
	}

	private void OnDisable()
	{
		SetRenderEnable(isEnable: false);
	}

	public void ResetData()
	{
		isInit = false;
		Init();
	}

	public void SetRenderEnable(bool isEnable)
	{
		isRegister = isEnable;
	}

	public void ResetRendererBlendShape()
	{
		foreach (PartData value in partDict.Values)
		{
			value.ClearBlendShape();
		}
	}

	public void Init()
	{
		if (isInit)
		{
			return;
		}
		isInit = true;
		m_faceType = PartAsset.PartType.biologyFace;
		m_globalHash = Animator.StringToHash("Global");
		m_rootRecordHash = Animator.StringToHash("rootRecord");
		m_headHash = Animator.StringToHash("Head");
		m_hipsHash = Animator.StringToHash("Hips");
		boneHashDict.Clear();
		partDict.Clear();
		for (int i = 0; i < preBoneHashList.Count; i++)
		{
			boneHashDict.Add(preBoneHashList.get_Item(i).nameHash, preBoneHashList.get_Item(i));
		}
		for (int j = 0; j < prePartList.Count; j++)
		{
			partDict.Add(prePartList.get_Item(j).partName, prePartList.get_Item(j));
		}
		for (int k = 0; k < preRenderers.Count; k++)
		{
			if ((bool)preRenderers.get_Item(k))
			{
				preRenderers.get_Item(k).updateWhenOffscreen = updateWhenScreenSetter.value;
				string key = preRenderers.get_Item(k).name;
				SkinnedMeshRenderer value = preRenderers.get_Item(k);
				rendererDict.Add(key, value);
			}
		}
		for (int l = 0; l < preMagicaCloths.Count; l++)
		{
			magicaClothDict.Add(preMagicaCloths.get_Item(l).nameHash, preMagicaCloths.get_Item(l));
			preMagicaCloths.get_Item(l).DefBlendWeight = preMagicaCloths.get_Item(l).component.BlendWeight;
		}
		for (int m = 0; m < preMagicaClothPartData.Count; m++)
		{
			magicaClothPartDict.Add(preMagicaClothPartData.get_Item(m).partName, preMagicaClothPartData.get_Item(m));
		}
		m_MagicaClothActive &= useMagicaCloth;
		InitBone();
		UpdateLod(isRefresh: false);
		UpdateAllPartFade();
		UpdateAllPartOutlineFade();
		UpdateAllPart(lodSetter.layer == ELodLayer.Default);
		UpdateMatParamDict();
		UpdateLayerIndex();
		if (useMagicaCloth)
		{
			UpdateAllMagicaCloth();
		}
	}

	public void SetTheoryShadowLodLv(int theoryShadowLodLv)
	{
		if (theoryShadowLodLv < LodSetting.Data.CharacterMaxLodLevel)
		{
			theoryShadowLodLv = LodSetting.Data.CharacterMaxLodLevel;
		}
		this.theoryShadowLodLv = theoryShadowLodLv;
		param.lodLevel = this.theoryShadowLodLv;
	}

	public PartAsset.LodLv GetMaxTheoryLodLv(PartAsset.LodLv lodLv)
	{
		if ((int)lodLv < LodSetting.Data.CharacterMaxLodLevel)
		{
			lodLv = (PartAsset.LodLv)LodSetting.Data.CharacterMaxLodLevel;
		}
		return lodLv;
	}

	public void AddMatParamAsset(CustomMatParamAsset matParamAsset)
	{
		this.matParamAsset = matParamAsset;
		UpdateMatParamDict();
	}

	private void UpdateAllPartRenderLayerMask()
	{
	}

	private void UpdateAllPartFade()
	{
		foreach (PartData value in partDict.Values)
		{
			value.SetFade(fade);
		}
		UpdateAllPartRenderLayerMask();
	}

	private void UpdateAllPartDissolve()
	{
		foreach (PartData value in partDict.Values)
		{
			value.SetDissolveValue(dissolveValue);
		}
	}

	private void UpdateAllPartOutlineFade()
	{
		foreach (PartData value in partDict.Values)
		{
			value.SetOutlineFade(outlineFadeValue);
		}
	}

	private void UpdateAllPartFadeOn()
	{
		foreach (PartData value in partDict.Values)
		{
			value.SetFadeOn(fadeOn);
		}
	}

	private void UpdateAllPartIceOn()
	{
		foreach (PartData value in partDict.Values)
		{
			value.SetIceOn(m_iceOn);
		}
	}

	private void AddGeneralDict(PartAsset.PartType partType, CustomBase customParam)
	{
		if (!dict.ContainsKey(partType))
		{
			dict.set_Item(partType, new List<CustomBase>());
		}
		dict.get_Item(partType).Add(customParam);
	}

	private void AddEyeDict(int eyeIndex, CustomBase customParam)
	{
		if (!eyeDict.ContainsKey(eyeIndex))
		{
			eyeDict.set_Item(eyeIndex, new List<CustomBase>());
		}
		CustomBase customBase = customParam.Copy();
		customBase.rendererNames.Clear();
		customBase.rendererNames.Add((eyeIndex == 0) ? "mesh_eyel" : "mesh_eyer");
		eyeDict.get_Item(eyeIndex).Add(customBase);
	}

	private void AddCustomBase(CustomBase customBase)
	{
		m_tempPartType = (int)customBase.partType;
		m_tempPartIndex = 0;
		while (m_tempPartType > 0)
		{
			m_tempPartType >>= 1;
			m_tempPartIndex++;
			if ((m_tempPartType & 1) == 1)
			{
				AddGeneralDict((PartAsset.PartType)(1 << m_tempPartIndex), customBase);
			}
		}
	}

	public void UpdateMatParamDict()
	{
		dict.Clear();
		eyeDict.Clear();
		if (!matParamAsset.IsNull())
		{
			foreach (CustomMatParam datum in matParamAsset.data)
			{
				UpdateMatParamData(datum);
			}
		}
		foreach (MatParamAssetData value in m_matParamAssetDict.Values)
		{
			if (value.GetMatParam() == null)
			{
				Debug.LogError("未加载到: " + value.matParamAssetName + " 颜色配置");
			}
			else
			{
				UpdateMatParamData(value.GetMatParam());
			}
		}
		foreach (KeyValuePair<int, MatParamAssetData> item in m_eyeMatParamAssetDict)
		{
			CustomMatParam matParam = item.Value.GetMatParam();
			if (matParam == null)
			{
				Debug.LogError("未加载到: " + item.Value.matParamAssetName + " 眼睛颜色配置");
				continue;
			}
			CustomColor[] customColors = matParam.customColors;
			foreach (CustomColor customParam in customColors)
			{
				AddEyeDict(item.Key, customParam);
			}
			CustomFloat[] customFloats = matParam.customFloats;
			foreach (CustomFloat customParam2 in customFloats)
			{
				AddEyeDict(item.Key, customParam2);
			}
			CustomTex[] customTextures = matParam.customTextures;
			foreach (CustomTex customParam3 in customTextures)
			{
				AddEyeDict(item.Key, customParam3);
			}
			CustomKeyWord[] customKeywords = matParam.customKeywords;
			foreach (CustomKeyWord customParam4 in customKeywords)
			{
				AddEyeDict(item.Key, customParam4);
			}
		}
		UpdateColor();
	}

	public void UpdateMatParamData(CustomMatParam matParam)
	{
		if (matParam.colorType == NewMatParamConfigSO.ChangeColorType.eye)
		{
			int num = matParam.customEnums[0].selectValue;
			for (int i = 0; i < 2; i++)
			{
				num >>= 1;
				if ((num & 1) == 1)
				{
					CustomColor[] customColors = matParam.customColors;
					foreach (CustomColor customParam in customColors)
					{
						AddEyeDict(i, customParam);
					}
					CustomFloat[] customFloats = matParam.customFloats;
					foreach (CustomFloat customParam2 in customFloats)
					{
						AddEyeDict(i, customParam2);
					}
					CustomTex[] customTextures = matParam.customTextures;
					foreach (CustomTex customParam3 in customTextures)
					{
						AddEyeDict(i, customParam3);
					}
					CustomKeyWord[] customKeywords = matParam.customKeywords;
					foreach (CustomKeyWord customParam4 in customKeywords)
					{
						AddEyeDict(i, customParam4);
					}
				}
			}
		}
		else
		{
			CustomColor[] customColors = matParam.customColors;
			foreach (CustomColor customBase in customColors)
			{
				AddCustomBase(customBase);
			}
			CustomFloat[] customFloats = matParam.customFloats;
			foreach (CustomFloat customBase2 in customFloats)
			{
				AddCustomBase(customBase2);
			}
			CustomTex[] customTextures = matParam.customTextures;
			foreach (CustomTex customBase3 in customTextures)
			{
				AddCustomBase(customBase3);
			}
			CustomKeyWord[] customKeywords = matParam.customKeywords;
			foreach (CustomKeyWord customBase4 in customKeywords)
			{
				AddCustomBase(customBase4);
			}
		}
	}

	public void UpdateColor()
	{
		foreach (PartData value2 in partDict.Values)
		{
			value2.ClearColor();
			if (dict.TryGetValue(value2.partType, out var value))
			{
				value2.UpdateMaterialData(value);
				value2.SetFade(fade);
				value2.SetOutlineFade(outlineFadeValue);
			}
			if (value2.partType == PartAsset.PartType.eyelash)
			{
				foreach (KeyValuePair<int, List<CustomBase>> item in eyeDict)
				{
					value2.UpdateMaterialData(item.Value);
					value2.SetFade(fade);
					value2.SetOutlineFade(outlineFadeValue);
				}
			}
			value2.UpdatePropertyBlock();
		}
		UpdateFaceDirection();
	}

	public void ChangeColor(Renderer renderer, string key, Color color)
	{
		foreach (PartData value in partDict.Values)
		{
			foreach (RendererData renderer2 in value.renderers)
			{
				_ = renderer == renderer2.renderer;
			}
		}
	}

	public void UpdateRaceBone()
	{
		BodyBoneAsset bodyBoneAsset = PartIndexerManager.Instance.GetBodyBoneAsset(raceType);
		if (!bodyBoneAsset.IsNull())
		{
			for (int i = 0; i < bodyBoneAsset.bones.Length; i++)
			{
				AddBone(bodyBoneAsset.bones[i], isBaseBone: true);
			}
		}
		PartIndexerManager.Instance.ReleaseBodyBoneAsset(raceType);
		for (int j = 0; j < customBoneList.Count; j++)
		{
			AddBone(customBoneList.get_Item(j), isBaseBone: true);
		}
	}

	public void RebuildBone()
	{
		if (Application.isPlaying)
		{
			UnityEngine.Object.Destroy(globalTran.gameObject);
		}
		else
		{
			UnityEngine.Object.DestroyImmediate(globalTran.gameObject);
		}
		boneHashDict.Clear();
		InitBone();
		UpdateAllMagicaCloth();
	}

	public void GetRenderers(List<SkinnedMeshRenderer> renderers)
	{
		foreach (SkinnedMeshRenderer value in rendererDict.Values)
		{
			renderers.Add(value);
		}
	}

	public SkinnedMeshRenderer GetRenderer(string rendererName)
	{
		if (rendererDict.TryGetValue(rendererName, out var value))
		{
			return value;
		}
		Transform transform = base.transform.Find(rendererName);
		if (transform == null)
		{
			GameObject gameObject = new GameObject(rendererName)
			{
				layer = m_layerIndex
			};
			transform = gameObject.transform;
			transform.SetParent(base.transform);
			transform.localPosition = Vector3.zero;
			transform.localRotation = Quaternion.identity;
			transform.localScale = Vector3.one;
			value = gameObject.AddComponent<SkinnedMeshRenderer>();
			if (modelControl != null)
			{
				modelControl.components.Add(value);
			}
		}
		else
		{
			value = transform.GetOrAddComponent<SkinnedMeshRenderer>();
		}
		value.updateWhenOffscreen = updateWhenScreenSetter.value;
		value.rootBone = globalTran;
		rendererDict.Add(rendererName, value);
		return value;
	}

	public void UpdateAllPart(bool isPreLoad = false)
	{
		if (isInit)
		{
			for (int i = 0; i < partNames.Count; i++)
			{
				UpdatePart(partNames.get_Item(i), isPreLoad);
			}
			updateBone |= isUpdateBone;
		}
	}

	public void UpdatePart(string partName, bool isPreLoad = false)
	{
		if (!partDict.TryGetValue(partName, out var value))
		{
			value = new PartData(this, partName);
			value.UpdateLod(theoryLodLv, isPreLoad, isSync);
			partDict.Add(partName, value);
			value.SetFade(fade);
			value.SetOutlineFade(outlineFadeValue);
		}
		else
		{
			value.UpdateLod(theoryLodLv, isPreLoad, isSync);
		}
	}

	public void AddPart(string partName)
	{
		if (!partNames.Contains(partName))
		{
			partNames.Add(partName);
		}
		if (isInit)
		{
			UpdatePart(partName);
			UpdateMagicaCloth(partName);
			m_isChange = true;
		}
	}

	public void RemovePart(string partName)
	{
		for (int num = partNames.Count - 1; num >= 0; num--)
		{
			if (partName == partNames.get_Item(num))
			{
				partNames.RemoveAt(num);
				partDict.get_Item(partName).Dispose();
				partDict.Remove(partName);
				magicaClothPartDict.get_Item(partName).Dispose();
				magicaClothPartDict.Remove(partName);
			}
		}
	}

	public void ClearAllPart()
	{
		foreach (PartData value in partDict.Values)
		{
			value.Dispose();
		}
		partDict.Clear();
		partNames.Clear();
		prePartList.Clear();
		foreach (KeyValuePair<string, MagicaClothPartData> item in magicaClothPartDict)
		{
			item.Value.Dispose();
		}
		magicaClothPartDict.Clear();
		ClearAdditionBone();
	}

	private void OnDestroy()
	{
		isDestroy = true;
		foreach (PartData value in partDict.Values)
		{
			value.Dispose();
		}
		partDict.Clear();
		ClearAllSetter();
	}

	public void UpdateRendererUnit(List<CharacterShadowFeature.RenderUnit> otherPartRenderUnits = null)
	{
		param.renderUnits.Clear();
		if (otherPartRenderUnits != null && otherPartRenderUnits.Count > 0)
		{
			param.renderUnits.AddRange(otherPartRenderUnits);
		}
		foreach (CharacterShadowFeature.RenderUnit renderUnit in param.renderUnits)
		{
			Material material = renderUnit.material;
			if ((bool)material)
			{
				EffectUtility.SetReceiveSelfShadow(material, enableSelfShadow);
			}
		}
	}

	private void OnValidate()
	{
		enableSelfShadow = m_enableSelfShadow;
	}

	public void FaceDirectionCheck()
	{
		if (m_headTran != null)
		{
			if (Vector3.Distance(m_headTran.up, m_forwardWS) > 0f || Vector3.Distance(m_headTran.forward, m_leftWS) > 0f)
			{
				m_isChange = true;
				m_forwardWS = m_headTran.up;
				m_leftWS = m_headTran.forward;
			}
			if (m_isChange)
			{
				m_isChange = false;
				UpdateFaceDirection();
			}
		}
	}

	public void UpdateBone()
	{
		if (!updateBone)
		{
			return;
		}
		updateBone = false;
		if (animator != null)
		{
			foreach (PartData value in partDict.Values)
			{
				value.ClearBlendShape();
			}
			animator.Rebind();
		}
		if (useMagicaCloth)
		{
			UpdateAllMagicaCloth();
		}
		biologyBoneUpdatedEvent?.Invoke(this);
	}

	public void UpdateLod(bool isRefresh = true)
	{
		RefreshLod(isRefresh);
		int num = theoryShadowLodLv;
		if (!lockLod && (bool)camera)
		{
			boneHashDict.TryGetValue(m_hipsHash, out var value);
			Transform transform = ((value != null) ? value.tran : base.transform);
			float rateInCamera = BiologyUtility.GetRateInCamera(camera, transform, shadowHalfLength, LodSetting.Data.CharacterLodBias);
			for (int i = 0; i < shadowLodSections.Count; i++)
			{
				if (rateInCamera >= shadowLodSections.get_Item(i))
				{
					num = i;
					break;
				}
			}
		}
		if (num < LodSetting.Data.CharacterMaxLodLevel)
		{
			num = LodSetting.Data.CharacterMaxLodLevel;
		}
		if (theoryShadowLodLv != num)
		{
			theoryShadowLodLv = num;
			m_param.lodLevel = num;
		}
	}

	public void UpdateShadowScale()
	{
		param.halfLength = shadowHalfLength * transform.lossyScale.z;
		if (selfShadowParam != null)
		{
			selfShadowParam.halfLength = shadowHalfLength * transform.lossyScale.z * 0.5f;
		}
	}

	private void Update()
	{
		if (!Application.isPlaying)
		{
			UpdateShadowScale();
			FaceDirectionCheck();
			UpdateBone();
		}
		UpdateBounds();
		LodAutoUpdateWhenScreenTick();
	}

	private void UpdateBounds()
	{
		if (preRenderers == null && preRenderers.Count <= 0)
		{
			if (param != null)
			{
				param.canFrusturmCull = false;
			}
			if (selfShadowParam != null)
			{
				selfShadowParam.canFrusturmCull = false;
			}
			canFrusturmCull = false;
		}
		else
		{
			m_characterbounds = RefreshBounds(m_characterbounds);
		}
	}

	public Bounds RefreshBounds(Bounds bounds)
	{
		bool flag = boneHashDict.TryGetValue(m_hipsHash, out var value);
		float num = shadowHalfLength * 1.5f;
		bounds = ((!flag) ? new Bounds(transform.position, new Vector3(num, num, num)) : new Bounds(value.tran.position, new Vector3(num, num, num)));
		return bounds;
	}

	private void FixedUpdate()
	{
		if (Application.isPlaying)
		{
			UpdateLod();
			UpdateShadowScale();
		}
	}

	private void LateUpdate()
	{
		if (Application.isPlaying)
		{
			UpdateBone();
			FaceDirectionCheck();
		}
		if (!Mathf.Approximately(dissolveValue, animDissolveValue))
		{
			dissolveValue = animDissolveValue;
		}
		if (canFrusturmCull)
		{
			bool shadowInFrusturm = param.shadowInFrusturm;
			SetUpdateWhenScreenOff(shadowInFrusturm, EUpdateWhenScreenOffLayer.Render);
		}
	}

	public void UpdateFaceDirection()
	{
		foreach (PartData value in partDict.Values)
		{
			if ((value.partType & m_faceType) == value.partType)
			{
				value.SetDirection(m_forwardWS, m_leftWS);
			}
		}
	}

	public void InitBone()
	{
		if (!boneHashDict.ContainsKey(m_globalHash))
		{
			globalTran = (globalTran.IsNull() ? transform.Find("Global") : globalTran);
			if (globalTran.IsNull())
			{
				GameObject gameObject = new GameObject("Global");
				gameObject.layer = base.gameObject.layer;
				globalTran = gameObject.transform;
				globalTran.SetParent(transform);
				globalTran.localPosition = Vector3.zero;
				globalTran.localEulerAngles = Vector3.zero;
				globalTran.localScale = Vector3.one;
			}
			BoneTransform boneTransform = new BoneTransform();
			boneTransform.isBaseBone = true;
			boneTransform.nameHash = m_globalHash;
			boneTransform.tran = globalTran;
			boneHashDict.Add(m_globalHash, boneTransform);
			if (isUpdateBone)
			{
				UpdateRaceBone();
			}
		}
		if (!boneHashDict.ContainsKey(m_rootRecordHash))
		{
			m_rootRecordTran = (m_rootRecordTran.IsNull() ? transform.Find("rootRecord") : m_rootRecordTran);
			if (m_rootRecordTran.IsNull())
			{
				GameObject gameObject2 = new GameObject("rootRecord");
				gameObject2.layer = base.gameObject.layer;
				m_rootRecordTran = gameObject2.transform;
				m_rootRecordTran.SetParent(transform);
				m_rootRecordTran.localPosition = Vector3.zero;
				m_rootRecordTran.localEulerAngles = Vector3.zero;
				m_rootRecordTran.localScale = Vector3.one;
			}
			BoneTransform boneTransform2 = new BoneTransform();
			boneTransform2.isBaseBone = true;
			boneTransform2.nameHash = m_rootRecordHash;
			boneTransform2.tran = m_rootRecordTran;
			boneHashDict.Add(m_rootRecordHash, boneTransform2);
		}
		if (boneHashDict.TryGetValue(m_headHash, out var value))
		{
			UpdateHeadTran(value.tran);
		}
		if (boneHashDict.TryGetValue(m_hipsHash, out var value2))
		{
			param.transform = value2.tran;
		}
		biologyBoneUpdatedEvent?.Invoke(this);
	}

	public void UpdateHeadTran(Transform headTran)
	{
		m_headTran = headTran;
		m_forwardWS = m_headTran.up;
		m_leftWS = m_headTran.forward;
	}

	public void DestroyAnimationClipPlayable(PartAsset.PartType partType)
	{
		if (animator != null)
		{
			animator.DestroyAllAnimationClipPlayable();
		}
	}

	public void ResetAnimationClipPlayable(PartAsset.PartType partType)
	{
		if (animator != null)
		{
			animator.RebuildAllAnimationClipPlayable();
			updateBone = true;
		}
	}

	public void GetAllBones(List<Transform> trans, List<BlendShapeInfo> blendShapeInfos, List<SkinnedMeshRenderer> skinnedMeshRenderers)
	{
		foreach (BoneTransform value in boneHashDict.Values)
		{
			trans.Add(value.tran);
		}
		foreach (SkinnedMeshRenderer value2 in rendererDict.Values)
		{
			if (value2.sharedMesh != null)
			{
				for (int i = 0; i < value2.sharedMesh.blendShapeCount; i++)
				{
					blendShapeInfos.Add(new BlendShapeInfo
					{
						blendShapeName = "blendShape." + value2.sharedMesh.GetBlendShapeName(i),
						blendShapeIndex = i,
						rendererIndex = skinnedMeshRenderers.Count
					});
				}
				skinnedMeshRenderers.Add(value2);
			}
		}
	}

	public bool GetBones(int[] boneHashes, out Transform[] trans)
	{
		trans = new Transform[boneHashes.Length];
		for (int i = 0; i < boneHashes.Length; i++)
		{
			if (boneHashDict.TryGetValue(boneHashes[i], out var value))
			{
				trans[i] = value.tran;
				continue;
			}
			return false;
		}
		return true;
	}

	public bool GetBone(int boneHashe, out Transform tran)
	{
		if (boneHashDict.TryGetValue(boneHashe, out var value))
		{
			tran = value.tran;
			return true;
		}
		Debug.LogError(boneHashe);
		tran = null;
		return false;
	}

	public bool TryGetBone(int boneHashe, out Transform tran)
	{
		bool result = false;
		if (boneHashe != 0 && boneHashDict.TryGetValue(boneHashe, out var value))
		{
			tran = value.tran;
			result = true;
		}
		else
		{
			tran = null;
		}
		return result;
	}

	public void AddBone(BoneData boneData, bool isBaseBone = false, bool isUpdateBonePos = false)
	{
		if (boneHashDict.TryGetValue(boneData.boneHash, out var value))
		{
			if (isUpdateBonePos)
			{
				value.tran.localPosition = boneData.localPosition;
				value.tran.localEulerAngles = boneData.localEulerAngles;
				value.tran.localScale = boneData.localScale;
			}
		}
		else if (boneHashDict.ContainsKey(boneData.parentHash))
		{
			GameObject gameObject = new GameObject(boneData.boneName);
			gameObject.layer = base.gameObject.layer;
			gameObject.transform.SetParent(boneHashDict.get_Item(boneData.parentHash).tran);
			gameObject.transform.localPosition = boneData.localPosition;
			gameObject.transform.localEulerAngles = boneData.localEulerAngles;
			gameObject.transform.localScale = boneData.localScale;
			value = new BoneTransform();
			value.isBaseBone = isBaseBone;
			value.nameHash = boneData.boneHash;
			value.parentHash = boneData.parentHash;
			value.tran = gameObject.transform;
			boneHashDict.Add(boneData.boneHash, value);
			if (boneData.boneHash == m_headHash)
			{
				UpdateHeadTran(value.tran);
			}
			updateBone = true;
		}
	}

	public void ClearAdditionBone()
	{
		tempBoneHashList.Clear();
		foreach (BoneTransform value in boneHashDict.Values)
		{
			if (!value.isBaseBone)
			{
				tempBoneHashList.Add(value.nameHash);
			}
		}
		for (int i = 0; i < tempBoneHashList.Count; i++)
		{
			if (!boneHashDict.ContainsKey(tempBoneHashList.get_Item(i)))
			{
				continue;
			}
			if (!boneHashDict.get_Item(tempBoneHashList.get_Item(i)).tran.IsNull())
			{
				if (!Application.isPlaying)
				{
					UnityEngine.Object.DestroyImmediate(boneHashDict.get_Item(tempBoneHashList.get_Item(i)).tran.gameObject);
				}
				else
				{
					UnityEngine.Object.Destroy(boneHashDict.get_Item(tempBoneHashList.get_Item(i)).tran.gameObject);
				}
			}
			boneHashDict.Remove(tempBoneHashList.get_Item(i));
		}
		foreach (PartData value2 in partDict.Values)
		{
			value2.UpdateBone();
		}
		updateBone = true;
		biologyBoneUpdatedEvent?.Invoke(this);
	}

	public void AddCustomBone(Transform tran, int nameHash, int parentHash)
	{
		if (!boneHashDict.ContainsKey(nameHash) && boneHashDict.ContainsKey(parentHash))
		{
			tran.gameObject.layer = gameObject.layer;
			tran.SetParent(boneHashDict.get_Item(parentHash).tran);
			BoneTransform boneTransform = new BoneTransform();
			boneTransform.nameHash = nameHash;
			boneTransform.parentHash = parentHash;
			boneHashDict.Add(nameHash, boneTransform);
		}
	}

	public void AddCustomMatParamAsset(string matAssetName)
	{
		if (!string.IsNullOrEmpty(matAssetName) && !m_matParamAssetDict.ContainsKey(matAssetName))
		{
			m_matParamAssetDict.Add(matAssetName, new MatParamAssetData(matAssetName));
		}
	}

	public void AddCustomMatParamAssetWithOverrideColor(string matAssetName, IReadOnlyList<Color> colorIds)
	{
		AddCustomMatParamAsset(matAssetName);
		CustomMatParam matParam = m_matParamAssetDict.get_Item(matAssetName).GetMatParam();
		if (matParam == null || matParam.customColors.IsNull() || matParam.customColors.Length < colorIds.Count)
		{
			MJLog.LogError("颜色数据问题，需要建新号");
			return;
		}
		for (int i = 0; i < colorIds.Count; i++)
		{
			matParam.customColors[i].value = colorIds.get_Item(i);
		}
	}

	public void AddCustomMatParamAssetWithOverrideFloat(string matAssetName, IReadOnlyList<float> floatIds)
	{
		AddCustomMatParamAsset(matAssetName);
		CustomMatParam matParam = m_matParamAssetDict.get_Item(matAssetName).GetMatParam();
		if (matParam == null || matParam.customFloats.IsNull() || matParam.customFloats.Length < floatIds.Count)
		{
			MJLog.LogError("颜色数据问题，需要建新号");
			return;
		}
		for (int i = 0; i < floatIds.Count; i++)
		{
			matParam.customFloats[i + 1].value = floatIds.get_Item(i);
		}
	}

	public void RemoveCustomMatParamAsset(string matAssetName)
	{
		if (!string.IsNullOrEmpty(matAssetName) && m_matParamAssetDict.TryGetValue(matAssetName, out var value))
		{
			value.Dispose();
			m_matParamAssetDict.Remove(matAssetName);
		}
	}

	public void ClearCustomMatParamAsset()
	{
		foreach (MatParamAssetData value in m_matParamAssetDict.Values)
		{
			value.Dispose();
		}
		m_matParamAssetDict.Clear();
	}

	public void AddEyeMatParamAsset(string matAssetName, int index)
	{
		if (!string.IsNullOrEmpty(matAssetName) && !m_eyeMatParamAssetDict.ContainsKey(index - 1))
		{
			m_eyeMatParamAssetDict.Add(index - 1, new MatParamAssetData(matAssetName));
		}
	}

	public void AddEyeMatParamAssetWithOverrideColor(string matAssetName, IReadOnlyList<Color> colorIds)
	{
		AddEyeMatParamAsset(matAssetName, 1);
		CustomMatParam matParam = m_eyeMatParamAssetDict.get_Item(0).GetMatParam();
		if (matParam == null || matParam.customColors.IsNull() || matParam.customColors.Length < colorIds.Count / 2)
		{
			MJLog.LogError("颜色数据问题，需要建新号");
			return;
		}
		for (int i = 0; i < colorIds.Count / 2; i++)
		{
			matParam.customColors[i].value = colorIds.get_Item(i);
		}
		AddEyeMatParamAsset(matAssetName + "R", 2);
		CustomMatParam matParam2 = m_eyeMatParamAssetDict.get_Item(1).GetMatParam();
		if (matParam2 == null || matParam2.customColors.IsNull() || matParam2.customColors.Length < colorIds.Count / 2)
		{
			MJLog.LogError("颜色数据问题，需要建新号");
			return;
		}
		for (int j = 0; j < colorIds.Count / 2; j++)
		{
			matParam2.customColors[j].value = colorIds.get_Item(j + 2);
		}
	}

	public void RemoveEyeMatParamAsset(int index)
	{
		if (m_eyeMatParamAssetDict.TryGetValue(index - 1, out var value))
		{
			value.Dispose();
			m_eyeMatParamAssetDict.Remove(index - 1);
		}
	}

	public void ClearEyeMatParamAsset()
	{
		foreach (MatParamAssetData value in m_eyeMatParamAssetDict.Values)
		{
			value.Dispose();
		}
		m_eyeMatParamAssetDict.Clear();
	}

	public void InitDecorateCtrl(IModel model)
	{
		if (!decorateInitialed)
		{
			m_decorateControl = new ClothesControl(model);
			decorateInitialed = true;
		}
	}

	private void UpdateMagicaCloth(string partName)
	{
		if (!magicaClothPartDict.TryGetValue(partName, out var value))
		{
			value = new MagicaClothPartData(this, partName);
			value.UpdateMagicaCloth(isSync);
			magicaClothPartDict.Add(partName, value);
		}
		else
		{
			value.UpdateMagicaCloth(isSync);
		}
	}

	public ColliderComponent[] GetMagicaClothColliders(int[] nameHashs)
	{
		ColliderComponent[] array = new ColliderComponent[nameHashs.Length];
		for (int i = 0; i < nameHashs.Length; i++)
		{
			array[i] = GetMagicaClothCollider(nameHashs[i]);
		}
		return array;
	}

	public ColliderComponent GetMagicaClothCollider(int nameHash)
	{
		if (colliderDict.TryGetValue(nameHash, out var value))
		{
			return value.Component;
		}
		return null;
	}

	public T GetMagicaClothCollider<T>(int nameHash) where T : ColliderComponent
	{
		if (colliderDict.TryGetValue(nameHash, out var value))
		{
			return value.Component as T;
		}
		return null;
	}

	public T AddMagicaClothCollider<T>(ColliderComponentAsset colliderComponentAsset) where T : ColliderComponent
	{
		if (!colliderDict.ContainsKey(colliderComponentAsset.nodeHash) && boneHashDict.TryGetValue(colliderComponentAsset.parentNameHash, out var value))
		{
			GameObject gameObject = new GameObject(colliderComponentAsset.nodeName);
			gameObject.transform.SetParent(value.tran);
			gameObject.transform.localPosition = colliderComponentAsset.pos;
			gameObject.transform.localRotation = colliderComponentAsset.qua;
			T val = gameObject.AddComponent<T>();
			val.enabled = m_MagicaClothActive;
			MagicaClothCollider value2 = new MagicaClothCollider
			{
				nameHash = colliderComponentAsset.nodeHash,
				Component = val
			};
			colliderDict.Add(colliderComponentAsset.nodeHash, value2);
			return val;
		}
		return null;
	}

	public void RemoveMagicaClothCollider(int nameHash)
	{
		if (colliderDict.TryGetValue(nameHash, out var value))
		{
			colliderDict.Remove(nameHash);
			if (!Application.isPlaying)
			{
				UnityEngine.Object.DestroyImmediate(value.Component.gameObject);
			}
			else
			{
				ExternalManager.Destroy(value.Component.gameObject);
			}
		}
	}

	private void UpdateMagicaClothActive()
	{
		foreach (MagicaClothData value in magicaClothDict.Values)
		{
			value.component.enabled = m_MagicaClothActive;
		}
		foreach (MagicaClothCollider value2 in colliderDict.Values)
		{
			value2.Component.enabled = m_MagicaClothActive;
		}
	}

	public BaseCloth GetMagicaClothComponent(int nameHash)
	{
		if (magicaClothDict.TryGetValue(nameHash, out var value))
		{
			return value.component;
		}
		return null;
	}

	public T GetMagicaClothComponent<T>(int nameHash) where T : BaseCloth
	{
		if (magicaClothDict.TryGetValue(nameHash, out var value))
		{
			return value.component as T;
		}
		return null;
	}

	public T AddMagicaClothComponent<T>(BaseClothComponentAsset boneClothComponentAsset, float blendWeight) where T : BaseCloth
	{
		if (!magicaClothDict.ContainsKey(boneClothComponentAsset.nodeHash))
		{
			GameObject gameObject = new GameObject(boneClothComponentAsset.nodeName);
			gameObject.transform.SetParent(transform);
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localRotation = Quaternion.identity;
			T val = gameObject.AddComponent<T>();
			val.enabled = m_MagicaClothActive;
			MagicaClothData value = new MagicaClothData
			{
				nameHash = boneClothComponentAsset.nodeHash,
				component = val,
				DefBlendWeight = blendWeight
			};
			val.BlendWeight = blendWeight * m_MagicBlendWeight;
			magicaClothDict.Add(boneClothComponentAsset.nodeHash, value);
			return val;
		}
		return null;
	}

	public void RemoveMagicaClothComponent(int nameHash)
	{
		if (magicaClothDict.TryGetValue(nameHash, out var value))
		{
			magicaClothDict.Remove(nameHash);
			if (!Application.isPlaying)
			{
				UnityEngine.Object.DestroyImmediate(value.component.gameObject);
			}
			else
			{
				ExternalManager.Destroy(value.component.gameObject);
			}
		}
	}

	public void UpdateAllMagicaCloth()
	{
		foreach (KeyValuePair<string, MagicaClothPartData> item in magicaClothPartDict)
		{
			if (partDict.TryGetValue(item.Key, out var value) && value.isUpdateBone)
			{
				value.isUpdateBone = false;
				item.Value.UpdateBone();
			}
		}
	}

	private void OnSetterChanged_UpdateWhenScreenOff(SetterData<bool, EUpdateWhenScreenOffLayer> cur, SetterData<bool, EUpdateWhenScreenOffLayer> pre)
	{
		if (cur.value == pre.value)
		{
			return;
		}
		for (int i = 0; i < preRenderers.Count; i++)
		{
			if ((bool)preRenderers.get_Item(i))
			{
				preRenderers.get_Item(i).updateWhenOffscreen = cur.value;
			}
		}
	}

	private void OnSetterChanged_Lod(SetterData<PartAsset.LodLv, ELodLayer> cur, SetterData<PartAsset.LodLv, ELodLayer> pre)
	{
		RefreshLod(cur.value);
	}

	public void SetUpdateWhenScreenOff(bool val, EUpdateWhenScreenOffLayer layer)
	{
		if (val)
		{
			updateWhenScreenSetter.TryApply(val: true, layer);
		}
		else
		{
			updateWhenScreenSetter.Cancel(layer);
		}
		if (layer == EUpdateWhenScreenOffLayer.Lod)
		{
			if (val)
			{
				m_tickCount = 0;
			}
			else
			{
				m_tickCount = -1;
			}
		}
	}

	private void LodAutoUpdateWhenScreenTick()
	{
		if (m_tickCount != -1)
		{
			m_tickCount++;
			if (m_tickCount == 5)
			{
				SetUpdateWhenScreenOff(val: false, EUpdateWhenScreenOffLayer.Lod);
			}
		}
	}

	public void SetTheoryLodLv(PartAsset.LodLv lod, ELodLayer layer)
	{
		int val = (int)lod;
		int val2 = Math.Max(LodSetting.Data.CharacterMaxLodLevel - 2, -1);
		val = Math.Max(val, val2);
		lodSetter.TryApply((PartAsset.LodLv)val, layer);
	}

	public void UseCharacterMaxLodLevel()
	{
		SetTheoryLodLv((PartAsset.LodLv)LodSetting.Data.CharacterMaxLodLevel, ELodLayer.GameplayQuality);
	}

	public void UsePreviewLodLevel(PartAsset.LodLv lv = PartAsset.LodLv.extra)
	{
		SetTheoryLodLv(lv, ELodLayer.Preview);
	}

	public void UsePreviewLodLevelByInt(int val = -1)
	{
		UsePreviewLodLevel((PartAsset.LodLv)val);
	}

	public void CancelLod(ELodLayer layer)
	{
		lodSetter.Cancel(layer);
	}

	public void RefreshLod(bool isRefresh)
	{
		if (!lodSetter.isValid)
		{
			return;
		}
		switch (lodSetter.layer)
		{
		case ELodLayer.GameplayQuality:
		{
			PartAsset.LodLv characterMaxLodLevel = (PartAsset.LodLv)LodSetting.Data.CharacterMaxLodLevel;
			if (lodSetter.value != characterMaxLodLevel)
			{
				SetTheoryLodLv(characterMaxLodLevel, ELodLayer.GameplayQuality);
			}
			break;
		}
		case ELodLayer.Default:
			RecalcTheoryLodFromCamera(isRefresh);
			break;
		}
	}

	private void RecalcTheoryLodFromCamera(bool isRefresh)
	{
		PartAsset.LodLv lodLv = theoryLodLv;
		if ((bool)camera)
		{
			boneHashDict.TryGetValue(m_hipsHash, out var value);
			Transform transform = ((value != null) ? value.tran : base.transform);
			float rateInCamera = BiologyUtility.GetRateInCamera(camera, transform, halfHeight, LodSetting.Data.CharacterLodBias);
			for (int i = 0; i < lodSections.Count; i++)
			{
				if (rateInCamera >= lodSections.get_Item(i))
				{
					lodLv = AvatarLodUtility.LodLvs.get_Item(i);
					break;
				}
			}
		}
		if ((int)lodLv < LodSetting.Data.CharacterMaxLodLevel)
		{
			lodLv = (PartAsset.LodLv)LodSetting.Data.CharacterMaxLodLevel;
		}
		if (!Application.isPlaying && lodLv > PartAsset.LodLv.lod0)
		{
			lodLv = PartAsset.LodLv.lod0;
		}
		if (isRefresh)
		{
			SetTheoryLodLv(lodLv, ELodLayer.Default);
		}
		else
		{
			theoryLodLv = lodLv;
		}
	}

	private void RefreshLod(PartAsset.LodLv newLodLv, bool isRefresh = true)
	{
		if (theoryLodLv != newLodLv)
		{
			theoryLodLv = newLodLv;
			if (isRefresh && isInit)
			{
				UpdateAllPart();
			}
		}
	}

	public void ClearAllSetter()
	{
		SetterStorage.ReleaseSetter(m_updateWhenScreenSetter);
		SetterStorage.ReleaseSetter(m_lodSetter);
	}
}
