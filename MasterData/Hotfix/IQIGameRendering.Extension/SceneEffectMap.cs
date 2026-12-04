using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using IQIGame.Extension;
using IQIGame.Rendering;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Serialization;

public class SceneEffectMap : MonoBehaviour, ISceneEffectMap
{
	public enum Featureype
	{
		None,
		BlackWhiteVolume,
		BloomVolume,
		BlurVolume,
		ColorAdjustmentsVolume,
		ColorBalanceVolume,
		CrackVolume,
		DepthOfFieldUnityVolume,
		DepthOfFieldVolume,
		FaultsignalVolume,
		FogVolume,
		FXAAVolume,
		ImageretentionVolume,
		LiftGammaGainVolume,
		NegativeVolume,
		RadialBlurVolume,
		RGBSplitVolume,
		SharpenVolume,
		SnowflakeScreenVolume,
		VignetteVolume,
		CharacterExposure,
		SceneExposure,
		BehaviorFeatureComp,
		RoomViewVolume
	}

	private sealed class VolumeState
	{
		public BaseVolume target;

		public BaseVolume snapshot;
	}

	private struct VolumeExState
	{
		public VolumeEx volume;

		public float priority;
	}

	private struct LocalVolumeSource
	{
		public VolumeEx owner;

		public BaseVolume volume;
	}

	private struct LocalVolumeState
	{
		public BaseVolume volume;

		public bool active;

		public bool selfActive;

		public bool selfActiveOverride;

		public GameRender.LODLevel lodLevel;

		public bool lodLevelOverride;
	}

	[FormerlySerializedAs("playOnAwake")]
	public bool playOnEnable;

	public int priority;

	public List<Featureype> forcelyCloseItem = new List<Featureype>();

	[HideInInspector]
	public List<Featureype> forcelyOpenItem = new List<Featureype>();

	private readonly Dictionary<Featureype, VolumeState> recordedVolumeStates = new Dictionary<Featureype, VolumeState>();

	private readonly Dictionary<OperableData, bool> recordedOperableStates = new Dictionary<OperableData, bool>();

	private readonly List<VolumeExState> recordedLocalVolumeStates = new List<VolumeExState>();

	private readonly List<LocalVolumeSource> localVolumeSources = new List<LocalVolumeSource>();

	private readonly List<LocalVolumeState> recordedLocalParameterStates = new List<LocalVolumeState>();

	private readonly List<OperableData> localOperableSources = new List<OperableData>();

	private readonly List<ISceneEffectBehavior> behaviorFeatures = new List<ISceneEffectBehavior>();

	private readonly HashSet<Featureype> affectedFeatures = new HashSet<Featureype>();

	private readonly HashSet<Featureype> effectiveFeatures = new HashSet<Featureype>();

	private readonly HashSet<Featureype> managedFeatureBuffer = new HashSet<Featureype>();

	private const float ForcelyOpenPriority = float.MaxValue;

	private bool isPlaying;

	private bool isRegistered;

	private bool behaviorFeaturesPlayed;

	public int Priority => priority;

	UnityEngine.Object ISceneEffectMap.Target => this;

	private void Awake()
	{
		CacheBehaviorFeatures();
	}

	private void OnEnable()
	{
		HoldConfiguredEffects();
		if (Application.isPlaying && playOnEnable)
		{
			Play();
		}
	}

	private void Start()
	{
		if (!isRegistered)
		{
			HoldConfiguredEffects();
			if (playOnEnable)
			{
				Play();
			}
		}
	}

	private void OnDisable()
	{
		Resotre();
	}

	private void CacheBehaviorFeatures()
	{
		behaviorFeatures.Clear();
		MonoBehaviour[] componentsInChildren = GetComponentsInChildren<MonoBehaviour>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (componentsInChildren[i] is ISceneEffectBehavior item)
			{
				behaviorFeatures.Add(item);
			}
		}
	}

	private void RecordStates()
	{
		ClearRecordedStates();
		CollectAffectedFeatures();
		CollectLocalSources();
		for (int i = 0; i < recordedLocalVolumeStates.Count; i++)
		{
			VolumeExState volumeExState = recordedLocalVolumeStates.get_Item(i);
			if (volumeExState.volume != null && volumeExState.volume.enabled)
			{
				volumeExState.volume.enabled = false;
			}
		}
		foreach (Featureype affectedFeature in affectedFeatures)
		{
			Type volumeType = GetVolumeType(affectedFeature);
			if (volumeType != null)
			{
				if (ContainsFeature(forcelyCloseItem, affectedFeature))
				{
					BaseVolume volume = GameRenderPostProcess.Instance.GetVolume(volumeType, GameRenderPostProcess.VolumeCameraType.MainCamera);
					if (volume == null)
					{
						Debug.LogWarning($"SceneEffectMap 找不到主摄像机全局效果：{affectedFeature}。请确认全局 VolumeProfile 中已添加该效果。", this);
						continue;
					}
					BaseVolume baseVolume = UnityEngine.Object.Instantiate(volume);
					baseVolume.name = volume.name + "_SceneEffectMapSnapshot";
					baseVolume.hideFlags = HideFlags.HideAndDontSave;
					recordedVolumeStates.Add(affectedFeature, new VolumeState
					{
						target = volume,
						snapshot = baseVolume
					});
				}
				continue;
			}
			Type operableType = GetOperableType(affectedFeature);
			if (operableType == null)
			{
				continue;
			}
			OperableData[] array = UnityEngine.Object.FindObjectsOfType<OperableData>(includeInactive: true);
			foreach (OperableData operableData in array)
			{
				if (operableData != null && operableData.GetType() == operableType && !recordedOperableStates.ContainsKey(operableData))
				{
					recordedOperableStates.Add(operableData, operableData.enabled);
				}
			}
		}
	}

	public void Play()
	{
		if (!isRegistered)
		{
			HoldConfiguredEffects();
			CacheBehaviorFeatures();
			isRegistered = true;
			SceneEffectMapManager.Instance.Register(this);
		}
	}

	public void Resotre()
	{
		if (isRegistered || isPlaying)
		{
			isRegistered = false;
			SceneEffectMapManager.Instance.Unregister(this);
		}
	}

	internal void ManagedApplyEffects(HashSet<Featureype> features)
	{
		effectiveFeatures.Clear();
		if (features != null)
		{
			effectiveFeatures.UnionWith(features);
		}
		if (effectiveFeatures.Count < 1)
		{
			HoldConfiguredEffects();
			return;
		}
		RecordStates();
		ApplyForcelyClose();
		ApplyForcelyOpen();
		PlayBehaviorFeatures();
		isPlaying = true;
	}

	internal void ManagedRestoreEffects()
	{
		if (!isPlaying)
		{
			effectiveFeatures.Clear();
			return;
		}
		RestoreBehaviorFeatures();
		for (int i = 0; i < recordedLocalVolumeStates.Count; i++)
		{
			VolumeExState volumeExState = recordedLocalVolumeStates.get_Item(i);
			if (volumeExState.volume != null)
			{
				volumeExState.volume.enabled = false;
			}
		}
		foreach (KeyValuePair<Featureype, VolumeState> recordedVolumeState in recordedVolumeStates)
		{
			VolumeState value = recordedVolumeState.Value;
			if (!(value.target == null) && !(value.snapshot == null))
			{
				CopyVolumeParameters(value.snapshot, value.target);
				value.target.active = value.snapshot.active;
			}
		}
		foreach (KeyValuePair<OperableData, bool> recordedOperableState in recordedOperableStates)
		{
			if (recordedOperableState.Key != null)
			{
				recordedOperableState.Key.enabled = recordedOperableState.Value;
			}
		}
		for (int j = 0; j < recordedLocalVolumeStates.Count; j++)
		{
			VolumeExState volumeExState2 = recordedLocalVolumeStates.get_Item(j);
			if (volumeExState2.volume != null)
			{
				volumeExState2.volume.Priority = volumeExState2.priority;
			}
		}
		for (int k = 0; k < recordedLocalParameterStates.Count; k++)
		{
			LocalVolumeState localVolumeState = recordedLocalParameterStates.get_Item(k);
			if (!(localVolumeState.volume == null))
			{
				localVolumeState.volume.active = localVolumeState.active;
				localVolumeState.volume.SelfActive.overrideState = localVolumeState.selfActiveOverride;
				localVolumeState.volume.SelfActive.value = localVolumeState.selfActive;
				localVolumeState.volume.LODLevel.overrideState = localVolumeState.lodLevelOverride;
				localVolumeState.volume.LODLevel.value = localVolumeState.lodLevel;
			}
		}
		isPlaying = false;
		ClearRecordedStates();
		effectiveFeatures.Clear();
	}

	public void Restore()
	{
		Resotre();
	}

	void ISceneEffectMap.CollectRequestedFeatures(HashSet<int> features)
	{
		features.Clear();
		AddFeatureIds(forcelyCloseItem, features);
		AddFeatureIds(forcelyOpenItem, features);
	}

	bool ISceneEffectMap.ManagedEffectsMatch(HashSet<int> features)
	{
		if (features == null)
		{
			return effectiveFeatures.Count < 1;
		}
		if (effectiveFeatures.Count != features.Count)
		{
			return false;
		}
		foreach (Featureype effectiveFeature in effectiveFeatures)
		{
			if (!features.Contains((int)effectiveFeature))
			{
				return false;
			}
		}
		return true;
	}

	void ISceneEffectMap.ManagedRestoreEffects()
	{
		ManagedRestoreEffects();
	}

	void ISceneEffectMap.ManagedApplyEffects(HashSet<int> features)
	{
		managedFeatureBuffer.Clear();
		if (features != null)
		{
			foreach (int feature in features)
			{
				managedFeatureBuffer.Add((Featureype)feature);
			}
		}
		ManagedApplyEffects(managedFeatureBuffer);
	}

	private void PlayBehaviorFeatures()
	{
		behaviorFeaturesPlayed = false;
		if (!effectiveFeatures.Contains(Featureype.BehaviorFeatureComp) || !ContainsFeature(forcelyOpenItem, Featureype.BehaviorFeatureComp) || ContainsFeature(forcelyCloseItem, Featureype.BehaviorFeatureComp))
		{
			return;
		}
		for (int i = 0; i < behaviorFeatures.Count; i++)
		{
			ISceneEffectBehavior sceneEffectBehavior = behaviorFeatures.get_Item(i);
			if (sceneEffectBehavior is UnityEngine.Object obj && !(obj == null))
			{
				sceneEffectBehavior.Play();
			}
		}
		behaviorFeaturesPlayed = true;
	}

	private void RestoreBehaviorFeatures()
	{
		if (!behaviorFeaturesPlayed)
		{
			return;
		}
		for (int i = 0; i < behaviorFeatures.Count; i++)
		{
			ISceneEffectBehavior sceneEffectBehavior = behaviorFeatures.get_Item(i);
			if (sceneEffectBehavior is UnityEngine.Object obj && obj != null)
			{
				sceneEffectBehavior.Restore();
			}
		}
		behaviorFeaturesPlayed = false;
	}

	private void ApplyForcelyClose()
	{
		if (forcelyCloseItem == null)
		{
			return;
		}
		HashSet<Featureype> hashSet = new HashSet<Featureype>();
		for (int i = 0; i < forcelyCloseItem.Count; i++)
		{
			Featureype featureype = forcelyCloseItem.get_Item(i);
			if (featureype != Featureype.None && effectiveFeatures.Contains(featureype) && hashSet.Add(featureype))
			{
				if (recordedVolumeStates.TryGetValue(featureype, out var value))
				{
					value.target.active = false;
					value.target.SelfActive.overrideState = true;
					value.target.SelfActive.value = false;
				}
				else
				{
					SetOperableEnabled(featureype, null);
				}
			}
		}
	}

	private void ApplyForcelyOpen()
	{
		if (forcelyOpenItem == null)
		{
			return;
		}
		HashSet<Featureype> hashSet = new HashSet<Featureype>();
		HashSet<VolumeEx> hashSet2 = new HashSet<VolumeEx>();
		for (int i = 0; i < forcelyOpenItem.Count; i++)
		{
			Featureype featureype = forcelyOpenItem.get_Item(i);
			if (featureype == Featureype.None || !effectiveFeatures.Contains(featureype) || !hashSet.Add(featureype))
			{
				continue;
			}
			if (forcelyCloseItem != null && forcelyCloseItem.Contains(featureype))
			{
				Debug.LogWarning($"SceneEffectMap 的强制打开和强制关闭列表同时包含 {featureype}，本次按强制关闭处理。", this);
				continue;
			}
			Type volumeType = GetVolumeType(featureype);
			if (volumeType != null)
			{
				if (!FindLocalVolumeSource(volumeType, out var source))
				{
					Debug.LogWarning($"SceneEffectMap 强制打开 {featureype} 失败：当前节点及子节点的 VolumeEx 中没有对应参数。", this);
					continue;
				}
				source.volume.active = true;
				source.volume.SelfActive.overrideState = true;
				source.volume.SelfActive.value = true;
				source.volume.LODLevel.overrideState = true;
				source.volume.LODLevel.value = GameRender.LODLevel.Low;
				hashSet2.Add(source.owner);
				continue;
			}
			Type operableType = GetOperableType(featureype);
			if (operableType == null)
			{
				continue;
			}
			OperableData operableData = FindLocalOperableSource(operableType);
			if (operableData == null)
			{
				Debug.LogWarning($"SceneEffectMap 强制打开 {featureype} 失败：当前节点及子节点中没有对应参数组件。", this);
				continue;
			}
			SetOperableEnabled(featureype, operableData);
			if (!operableData.isActiveAndEnabled)
			{
				Debug.LogWarning($"SceneEffectMap 已启用 {featureype} 参数组件，但其 GameObject 当前未激活，效果不会生效。", operableData);
			}
		}
		int num = 0;
		for (int j = 0; j < recordedLocalVolumeStates.Count; j++)
		{
			VolumeEx volume = recordedLocalVolumeStates.get_Item(j).volume;
			if (volume == null || !hashSet2.Contains(volume))
			{
				continue;
			}
			volume.Priority = float.MaxValue / (float)(num + 1);
			num++;
			List<BaseVolume> customVolumes = volume.CustomVolumes;
			if (customVolumes != null)
			{
				for (int k = 0; k < customVolumes.Count; k++)
				{
					BaseVolume baseVolume = customVolumes.get_Item(k);
					if (!(baseVolume == null) && TryGetConfiguredVolumeFeature(baseVolume.GetType(), out var feature) && (!effectiveFeatures.Contains(feature) || ContainsFeature(forcelyCloseItem, feature)))
					{
						baseVolume.active = false;
						baseVolume.SelfActive.overrideState = true;
						baseVolume.SelfActive.value = false;
					}
				}
			}
			volume.enabled = true;
			if (!volume.isActiveAndEnabled)
			{
				Debug.LogWarning("SceneEffectMap 已启用本地 VolumeEx，但其 GameObject 当前未激活，效果不会生效：" + volume.gameObject.name, volume);
			}
		}
	}

	private void CollectAffectedFeatures()
	{
		affectedFeatures.Clear();
		affectedFeatures.UnionWith(effectiveFeatures);
	}

	private static void AddFeatureIds(List<Featureype> source, HashSet<int> target)
	{
		if (source == null)
		{
			return;
		}
		for (int i = 0; i < source.Count; i++)
		{
			if (source.get_Item(i) != Featureype.None)
			{
				target.Add((int)source.get_Item(i));
			}
		}
	}

	private void CollectLocalSources()
	{
		localVolumeSources.Clear();
		localOperableSources.Clear();
		recordedLocalVolumeStates.Clear();
		recordedLocalParameterStates.Clear();
		VolumeEx[] componentsInChildren = GetComponentsInChildren<VolumeEx>(includeInactive: true);
		Featureype feature;
		foreach (VolumeEx volumeEx in componentsInChildren)
		{
			if (volumeEx == null)
			{
				continue;
			}
			List<BaseVolume> customVolumes = volumeEx.CustomVolumes;
			if (customVolumes == null)
			{
				continue;
			}
			bool flag = false;
			for (int j = 0; j < customVolumes.Count; j++)
			{
				BaseVolume baseVolume = customVolumes.get_Item(j);
				if (!(baseVolume == null) && TryGetForcelyOpenVolumeFeature(baseVolume.GetType(), out feature))
				{
					flag = true;
					localVolumeSources.Add(new LocalVolumeSource
					{
						owner = volumeEx,
						volume = baseVolume
					});
				}
			}
			if (!flag)
			{
				continue;
			}
			recordedLocalVolumeStates.Add(new VolumeExState
			{
				volume = volumeEx,
				priority = volumeEx.Priority
			});
			for (int k = 0; k < customVolumes.Count; k++)
			{
				BaseVolume baseVolume2 = customVolumes.get_Item(k);
				if (!(baseVolume2 == null) && TryGetConfiguredVolumeFeature(baseVolume2.GetType(), out feature))
				{
					recordedLocalParameterStates.Add(new LocalVolumeState
					{
						volume = baseVolume2,
						active = baseVolume2.active,
						selfActive = baseVolume2.SelfActive.value,
						selfActiveOverride = baseVolume2.SelfActive.overrideState,
						lodLevel = baseVolume2.LODLevel.value,
						lodLevelOverride = baseVolume2.LODLevel.overrideState
					});
				}
			}
		}
		OperableData[] componentsInChildren2 = GetComponentsInChildren<OperableData>(includeInactive: true);
		for (int l = 0; l < componentsInChildren2.Length; l++)
		{
			if (componentsInChildren2[l] != null && TryGetForcelyOpenOperableFeature(componentsInChildren2[l].GetType(), out feature))
			{
				localOperableSources.Add(componentsInChildren2[l]);
			}
		}
	}

	private bool FindLocalVolumeSource(Type volumeType, out LocalVolumeSource source)
	{
		for (int i = 0; i < localVolumeSources.Count; i++)
		{
			LocalVolumeSource localVolumeSource = localVolumeSources.get_Item(i);
			if (localVolumeSource.volume != null && localVolumeSource.volume.GetType() == volumeType)
			{
				source = localVolumeSource;
				return true;
			}
		}
		source = default;
		return false;
	}

	private OperableData FindLocalOperableSource(Type operableType)
	{
		for (int i = 0; i < localOperableSources.Count; i++)
		{
			OperableData operableData = localOperableSources.get_Item(i);
			if (operableData != null && operableData.GetType() == operableType)
			{
				return operableData;
			}
		}
		return null;
	}

	private void SetOperableEnabled(Featureype feature, OperableData enabledSource)
	{
		Type operableType = GetOperableType(feature);
		if (operableType == null)
		{
			return;
		}
		foreach (KeyValuePair<OperableData, bool> recordedOperableState in recordedOperableStates)
		{
			OperableData key = recordedOperableState.Key;
			if (key != null && key.GetType() == operableType)
			{
				key.enabled = key == enabledSource;
			}
		}
	}

	private static void CopyVolumeParameters(BaseVolume source, BaseVolume target)
	{
		if (source == null || target == null || source.GetType() != target.GetType())
		{
			return;
		}
		ReadOnlyCollection<VolumeParameter> parameters = source.parameters;
		ReadOnlyCollection<VolumeParameter> parameters2 = target.parameters;
		int num = Mathf.Min(parameters.Count, parameters2.Count);
		for (int i = 0; i < num; i++)
		{
			VolumeParameter volumeParameter = parameters.get_Item(i);
			VolumeParameter volumeParameter2 = parameters2.get_Item(i);
			if (volumeParameter != null && volumeParameter2 != null)
			{
				volumeParameter2.overrideState = volumeParameter.overrideState;
				volumeParameter2.SetValue(volumeParameter);
			}
		}
	}

	private void ClearRecordedStates()
	{
		foreach (KeyValuePair<Featureype, VolumeState> recordedVolumeState in recordedVolumeStates)
		{
			BaseVolume snapshot = recordedVolumeState.Value.snapshot;
			if (snapshot != null)
			{
				GameRender.DestroyUnityObject(snapshot);
			}
		}
		recordedVolumeStates.Clear();
		recordedOperableStates.Clear();
		recordedLocalVolumeStates.Clear();
		recordedLocalParameterStates.Clear();
		localVolumeSources.Clear();
		localOperableSources.Clear();
		behaviorFeaturesPlayed = false;
		affectedFeatures.Clear();
	}

	private void HoldConfiguredEffects()
	{
		if (!Application.isPlaying || forcelyOpenItem == null || forcelyOpenItem.Count < 1)
		{
			return;
		}
		VolumeEx[] componentsInChildren = GetComponentsInChildren<VolumeEx>(includeInactive: true);
		Featureype feature;
		foreach (VolumeEx volumeEx in componentsInChildren)
		{
			if (volumeEx == null)
			{
				continue;
			}
			List<BaseVolume> customVolumes = volumeEx.CustomVolumes;
			if (customVolumes == null)
			{
				continue;
			}
			for (int j = 0; j < customVolumes.Count; j++)
			{
				BaseVolume baseVolume = customVolumes.get_Item(j);
				if (baseVolume != null && TryGetConfiguredVolumeFeature(baseVolume.GetType(), out feature))
				{
					volumeEx.enabled = false;
					break;
				}
			}
		}
		OperableData[] componentsInChildren2 = GetComponentsInChildren<OperableData>(includeInactive: true);
		foreach (OperableData operableData in componentsInChildren2)
		{
			if (operableData != null && TryGetConfiguredOperableFeature(operableData.GetType(), out feature))
			{
				operableData.enabled = false;
			}
		}
	}

	private bool TryGetForcelyOpenVolumeFeature(Type volumeType, out Featureype feature)
	{
		if (TryGetConfiguredVolumeFeature(volumeType, out feature) && effectiveFeatures.Contains(feature) && !ContainsFeature(forcelyCloseItem, feature))
		{
			return true;
		}
		feature = Featureype.None;
		return false;
	}

	private bool TryGetForcelyOpenOperableFeature(Type operableType, out Featureype feature)
	{
		if (TryGetConfiguredOperableFeature(operableType, out feature) && effectiveFeatures.Contains(feature) && !ContainsFeature(forcelyCloseItem, feature))
		{
			return true;
		}
		feature = Featureype.None;
		return false;
	}

	private bool TryGetConfiguredVolumeFeature(Type volumeType, out Featureype feature)
	{
		for (int i = 0; i < forcelyOpenItem.Count; i++)
		{
			Featureype featureype = forcelyOpenItem.get_Item(i);
			if (GetVolumeType(featureype) == volumeType)
			{
				feature = featureype;
				return true;
			}
		}
		feature = Featureype.None;
		return false;
	}

	private bool TryGetConfiguredOperableFeature(Type operableType, out Featureype feature)
	{
		for (int i = 0; i < forcelyOpenItem.Count; i++)
		{
			Featureype featureype = forcelyOpenItem.get_Item(i);
			if (GetOperableType(featureype) == operableType)
			{
				feature = featureype;
				return true;
			}
		}
		feature = Featureype.None;
		return false;
	}

	private static bool ContainsFeature(List<Featureype> features, Featureype feature)
	{
		return features?.Contains(feature) ?? false;
	}

	private static Type GetVolumeType(Featureype feature)
	{
		return feature switch
		{
			Featureype.BlackWhiteVolume => typeof(BlackWhiteVolume), 
			Featureype.BloomVolume => typeof(BloomVolume), 
			Featureype.BlurVolume => typeof(BlurVolume), 
			Featureype.ColorAdjustmentsVolume => typeof(ColorAdjustmentsVolume), 
			Featureype.ColorBalanceVolume => typeof(ColorBalanceVolume), 
			Featureype.CrackVolume => typeof(CrackVolume), 
			Featureype.DepthOfFieldUnityVolume => typeof(DepthOfFieldUnityVolume), 
			Featureype.DepthOfFieldVolume => typeof(DepthOfFieldVolume), 
			Featureype.FaultsignalVolume => typeof(FaultsignalVolume), 
			Featureype.FogVolume => typeof(FogVolume), 
			Featureype.RoomViewVolume => typeof(RoomViewVolume), 
			Featureype.FXAAVolume => typeof(FXAAVolume), 
			Featureype.ImageretentionVolume => typeof(ImageretentionVolume), 
			Featureype.LiftGammaGainVolume => typeof(LiftGammaGainVolume), 
			Featureype.NegativeVolume => typeof(NegativeVolume), 
			Featureype.RadialBlurVolume => typeof(RadialBlurVolume), 
			Featureype.RGBSplitVolume => typeof(RGBSplitVolume), 
			Featureype.SharpenVolume => typeof(SharpenVolume), 
			Featureype.SnowflakeScreenVolume => typeof(SnowflakeScreenVolume), 
			Featureype.VignetteVolume => typeof(VignetteVolume), 
			_ => null, 
		};
	}

	private static Type GetOperableType(Featureype feature)
	{
		return feature switch
		{
			Featureype.CharacterExposure => typeof(OperableCharacterExposure), 
			Featureype.SceneExposure => typeof(OperableSceneExposure), 
			_ => null, 
		};
	}
}
