using System;
using System.Collections.Generic;
using Azur.Core.Collection;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Gameplay.World.MonoUpdateHostManager;
using Lens.Framework.Avatar;
using Lens.Framework.Extension;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using MagicaCloth2;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

[ExecuteAlways]
[ControlExecuteInEditor]
public class BiologyAvatar : MonoBehaviour
{
	public enum MagicaClothParamType
	{
		BlendWeight,
		LocalIntertia
	}

	public AvatarSerializeData data = new AvatarSerializeData();

	public AvatarGizmoData gizmoData = new AvatarGizmoData();

	private AvatarModelRegistry registry;

	private Dictionary<MagicaClothParamType, Dictionary<MagicaCloth, float>> magicaClothParamBackup_OnlyUI;

	public BoneAvatarModel boneModel { get; private set; }

	public LodAvatarModel lodModel { get; private set; }

	public RendererAvatarModel rendererModel { get; private set; }

	public PartAvatarModel partModel { get; private set; }

	public CustomMaterialAvatarModel customMaterialModel { get; private set; }

	public ShadowAvatarModel shadowModel { get; private set; }

	[Obsolete("废弃-迭代为MagicaCloth2")]
	internal MagicaClothAvatarModel magicaClothModel { get; private set; }

	public MagicaCloth2AvatarModel magicaCloth2Model { get; private set; }

	public IKAvatarModel ikModel { get; private set; }

	public FaceDirectionAvatarModel faceDirectionModel { get; private set; }

	public DecorateControlAvatarModel decorateControlModel { get; private set; }

	public AntiHXAvatarModel antiHXModel { get; private set; }

	public AnimatorAvatarModel animatorModel { get; private set; }

	public ColorfulAvatarModel colorfulModel { get; private set; }

	public AvatarController avatarController { get; private set; }

	public float halfHeight => data.halfHeight;

	public PlayableAnimator animator => data.animator;

	public float capsuleAOIntensity => data.capsuleAOIntensity;

	public float capsuleCompress => data.capsuleCompress;

	public string raceType => data.raceType;

	public BoneSerializeData bone => data.bone;

	public PartSerializeData part => data.part;

	public RendererSerializeData skinRenderer => data.renderer;

	public MaterialSerializeData material => data.material;

	[Obsolete("废弃-迭代为MagicaCloth2")]
	internal MagicaClothSerializeData magicaCloth => data.magicaCloth;

	public MagicaCloth2SerializeData magicaCloth2 => data.magicaCloth2;

	public LodSerializeData lod => data.lod;

	public ShadowSerializeData shadow => data.shadow;

	public AdditionSerializeData addition => data.addition;

	[Obsolete("后续废弃-使用AvatarBehavior下的entityAgent.entityId")]
	public int entityId
	{
		get
		{
			return data.entityId;
		}
		set
		{
			data.entityId = value;
		}
	}

	public bool isSync
	{
		get
		{
			return data.isSync;
		}
		set
		{
			data.isSync = value;
		}
	}

	public bool magicaClothActive
	{
		get
		{
			return magicaCloth2.isActive;
		}
		set
		{
			magicaCloth2.isActive = value;
			if (magicaCloth2Model != null && magicaCloth2Model.isInit)
			{
				magicaCloth2Model.UpdateMagicaClothActive();
			}
		}
	}

	public bool enableSelfShadow
	{
		get
		{
			return shadow.enableSelfShadow;
		}
		set
		{
			shadow.enableSelfShadow = value;
			modelControl.shadowBev.EnableSelfShadow(value);
		}
	}

	public int assetLoadPriority { get; private set; }

	public AvatarBehaviour modelControl
	{
		get
		{
			if (!data.modelControl)
			{
				AvatarBehaviour avatarBehaviour = GetComponentInParent<AvatarBehaviour>(includeInactive: true);
				if (!avatarBehaviour)
				{
					avatarBehaviour = gameObject.AddComponent<AvatarBehaviour>();
				}
				data.modelControl = avatarBehaviour;
			}
			return data.modelControl;
		}
	}

	public ReadOnlyList0GC<SkinnedMeshRenderer> allRenderersNoGC => skinRenderer.avatarRenderers;

	public IEnumerable<SkinnedMeshRenderer> allRenderers => skinRenderer.avatarRenderers;

	public Transform headRoot => bone.headRoot;

	public Transform globalRoot => bone.globalRoot;

	public Transform hipsRoot => bone.hipsRoot;

	private void InitRegistry()
	{
		if (registry == null)
		{
			registry = new AvatarModelRegistry(this);
			boneModel = registry.Register<BoneAvatarModel>();
			animatorModel = registry.Register<AnimatorAvatarModel>();
			lodModel = registry.Register<LodAvatarModel>();
			rendererModel = registry.Register<RendererAvatarModel>();
			partModel = registry.Register<PartAvatarModel>();
			customMaterialModel = registry.Register<CustomMaterialAvatarModel>();
			faceDirectionModel = registry.Register<FaceDirectionAvatarModel>();
			shadowModel = registry.Register<ShadowAvatarModel>();
			ikModel = registry.Register<IKAvatarModel>();
			decorateControlModel = registry.Register<DecorateControlAvatarModel>();
			colorfulModel = registry.Register<ColorfulAvatarModel>();
			magicaCloth2Model = registry.Register<MagicaCloth2AvatarModel>();
			antiHXModel = registry.Register<AntiHXAvatarModel>();
		}
	}

	protected void OnEnable()
	{
		InitRegistry();
		EnsureNativeFallbackDriver();
		registry.EnableAll();
		WorldProxy.GetInstance().RegisterMonoLateUpdate<BiologyAvatar>(OnLateUpdate);
	}

	private void Start()
	{
		Init();
	}

	public void Init()
	{
		try
		{
			InitRegistry();
			registry.InitializeAll();
		}
		finally
		{
		}
	}

	protected void OnDisable()
	{
		registry.DisableAll();
		WorldProxy.GetInstance()?.DeregisterMonoLateUpdate<BiologyAvatar>(OnLateUpdate);
	}

	private void EnsureNativeFallbackDriver()
	{
		ManualUpdateNativeFallbackDriver.EnsureDriver<BiologyAvatar, BiologyAvatarFallbackDriver>(this);
	}

	public void MonoUpdate()
	{
		if (!this.IsDisableExecute() && (!Application.isPlaying || !Macro._OPEN_MANUALUPDATE || !WorldProxy._isInGame))
		{
			registry.UpdateAll();
		}
	}

	public void LateUpdate()
	{
		if (!this.IsDisableExecute() && (!Application.isPlaying || !Macro._OPEN_MANUALUPDATE || !WorldProxy._isInGame))
		{
			registry.LateUpdateAll();
		}
	}

	public void OnLateUpdate(float dt)
	{
		if (Macro._OPEN_MANUALUPDATE)
		{
			registry.LateUpdateAll();
		}
	}

	private void OnDestroy()
	{
		WorldProxy.GetInstance()?.DeregisterMonoLateUpdate<BiologyAvatar>(OnLateUpdate);
		avatarController?.Clear();
		avatarController = null;
		registry?.OnDestroy();
		registry = null;
		magicaClothParamBackup_OnlyUI?.Clear();
	}

	[ContextMenu("ResetData")]
	public void ResetData()
	{
		OnDisable();
		OnDestroy();
		OnEnable();
		Start();
	}

	public T RegisterModel<T>() where T : IAvatarModel, new()
	{
		return registry.Register<T>(isInit: true);
	}

	public bool UnRegisterModel<T>() where T : IAvatarModel, new()
	{
		return registry.UnRegister<T>();
	}

	public void UpdateFaceDirection()
	{
		faceDirectionModel.UpdateFaceDirection();
	}

	public void AddMatParamAsset(CustomMatParamAsset matParamAsset)
	{
		customMaterialModel.AddMatParamAsset(matParamAsset);
	}

	public void UpdateMatParamDict()
	{
		customMaterialModel.UpdateMatParamDict();
	}

	public void UpdateMatParamData(CustomMatParam matParam)
	{
		customMaterialModel.UpdateMatParamData(matParam);
	}

	public void ChangeColor(Renderer renderer, string key, Color color)
	{
		partModel.ChangeColor(renderer, key, color);
	}

	public void GetRenderers(List<SkinnedMeshRenderer> renderers)
	{
		modelControl.renderBev.GetRenderersNoAlloc(renderers);
	}

	public void GetRenderersByType(List<SkinnedMeshRenderer> renderers, PartAsset.PartType type)
	{
		renderers.Clear();
		foreach (AvatarPart value in partModel.partData.avatarPartMap.Values)
		{
			if ((value.partType & type) == 0)
			{
				continue;
			}
			for (int i = 0; i < value.rendererUsedCount; i++)
			{
				SkinnedMeshRenderer renderer = value.renderers.get_Item(i).renderer;
				if ((bool)renderer)
				{
					renderers.Add(renderer);
				}
			}
		}
	}

	public void GetAvatarPartsByType(List<AvatarPart> avatarParts, PartAsset.PartType type)
	{
		avatarParts.Clear();
		foreach (AvatarPart value in partModel.partData.avatarPartMap.Values)
		{
			if ((value.partType & type) != 0)
			{
				avatarParts.Add(value);
			}
		}
	}

	public SkinnedMeshRenderer GetRenderer(string rendererName)
	{
		modelControl.renderBev.GetAndCreateRenderer(rendererName, transform, out var renderer);
		return renderer;
	}

	public void UpdateAllPart(bool isPreLoad = false)
	{
		partModel.UpdateAllPart();
	}

	public void AddPart(string partName)
	{
		partModel.AddPart(partName);
	}

	public void RemovePart(string partName)
	{
		partModel.RemovePart(partName);
	}

	public void ClearAllPart()
	{
		partModel.ClearAllPart();
		boneModel.boneSerializeData.boneUpdatedEvent.Invoke(this, arg1: true);
	}

	public void ClearAdditionBone()
	{
		boneModel.ClearAdditionBone();
	}

	public void AddCustomMatParamAsset(string matAssetName)
	{
		customMaterialModel.AddCustomMatParamAsset(matAssetName);
	}

	public void AddCustomMatParamAssetWithOverrideColor(string matAssetName, IReadOnlyList<Color> colorIds)
	{
		customMaterialModel.AddCustomMatParamAssetWithOverrideColor(matAssetName, colorIds);
	}

	public void AddCustomMatParamAssetWithOverrideFloat(string matAssetName, IReadOnlyList<float> floatIds)
	{
		customMaterialModel.AddCustomMatParamAssetWithOverrideFloat(matAssetName, floatIds);
	}

	public void AddCustomMatParamAssetWithOverrideKV<T>(string matAssetName, string key, T value)
	{
		customMaterialModel.AddCustomMatParamAssetWithOverrideKV(matAssetName, key, value);
	}

	public void RemoveCustomMatParamAsset(string matAssetName)
	{
		customMaterialModel.RemoveCustomMatParamAsset(matAssetName);
	}

	public void ClearCustomMatParamAsset()
	{
		customMaterialModel.ClearCustomMatParamAsset();
	}

	public void AddEyeMatParamAsset(string matAssetName, int index)
	{
		customMaterialModel.AddEyeMatParamAsset(matAssetName, index);
	}

	public void AddEyeMatParamAssetWithOverrideColor(string matAssetName, IReadOnlyList<int> colorIds)
	{
		customMaterialModel.AddEyeMatParamAssetWithOverrideColor(matAssetName, colorIds);
	}

	public void AddEyeMatParamAssetWithOverrideKV<T>(string matAssetName, string key, T value)
	{
		customMaterialModel.AddEyeMatParamAssetWithOverrideKV(matAssetName, key, value);
	}

	public void RemoveEyeMatParamAsset(int index)
	{
		customMaterialModel.RemoveEyeMatParamAsset(index);
	}

	public void ClearEyeMatParamAsset()
	{
		customMaterialModel.ClearEyeMatParamAsset();
	}

	[ContextMenu("ResetAllPartBlockData")]
	public void ResetAllPartBlockData()
	{
		partModel?.ResetAllPartBlockData();
	}

	public void ResetDefaultBoneAndDefaultBlendShape()
	{
		partModel.ResetBonePosAndRotate(bone);
		partModel.ResetRendererBlendShape();
	}

	public void InitClothesCtrl()
	{
		decorateControlModel.InitClothesCtrl();
	}

	public AvatarController GetOrCreateAvatarController(int heroConfigId)
	{
		AvatarController avatarController = this.avatarController;
		if (avatarController != null && avatarController.HeroConfigId == heroConfigId)
		{
			return this.avatarController;
		}
		this.avatarController?.Clear();
		this.avatarController = new AvatarController(heroConfigId);
		this.avatarController.SetModel(this);
		return this.avatarController;
	}

	private Dictionary<MagicaClothParamType, Dictionary<MagicaCloth, float>> GetMagicaClothParamBackup_OnlyUI()
	{
		return magicaClothParamBackup_OnlyUI ?? (magicaClothParamBackup_OnlyUI = new Dictionary<MagicaClothParamType, Dictionary<MagicaCloth, float>>());
	}

	public void SetMagicaClothParam_OnlyUI(EMagicClothType clothType, MagicaClothParamType paramType, float targetValue)
	{
		if (magicaCloth2Model == null)
		{
			return;
		}
		foreach (MagicaCloth2Data value in magicaCloth2Model.magicaData.clothMap.Values)
		{
			MagicaCloth component = value.component;
			if ((bool)component && component.magicClothType == (MagicaCloth.EMagicClothType)clothType)
			{
				switch (paramType)
				{
				case MagicaClothParamType.BlendWeight:
					RecordMagicaClothParam_OnlyUI(paramType, component, component.SerializeData.blendWeight);
					component.isUIParameterOverride = true;
					component.SerializeData.blendWeight = targetValue;
					component.SetParameterChange();
					break;
				case MagicaClothParamType.LocalIntertia:
					RecordMagicaClothParam_OnlyUI(paramType, component, component.SerializeData.inertiaConstraint.localInertia);
					component.isUIParameterOverride = true;
					component.SerializeData.inertiaConstraint.localInertia = targetValue;
					component.SetParameterChange();
					break;
				}
			}
		}
	}

	public void ResetMagicaClothParam_OnlyUI()
	{
		if (magicaClothParamBackup_OnlyUI == null)
		{
			return;
		}
		foreach (System.Collections.Generic.KeyValuePair<MagicaClothParamType, Dictionary<MagicaCloth, float>> item in magicaClothParamBackup_OnlyUI)
		{
			MagicaClothParamType key = item.Key;
			foreach (System.Collections.Generic.KeyValuePair<MagicaCloth, float> item2 in item.Value)
			{
				MagicaCloth key2 = item2.Key;
				if ((bool)key2)
				{
					switch (key)
					{
					case MagicaClothParamType.BlendWeight:
						key2.isUIParameterOverride = false;
						key2.SerializeData.blendWeight = item2.Value;
						key2.SetParameterChange();
						MJLog.LogError($"{key2.gameObject.name} , {key2.SerializeData.blendWeight}, {item2.Value}");
						break;
					case MagicaClothParamType.LocalIntertia:
						key2.isUIParameterOverride = false;
						key2.SerializeData.inertiaConstraint.localInertia = item2.Value;
						key2.SetParameterChange();
						break;
					}
				}
			}
		}
		magicaClothParamBackup_OnlyUI.Clear();
	}

	private void RecordMagicaClothParam_OnlyUI(MagicaClothParamType paramType, MagicaCloth component, float currentValue)
	{
		Dictionary<MagicaClothParamType, Dictionary<MagicaCloth, float>> dictionary = GetMagicaClothParamBackup_OnlyUI();
		if (!dictionary.TryGetValue(paramType, out var value))
		{
			value = new Dictionary<MagicaCloth, float>();
			dictionary.Add(paramType, value);
		}
		if (!value.ContainsKey(component))
		{
			value.Add(component, currentValue);
		}
	}

	public void SetAssetLoadPriority(int assetLoadPriority)
	{
		this.assetLoadPriority = assetLoadPriority;
	}

	public void AddPartUpdateListener(Action<PartAsset.PartType, PartAsset.LodLv> listener)
	{
		PartSerializeData partSerializeData = part;
		partSerializeData.updatePartAction = (Action<PartAsset.PartType, PartAsset.LodLv>)Delegate.Combine(partSerializeData.updatePartAction, listener);
	}

	public void RemovePartUpdateListener(Action<PartAsset.PartType, PartAsset.LodLv> listener)
	{
		PartSerializeData partSerializeData = part;
		partSerializeData.updatePartAction = (Action<PartAsset.PartType, PartAsset.LodLv>)Delegate.Remove(partSerializeData.updatePartAction, listener);
	}

	public void AddAllPartUpdateListener(Action listener)
	{
		PartSerializeData partSerializeData = part;
		partSerializeData.updateAllPartAction = (Action)Delegate.Combine(partSerializeData.updateAllPartAction, listener);
		if (part.IsAllLoaded())
		{
			listener();
		}
	}

	public void RemoveAllPartUpdateListener(Action listener)
	{
		PartSerializeData partSerializeData = part;
		partSerializeData.updateAllPartAction = (Action)Delegate.Remove(partSerializeData.updateAllPartAction, listener);
	}

	public void AddAllMagicaAssembledListener(Action listener)
	{
		magicaCloth2.AllAssembled -= listener;
		magicaCloth2.AllAssembled += listener;
		if (!magicaCloth2.IsAssembling)
		{
			listener();
		}
	}

	public void RemoveAllMagicaAssembledListener(Action listener)
	{
		magicaCloth2.AllAssembled -= listener;
	}

	public void AddBoneUpdatedListener(UnityAction<BiologyAvatar, bool> listener)
	{
		bone.boneUpdatedEvent.AddListener(listener);
	}

	public void RemoveBoneUpdatedListener(UnityAction<BiologyAvatar, bool> listener)
	{
		bone.boneUpdatedEvent.RemoveListener(listener);
	}

	public void SetStarColor(int starColorId)
	{
		if (colorfulModel == null)
		{
			data.colorfulId = starColorId;
		}
		else if (starColorId > 0)
		{
			colorfulModel.SetColorfulById(starColorId);
		}
		else
		{
			colorfulModel.DisableStarColorful();
		}
	}

	public void SetTheoryLodLv(PartAsset.LodLv lodLv, ELodLayer layer)
	{
		lod.SetTheoryLodLv(lodLv, layer);
	}

	public void SetIndividualMaxLodLv(int lodLv)
	{
		lod.config.SetIndividualMaxLod((PartAsset.LodLv)lodLv);
	}

	public void SetLodPreOffset(int offset)
	{
		LodConfig config = lod.config;
		config.preOffset = Math.Clamp(offset, 0, 5);
		lod.config = config;
	}

	public void SetLodAfterOffset(int offset)
	{
		LodConfig config = lod.config;
		config.afterOffset = offset;
		lod.config = config;
	}

	public void CancelLod(ELodLayer layer)
	{
		lod.CancelLod(layer);
	}

	public void UsePreviewLodLevelByInt(int lodLevel = -1, bool isOffset = true)
	{
		lod.UsePreviewLodLevelByInt(lodLevel, isOffset);
	}

	public void UseEditorLodLevelByInt(int lodLevel = 0, bool setShadow = true, bool useOffset = true)
	{
		lod.UseEditorLodLevelByInt(lodLevel, setShadow, useOffset);
	}

	public void UsePreviewLevel(PartAsset.LodLv lodLv = PartAsset.LodLv.extra, bool isOffset = true)
	{
		lod.UsePreviewLevel(lodLv, isOffset);
	}

	public void CancelPreviewLevel()
	{
		lod.CancelPreviewLevel();
	}

	public void SetTheoryShadowLodLv(int theoryShadowLodLv)
	{
		theoryShadowLodLv = Mathf.Max(theoryShadowLodLv, AvatarLodUtility.LodSetting.CharacterMaxLodLevel);
		lod.SetTheoryShadowLodLv(theoryShadowLodLv);
	}

	public List<AvatarPart> GetListPart()
	{
		return part.avatarPartMap.luaList;
	}

	public void GetAllBones(List<Transform> trans)
	{
		bone.GetAllBonesNoAlloc(trans);
	}

	public void AddBone(BoneData boneData, bool isBaseBone = false, bool isUpdateBonePos = false)
	{
		boneModel.AddBone(boneData, isBaseBone, isUpdateBonePos);
	}

	public bool GetBones(int[] boneHashes, out Transform[] trans)
	{
		return bone.FindBonesNoAlloc(boneHashes, out trans);
	}

	public bool GetBone(int boneHash, out Transform tran)
	{
		tran = bone.GetBone(boneHash);
		return tran;
	}

	public Transform GetBone(int boneHash)
	{
		return bone.GetBone(boneHash);
	}

	public Transform GetBoneByIndex(int index)
	{
		return bone.GetBoneByIndex(index);
	}

	public void GetAllBlendShapeAndRenderer(List<AvatarBlendShapeInfo> blendShapeInfos, List<SkinnedMeshRenderer> skinnedMeshRenderers)
	{
		modelControl.renderBev.GetAllBlendShapeAndRendererNoAlloc(blendShapeInfos, skinnedMeshRenderers);
	}

	public void SetUpdateWhenOffscreen(bool val, EUpdateWhenOffscreenLayer layer)
	{
		modelControl.renderBev.ApplyUpdateWhenOffscreen(val, layer);
	}
}
