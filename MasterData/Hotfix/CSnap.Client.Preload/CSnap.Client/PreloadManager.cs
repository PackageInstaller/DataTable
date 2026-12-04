#define LOG_PUBLISH
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using CSnap.Core;
using CSnap.Framework.PrefabPool;
using CSnap.Math;
using CustomGamePlay;
using UnityEngine;
using cfg.AI;
using cfg.GamePlay;
using cfg.common;
using com.csnap.framework.asset;

namespace CSnap.Client;

public class PreloadManager : MonoSingleton<PreloadManager>
{
	public CommonAssetPreloadItem[] commonAssets;

	public ShaderVariantCollection[] shaderVariantCollections;

	public PlatformSVCItem[] platformExtensionSVCs;

	public UIntPreloadSettingSerializableLookup mapPreloadSettings = new UIntPreloadSettingSerializableLookup();

	public UIntPreloadSettingSerializableLookup commonMapPreloadSetting = new UIntPreloadSettingSerializableLookup();

	public const string SCENE_SPAWN_PRELOAD_PATH = "Assets/GameRes/ConfigAsset/Preload/SceneSpawnPreloadInfo.bytes";

	private SceneSpawnPreloadInfos _sceneSpawnPreloadInfos;

	private Dictionary<string, PreloadItem> _preloadPrefabs;

	private HashSet<string> _preloadNormalAssets;

	private LoadingArgs _loadingArgs;

	private PrefabPool _gameObjectPool;

	private int preloadMask;

	private Func<string, string> _pathWrapper;

	private static readonly string ASSET_PATH = "Assets/GameRes/ConfigAsset/Preload/PreloadManager.prefab";

	private Dictionary<string, string> ConversionMap = new Dictionary<string, string>
	{
		{ "FA12", "AA12" },
		{ "PP15", "PA15" },
		{ "M1891", "M1981" }
	};

	private bool PreLoadStart;

	private bool _isPreloadProcessFinished;

	private readonly ShaderWarmupController _shaderWarmer = new ShaderWarmupController();

	public static bool HasInit => MonoSingleton<PreloadManager>.m_HasInit;

	public static void StartUp()
	{
		IUserAsset userAsset = AssetBundleManager.LoadAssetSync(ASSET_PATH);
		if (userAsset != null)
		{
			UnityEngine.Object.Instantiate(userAsset.GetAssetObject<GameObject>());
		}
		else
		{
			Debug.LogError("Cannot find preload manager asset " + ASSET_PATH);
		}
	}

	protected override void Init()
	{
		_preloadPrefabs = new Dictionary<string, PreloadItem>();
		_preloadNormalAssets = new HashSet<string>();
		preloadMask = 9;
		InitializePool();
	}

	public void InitializePool()
	{
		if (_gameObjectPool == null)
		{
			GameObject gameObject = GameObject.Find("NewPoolService");
			if (gameObject == null)
			{
				gameObject = new GameObject("NewPoolService");
				UnityEngine.Object.DontDestroyOnLoad(gameObject);
			}
			GameObject gameObject2 = GameObject.Find("DefaultPool");
			if (gameObject2 == null)
			{
				gameObject2 = new GameObject("DefaultPool");
				gameObject2.transform.SetParent(gameObject.transform);
				_gameObjectPool = gameObject2.AddComponent<PrefabPool>();
			}
			else
			{
				_gameObjectPool = gameObject2.GetComponent<PrefabPool>();
			}
			_gameObjectPool.Init(AssetFacade4Battle.InstantiateGameObject, AssetFacade4Battle.AsyncInstantiateGameObject, PathMapper.WrapPath, gameObject2.transform);
			_pathWrapper = PathMapper.WrapPath;
		}
	}

	public void PreloadAsync(uint mapId, uint extentModeId, List<PreRoleAssetInfo> preRoleAssetInfos)
	{
		PreLoadStart = true;
		_loadingArgs = default;
		_preloadPrefabs.Clear();
		_preloadNormalAssets.Clear();
		CommonAssetPreloadItem[] array = commonAssets;
		foreach (CommonAssetPreloadItem commonAssetPreloadItem in array)
		{
			_preloadNormalAssets.Add(commonAssetPreloadItem.path);
		}
		CollectRolePreloadAssets(preRoleAssetInfos);
		CollectMapPreloadAssets(mapId, extentModeId);
		CollectCommonMapPreloadAssets(mapId);
		DoPreloadAsync();
	}

	private void CollectSceneSpawnPreloadAssets(uint idMS)
	{
		if (_sceneSpawnPreloadInfos == null)
		{
			IUserAsset userAsset = AssetBundleManager.LoadAssetSync("Assets/GameRes/ConfigAsset/Preload/SceneSpawnPreloadInfo.bytes");
			if (userAsset != null)
			{
				using NativeByteReader reader = new NativeByteReader(userAsset.GetAssetObject<TextAsset>().bytes);
				_sceneSpawnPreloadInfos = new SceneSpawnPreloadInfos();
				_sceneSpawnPreloadInfos.Read(reader);
			}
		}
		SceneSpawnPreloadInfo sceneSpawnPreloadInfo = _sceneSpawnPreloadInfos?.GetInfoByIdMs(idMS);
		if (sceneSpawnPreloadInfo == null)
		{
			return;
		}
		TbMonsterType tbMonsterType = PbConfigManager.GetTables().TbMonsterType;
		TbMonsterInstance tbMonsterInstance = PbConfigManager.GetTables().TbMonsterInstance;
		int[] monsterIds = sceneSpawnPreloadInfo.monsterIds;
		int[] monsterCounts = sceneSpawnPreloadInfo.monsterCounts;
		for (int i = 0; i < monsterIds.Length; i++)
		{
			MonsterInstance monsterInstance = tbMonsterInstance.Get(monsterIds[i]);
			MonsterType byId = tbMonsterType.GetById(monsterInstance.MonsterTypeId);
			if (byId != null)
			{
				if (!string.IsNullOrEmpty(byId.PrefabPath))
				{
					AppendToPreloadPrefabList(byId.PrefabPath, monsterCounts[i]);
				}
				if (!string.IsNullOrEmpty(byId.AnimationConfigPath))
				{
					_preloadNormalAssets.Add(byId.AnimationConfigPath);
				}
				if (!string.IsNullOrEmpty(byId.LeftArmAnimationConfigPath))
				{
					_preloadNormalAssets.Add(byId.LeftArmAnimationConfigPath);
				}
				if (!string.IsNullOrEmpty(byId.RightArmAnimationConfigPath))
				{
					_preloadNormalAssets.Add(byId.RightArmAnimationConfigPath);
				}
				if (!string.IsNullOrEmpty(byId.NoneArmAnimationConfigPath))
				{
					_preloadNormalAssets.Add(byId.NoneArmAnimationConfigPath);
				}
				if (!string.IsNullOrEmpty(byId.LegAnimationConfigPath))
				{
					_preloadNormalAssets.Add(byId.LegAnimationConfigPath);
				}
				if (!string.IsNullOrEmpty(byId.ExtraAnimationConfigPath))
				{
					_preloadNormalAssets.Add(byId.ExtraAnimationConfigPath);
				}
				if (!string.IsNullOrEmpty(byId.HeadAnimationConfigPath))
				{
					_preloadNormalAssets.Add(byId.HeadAnimationConfigPath);
				}
			}
		}
		TbInteractInstance tbInteractInstance = PbConfigManager.GetTables().TbInteractInstance;
		int[] interactIds = sceneSpawnPreloadInfo.interactIds;
		int[] interactCounts = sceneSpawnPreloadInfo.interactCounts;
		for (int j = 0; j < interactIds.Length; j++)
		{
			InteractInstance interactInstance = tbInteractInstance.Get(interactIds[j]);
			if (interactInstance != null && !string.IsNullOrEmpty(interactInstance.ClientResPath))
			{
				AppendToPreloadPrefabList(interactInstance.ClientResPath, interactCounts[j]);
			}
		}
	}

	private void CollectRolePreloadAssets(List<PreRoleAssetInfo> preRoleAssetInfos)
	{
		if (preRoleAssetInfos.Count <= 0)
		{
			return;
		}
		foreach (PreRoleAssetInfo preRoleAssetInfo in preRoleAssetInfos)
		{
			int num = preRoleAssetInfo.roleId;
			int weaponSkinId = preRoleAssetInfo.weaponSkinId;
			if (preRoleAssetInfo.roleSkinId > 0)
			{
				num = preRoleAssetInfo.roleSkinId;
			}
			if (weaponSkinId > 0)
			{
				CollectWeaponAssets(weaponSkinId, preRoleAssetInfo.isLocal);
			}
			if (num <= 0)
			{
				continue;
			}
			RoleSkin roleSkin = PbConfigManager.GetTables().TbRoleSkin.Get(num);
			if (roleSkin == null)
			{
				Log.Error($"Preload can't find TbRoleSkin {num}");
				continue;
			}
			RoleAvatarConfig roleAvatarConfig = PbConfigManager.GetTables().TbRoleAvatar.Get(roleSkin.AvatarId);
			if (roleAvatarConfig == null)
			{
				Log.Error($"Preload can't find TbRoleAvatar {roleSkin.AvatarId}");
				continue;
			}
			if (string.IsNullOrEmpty(roleAvatarConfig.Fpassetname))
			{
				Log.Error($"Preload roleAvatarConfig.Tpassetname is null {roleSkin.AvatarId}");
				continue;
			}
			if (AssetManagerSetting.LoadSetting().IsUseSubpackage() && !AssetCtrl.CanLoadTemp(roleAvatarConfig.Fpassetname))
			{
				roleSkin = PbConfigManager.GetTables().TbRoleSkin.Get(roleSkin.RoleId);
				if (roleSkin == null)
				{
					Log.Error($"Preload can't find TbRoleAvatar {roleSkin.RoleId}");
					continue;
				}
				roleAvatarConfig = PbConfigManager.GetTables().TbRoleAvatar.Get(roleSkin.AvatarId);
				if (roleAvatarConfig == null)
				{
					Log.Error($"Preload can't find TbRoleAvatar {roleSkin.AvatarId}");
					continue;
				}
			}
			AssetType assetType = (preRoleAssetInfo.isLocal ? AssetType.Role : AssetType.None);
			if (!string.IsNullOrEmpty(roleAvatarConfig.Fpassetname))
			{
				if (preRoleAssetInfo.isLocal)
				{
					AppendToPreloadPrefabList(roleAvatarConfig.Fpassetname, 1, assetType);
				}
				else
				{
					string prefabPath = (string.IsNullOrEmpty(roleAvatarConfig.Tpassetname) ? (roleAvatarConfig.Fpassetname + "_3P") : roleAvatarConfig.Tpassetname);
					AppendToPreloadPrefabList(prefabPath, 1, assetType);
				}
			}
			if (!string.IsNullOrEmpty(roleAvatarConfig.HumanAnim))
			{
				if (preRoleAssetInfo.isLocal)
				{
					_preloadNormalAssets.Add(roleAvatarConfig.HumanAnim);
				}
				else
				{
					string item = (string.IsNullOrEmpty(roleAvatarConfig.HumanAnim3P) ? (roleAvatarConfig.HumanAnim + "_3P") : roleAvatarConfig.HumanAnim3P);
					_preloadNormalAssets.Add(item);
				}
			}
			if (!string.IsNullOrEmpty(roleAvatarConfig.OverrideChaAnim))
			{
				_preloadNormalAssets.Add(roleAvatarConfig.OverrideChaAnim);
			}
			if (!string.IsNullOrEmpty(roleAvatarConfig.SkillAnim))
			{
				_preloadNormalAssets.Add(roleAvatarConfig.SkillAnim);
			}
			int num2 = (preRoleAssetInfo.isLocal ? roleAvatarConfig.PermanentVFXAsset1P : roleAvatarConfig.PermanentVFXAsset3P);
			if (num2 > 0)
			{
				TBVFXBean tBVFXBean = PbConfigManager.GetTables().TBVFXConfig.Get(num2);
				if (tBVFXBean != null && !string.IsNullOrEmpty(tBVFXBean.AssetName))
				{
					AppendToPreloadPrefabList(tBVFXBean.AssetName, 1, assetType);
				}
			}
			int num3 = (preRoleAssetInfo.isLocal ? roleAvatarConfig.GallopVFXAsset1P : roleAvatarConfig.GallopVFXAsset3P);
			if (num3 > 0)
			{
				TBVFXBean tBVFXBean2 = PbConfigManager.GetTables().TBVFXConfig.Get(num3);
				if (tBVFXBean2 != null && !string.IsNullOrEmpty(tBVFXBean2.AssetName))
				{
					AppendToPreloadPrefabList(tBVFXBean2.AssetName, 1, assetType);
				}
			}
			foreach (VoiceConfig data in PbConfigManager.GetTables().TbVoiceConfig.DataList)
			{
				if (data.HeroID != roleSkin.RoleId)
				{
					continue;
				}
				string text = AudioManager.Instance.TryGetBank(data.Voice);
				if (string.IsNullOrEmpty(text))
				{
					continue;
				}
				Match match = Regex.Match(text, "^VOICE_(\\w+)_BATTLE$");
				if (match.Success)
				{
					string value = match.Groups.get_Item(1).Value;
					if (!ConversionMap.TryGetValue(value, out var value2))
					{
						value2 = value;
					}
					value = value2 + "_SKILL";
					AudioManager.Instance.RequestLoadBankAsync(text);
					AudioManager.Instance.RequestLoadBankAsync(value);
				}
			}
		}
	}

	private void CollectWeaponAssets(int weaponSkinId, bool isLocal)
	{
		TbWeaponSkin tbWeaponSkin = PbConfigManager.GetTables().TbWeaponSkin;
		WeaponSkin weaponSkin = tbWeaponSkin.Get(weaponSkinId);
		if (weaponSkin == null)
		{
			Log.Error($"can't get weaponskin {weaponSkinId}");
			return;
		}
		WeaponPersistenceConfigComponentData weaponPersistenceConfigData = WeaponTypeUtil.GetWeaponPersistenceConfigData(PbConfigManager.GetTables(), weaponSkin.ResourceId);
		if (weaponPersistenceConfigData == null || string.IsNullOrEmpty(weaponPersistenceConfigData.MeshAssetName3P))
		{
			Log.Error($"can't get weaponPersistenceConfigData {weaponSkin.ResourceId}");
			return;
		}
		WeaponFireLogicInstantConfigData weaponFireLogicInstantConfigData = PbConfigManager.GetTables().TbWeaponFireLogicInstantConfigData.Get(weaponPersistenceConfigData.FireLogicClassConfigFileName);
		if (AssetManagerSetting.LoadSetting().IsUseSubpackage() && !AssetCtrl.CanLoadTemp(weaponPersistenceConfigData.MeshAssetName3P))
		{
			weaponSkin = tbWeaponSkin.Get(weaponSkin.WeaponId);
			if (weaponSkin == null)
			{
				Log.Error($"can't get weaponskin {weaponSkinId}");
				return;
			}
			weaponPersistenceConfigData = WeaponTypeUtil.GetWeaponPersistenceConfigData(PbConfigManager.GetTables(), weaponSkin.ResourceId);
			weaponFireLogicInstantConfigData = PbConfigManager.GetTables().TbWeaponFireLogicInstantConfigData.Get(weaponPersistenceConfigData.FireLogicClassConfigFileName);
		}
		if (!string.IsNullOrEmpty(weaponSkin.OverrideWeaponAnim))
		{
			_preloadNormalAssets.Add(weaponSkin.OverrideWeaponAnim);
		}
		if (!string.IsNullOrEmpty(weaponSkin.OverrideWeaponAndChaAnim))
		{
			_preloadNormalAssets.Add(weaponSkin.OverrideWeaponAndChaAnim);
		}
		AppendToPreloadPrefabList(weaponPersistenceConfigData.MeshAssetName3P, 1, AssetType.Role);
		string fireCloseSoundFp = weaponPersistenceConfigData.FireCloseSoundFp;
		string bankName = AudioManager.Instance.TryGetBank(fireCloseSoundFp);
		AudioManager.Instance.RequestLoadBankAsync(bankName);
		bankName = AudioManager.Instance.TryGetBank(weaponPersistenceConfigData.ReloadSound1P);
		AudioManager.Instance.RequestLoadBankAsync(bankName);
		CollectWeaponEffect(weaponPersistenceConfigData.MuzzleFlashAsset);
		CollectWeaponEffect(weaponPersistenceConfigData.MuzzleHotSmokeAsset);
		CollectWeaponEffect(weaponPersistenceConfigData.EjectPortHotSmokeAsset);
		CollectWeaponEffect(weaponPersistenceConfigData.MuzzleDistortionAsset);
		CollectWeaponEffect(weaponPersistenceConfigData.EjectPortDistortionSocket);
		CollectWeaponEffect(weaponPersistenceConfigData.VFXKeepNormalAsset1P);
		CollectWeaponEffect(weaponPersistenceConfigData.VFXTriggerFireKilledAsset1P);
		CollectWeaponEffect(weaponPersistenceConfigData.VFXTriggerFireKilledDeadAsset1P);
		CollectWeaponEffect(weaponPersistenceConfigData.VFXTriggerFireKilledDeadAsset3P);
		foreach (int item in weaponPersistenceConfigData.VFXTriggerContinueFireKilledAsset1P)
		{
			CollectWeaponEffect(item);
		}
		CollectWeaponEffect(weaponPersistenceConfigData.MuzzleFlashAssetL);
		CollectWeaponEffect(weaponPersistenceConfigData.MuzzleHotSmokeAssetL);
		CollectWeaponEffect(weaponPersistenceConfigData.EjectPortHotSmokeAssetL);
		CollectWeaponEffect(weaponPersistenceConfigData.MuzzleDistortionAssetL);
		CollectWeaponEffect(weaponPersistenceConfigData.EjectPortDistortionSocketL);
		CollectWeaponEffect(weaponPersistenceConfigData.VFXKeepNormalAsset1PL);
		CollectWeaponEffect(weaponPersistenceConfigData.VFXTriggerFireKilledAsset1PL);
		foreach (int item2 in weaponPersistenceConfigData.VFXTriggerContinueFireKilledAsset1PL)
		{
			CollectWeaponEffect(item2);
		}
		WeaponSkinsHUD weaponSkinsHUD = PbConfigManager.GetTables().TbWeaponSkinsHUD.Get(weaponSkinId);
		if (weaponSkinsHUD != null && !string.IsNullOrEmpty(weaponSkinsHUD.PvpKillNotice))
		{
			AppendToPreloadPrefabList(weaponSkinsHUD.PvpKillNotice, 1);
		}
		if (isLocal)
		{
			if (weaponSkinsHUD != null && !string.IsNullOrEmpty(weaponSkinsHUD.KillFeedback))
			{
				AppendToPreloadPrefabList(weaponSkinsHUD.KillFeedback, 1);
			}
			else
			{
				AppendToPreloadPrefabList("KillFeedBackPanelController", 1);
			}
		}
		if (weaponFireLogicInstantConfigData == null || weaponFireLogicInstantConfigData.OneShotBulletCount.Count <= 0)
		{
			return;
		}
		_preloadNormalAssets.Add(weaponFireLogicInstantConfigData.AimSightDuringFireStateCameraEffect);
		_preloadNormalAssets.Add(weaponFireLogicInstantConfigData.HipFireDuringFireStateCameraEffect);
		int count = weaponFireLogicInstantConfigData.OneShotBulletCount.get_Item(0);
		if (isLocal)
		{
			foreach (int item3 in weaponPersistenceConfigData.FireTrackFlashAssetsFP)
			{
				CollectWeaponEffect(item3, count);
			}
			if (GameExportDefine.CurrentQuality <= QualityForDevice.Low)
			{
				return;
			}
			{
				foreach (int item4 in weaponPersistenceConfigData.FireTrackSmokeAssetsFP)
				{
					CollectWeaponEffect(item4, count);
				}
				return;
			}
		}
		foreach (int item5 in weaponPersistenceConfigData.FireTrackFlashAssetsTP)
		{
			CollectWeaponEffect(item5, count);
		}
		if (GameExportDefine.CurrentQuality <= QualityForDevice.Low)
		{
			return;
		}
		foreach (int item6 in weaponPersistenceConfigData.FireTrackSmokeAssetsTP)
		{
			CollectWeaponEffect(item6, count);
		}
	}

	private void CollectWeaponEffect(int effectAssetId, int count = 1)
	{
		if (effectAssetId > 0)
		{
			TBVFXBean tBVFXBean = PbConfigManager.GetTables().TBVFXConfig.Get(effectAssetId);
			if (tBVFXBean != null && !string.IsNullOrEmpty(tBVFXBean.AssetName))
			{
				AppendToPreloadPrefabList(tBVFXBean.AssetName, count, AssetType.VFX);
			}
		}
	}

	private void CollectCommonMapPreloadAssets(uint mapId)
	{
		if (commonMapPreloadSetting == null)
		{
			return;
		}
		uint key = mapId % 10000;
		if (commonMapPreloadSetting.TryGetValue(key, out var value))
		{
			PrefabPreloadItem[] prefabItems = value.prefabItems;
			foreach (PrefabPreloadItem prefabPreloadItem in prefabItems)
			{
				AppendToPreloadPrefabList(prefabPreloadItem.prefabPath, prefabPreloadItem);
			}
		}
	}

	private void CollectMapPreloadAssets(uint mapId, uint extentModeId)
	{
		uint key = ((extentModeId != 0) ? (extentModeId * 100000000 + mapId) : mapId);
		if (mapPreloadSettings.TryGetValue(key, out var value))
		{
			PrefabPreloadItem[] prefabItems = value.prefabItems;
			foreach (PrefabPreloadItem prefabPreloadItem in prefabItems)
			{
				AppendToPreloadPrefabList(prefabPreloadItem.prefabPath, prefabPreloadItem);
			}
		}
	}

	private void DoPreloadAsync()
	{
		foreach (KeyValuePair<string, PreloadItem> preloadPrefab in _preloadPrefabs)
		{
			if (!string.IsNullOrEmpty(preloadPrefab.Key))
			{
				int preloadCount = preloadPrefab.Value.preloadCount;
				string path = _pathWrapper(preloadPrefab.Key);
				bool flag = true;
				if (((uint)preloadPrefab.Value.assetType & (uint)preloadMask) != 0)
				{
					_loadingArgs.obj_num += preloadCount;
					flag = false;
				}
				if (flag)
				{
					_gameObjectPool.Preload(path, preloadCount, preloadPrefab.Value.recycleType);
				}
				else
				{
					_gameObjectPool.PreloadSync(path, preloadCount, preloadPrefab.Value.recycleType);
				}
			}
		}
		foreach (string preloadNormalAsset in _preloadNormalAssets)
		{
			if (!string.IsNullOrEmpty(preloadNormalAsset))
			{
				AssetFacade4Battle.LoadAssetAsync<UnityEngine.Object>(preloadNormalAsset, null, null);
			}
		}
	}

	private void AppendToPreloadPrefabList(string prefabPath, PrefabPreloadItem prefabPreloadItem)
	{
		if (!string.IsNullOrEmpty(prefabPath) && prefabPreloadItem.preloadCount > 0)
		{
			PreloadItem value = new PreloadItem
			{
				preloadCount = prefabPreloadItem.preloadCount,
				assetType = prefabPreloadItem.assetType,
				recycleType = prefabPreloadItem.recycleType
			};
			if (_preloadPrefabs.TryGetValue(prefabPath, out var value2))
			{
				value.recycleType = value2.recycleType;
				value.assetType = value2.assetType;
				value.preloadCount += value2.preloadCount;
				_preloadPrefabs.set_Item(prefabPath, value);
			}
			else
			{
				value.assetType = prefabPreloadItem.assetType;
				_preloadPrefabs.Add(prefabPath, value);
			}
			if (((uint)prefabPreloadItem.assetType & (uint)preloadMask) != 0)
			{
				_loadingArgs.is_loading = true;
				_loadingArgs.obj_num_total += prefabPreloadItem.preloadCount;
			}
		}
	}

	private void AppendToPreloadPrefabList(string prefabPath, int count, AssetType assetType = AssetType.None)
	{
		if (!string.IsNullOrEmpty(prefabPath) && count > 0)
		{
			PreloadItem value = new PreloadItem
			{
				preloadCount = count
			};
			if (_preloadPrefabs.TryGetValue(prefabPath, out var value2))
			{
				value.assetType = value2.assetType;
				value.recycleType = value.recycleType;
				value.preloadCount += value2.preloadCount;
				_preloadPrefabs.set_Item(prefabPath, value);
			}
			else
			{
				value.assetType = assetType;
				_preloadPrefabs.Add(prefabPath, value);
			}
			if (((uint)assetType & (uint)preloadMask) != 0)
			{
				_loadingArgs.is_loading = true;
				_loadingArgs.obj_num_total += count;
			}
		}
	}

	public IEnumerator WarmupShaderVariantsAsync(float startProgress, float endProgress, bool updateLoading, bool ignoreTimeOut)
	{
		List<ShaderVariantCollection> list = new List<ShaderVariantCollection>();
		if (shaderVariantCollections != null)
		{
			list.AddRange(shaderVariantCollections);
		}
		if (platformExtensionSVCs != null)
		{
			RuntimePlatform platform = Application.platform;
			PlatformSVCItem[] array = platformExtensionSVCs;
			for (int i = 0; i < array.Length; i++)
			{
				PlatformSVCItem platformSVCItem = array[i];
				if (platformSVCItem.platform == platform && platformSVCItem.collections != null)
				{
					list.AddRange(platformSVCItem.collections);
				}
			}
		}
		yield return _shaderWarmer.WarmupAsync(list.ToArray(), (float percent) =>
		{
			if (updateLoading)
			{
				float arg = Mathf.Lerp(startProgress, endProgress, percent);
				Signals.Get<LoadingPanelSignal>().Dispatch(arg, arg2: false);
			}
		}, ignoreTimeOut);
	}

	public float GetLoadingPercent()
	{
		if (!_loadingArgs.is_loading)
		{
			return PreLoadStart ? 1 : 0;
		}
		float num = 0f;
		if (_loadingArgs.obj_num_total > 0)
		{
			num = (float)_loadingArgs.obj_num / ((float)_loadingArgs.obj_num_total * 1f);
			num = math.min(1f, num);
		}
		else
		{
			num = 1f;
		}
		_loadingArgs.process = num * 1f;
		if (_loadingArgs.process >= 1f && !_isPreloadProcessFinished)
		{
			_isPreloadProcessFinished = true;
			Log.Publish($"[Loading][GetLoadingPercent] _isPreloadProcessFinished preload asset finish percent：{num}");
		}
		return _loadingArgs.process;
	}

	protected override void Dispose()
	{
		PreLoadStart = false;
		_isPreloadProcessFinished = false;
		_gameObjectPool = null;
	}
}
