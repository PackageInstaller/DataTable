using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using UnityEngine;

namespace BlackJack.ProjectU.Scene;

public class ArenaSceneTask(string p1) : MapSceneBase(p1)
{
	private SceneType m_sceneType;

	private List<GameObject> m_facilityGameObjects = new List<GameObject>();

	protected static readonly string BattleSceneIdString = "BattleSceneIdString";

	protected static readonly string BattleTypeString = "BattleTypeString";

	private ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public static ArenaSceneTask Instance { get; private set; }

	public static void StartArenaSceneTask(int p1, SceneType p2, Action p3 = null)
	{
		string name = typeof(ArenaSceneTask).Name;
		Instance = new ArenaSceneTask(name)
		{
			m_pipeCtxDefault = 
			{
				m_updateViewAction = p3
			}
		};
		UIIntentCustom uIIntentCustom = new UIIntentCustom(name);
		uIIntentCustom.SetParam(BattleSceneIdString, p1);
		uIIntentCustom.SetParam(BattleTypeString, p2);
		Instance.Start(uIIntentCustom);
	}

	protected override void AnalyzeIntent(object p1)
	{
		UIIntentCustom uIIntentCustom = (UIIntentCustom)p1;
		if (p1 != null)
		{
			m_sceneType = uIIntentCustom.GetStructParam<SceneType>(BattleTypeString);
			int structParam = uIIntentCustom.GetStructParam<int>(BattleSceneIdString);
			BattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(structParam);
			if (BattleSceneInfo == null)
			{
				throw new NullReferenceException("加载地图时获取不到场景信息，Id：" + structParam);
			}
			BattleMapInfo = ConfigDataBattleMapLoader.Instance.GetConfigDataBattleMapInfo(BattleSceneInfo.BattleMapId);
		}
	}

	protected override void StartLoadStaticRes(MapSceneUpdatePipeLineCtxBase p1)
	{
		m_layerDescs = new LayerDesc[1];
		m_layerDescs[0].m_layerResPath = string.Format("Assets/GameProject/RuntimeAssets/Scenes/{0}{1}{2}.unity", BattleSceneInfo.BattleMapResPath, BattleSceneInfo.BattleMapId, "");
		m_layerDescs[0].m_layerName = $"BattleMap_{BattleSceneInfo.BattleMapId}";
		base.StartLoadStaticRes(p1);
	}

	protected override void OnLoadStaticResCompleted(MapSceneUpdatePipeLineCtxBase p1)
	{
		CollectSceneObject(MapType.E_MAIN);
		base.OnLoadStaticResCompleted(p1);
	}

	protected override void PreloadSceneResource()
	{
		LoaderBase loaderBase = new LoaderBase(99999);
		Singleton<LoaderManager>.Instance.AddLoader(loaderBase);
		loaderBase.AddResourcePath("Assets/GameProject/RuntimeAssets/Noise_ABS/Presets/Noise/ProjectUBattleCameraShake.asset");
		loaderBase.AddResourcePath("Assets/GameProject/RuntimeAssets/FX/CommonFX/GridFX_ABS/Prefab/SetupPrefab_Mine.prefab");
		loaderBase.AddResourcePath("Assets/GameProject/RuntimeAssets/FX/CommonFX/GridFX_ABS/Prefab/SetupArrowPrefab_Mine.prefab");
		loaderBase.AddResourcePath("Assets/GameProject/RuntimeAssets/FX/CommonFX/GridFX_ABS/Prefab/SetupPrefab_Enemy.prefab");
		loaderBase.AddResourcePath("Assets/GameProject/RuntimeAssets/FX/CommonFX/GridFX_ABS/Prefab/SetupArrowPrefab_Enemy.prefab");
		loaderBase.AddResourcePath("Assets/GameProject/RuntimeAssets/FX/CommonFX/GridFX_ABS/Prefab/Activable.prefab");
		loaderBase.AddResourcePath("Assets/GameProject/RuntimeAssets/FX/CommonFX/GridFX_ABS/Prefab/Active.prefab");
		loaderBase.AddResourcePath("Assets/GameProject/RuntimeAssets/FX/CommonFX/GridFX_ABS/Prefab/Attackable.prefab");
		loaderBase.AddResourcePath("Assets/GameProject/RuntimeAssets/Scenes/CommonPrefab_ABS/CinemachineCameraPrefab.prefab");
		loaderBase.AddResourcePath("Assets/GameProject/RuntimeAssets/Materials_ABS/GridMaterial/GridMatPathOfNormalDecal.mat");
		loaderBase.AddResourcePath("Assets/GameProject/RuntimeAssets/Materials_ABS/GridMaterial/GridMatPathOfSelected.mat");
		loaderBase.AddResourcePath("Assets/GameProject/RuntimeAssets/Materials_ABS/GridMaterial/GridMatPathOfGuidePath.mat");
		foreach (BattleSceneGridBuffSetupInfo gridBuffSetup in BattleSceneInfo.GridBuffSetups)
		{
			ConfigDataGroundBufInfo configDataGroundBufInfo = ConfigDataLoader.Instance.GetConfigDataGroundBufInfo(gridBuffSetup.GridBuffId);
			if (configDataGroundBufInfo == null)
			{
				continue;
			}
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(configDataGroundBufInfo.CharacterID);
			if (configDataCharacterInfo != null)
			{
				ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(configDataCharacterInfo.CharacterShowId);
				if (configDataCharacterShowInfo != null)
				{
					loaderBase.AddResourcePath(configDataCharacterShowInfo.ResPath);
				}
			}
		}
		foreach (BattleSceneFaciliteActorSetupInfo faciliteActorSetup in BattleSceneInfo.FaciliteActorSetups)
		{
			ConfigDataFacilitieInfo configDataFacilitieInfo = ConfigDataLoader.Instance.GetConfigDataFacilitieInfo(faciliteActorSetup.FaciliteId);
			if (configDataFacilitieInfo == null)
			{
				continue;
			}
			ConfigDataCharacterInfo configDataCharacterInfo2 = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(configDataFacilitieInfo.CharacterID);
			if (configDataCharacterInfo2 != null)
			{
				ConfigDataCharacterShowInfo configDataCharacterShowInfo2 = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(configDataCharacterInfo2.CharacterShowId);
				if (configDataCharacterShowInfo2 != null)
				{
					loaderBase.AddResourcePath(configDataCharacterShowInfo2.ResPath);
				}
			}
		}
		if (m_sceneType == SceneType.Guild)
		{
			foreach (BattleSceneActorSetupInfo charActorSetup in BattleSceneInfo.CharActorSetups)
			{
				ConfigDataCharacterInfo configDataCharacterInfo3 = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(charActorSetup.CharacterId);
				if (configDataCharacterInfo3 != null)
				{
					ConfigDataCharacterShowInfo configDataCharacterShowInfo3 = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(configDataCharacterInfo3.CharacterShowId);
					if (configDataCharacterShowInfo3 != null)
					{
						loaderBase.AddResourcePath(configDataCharacterShowInfo3.ResPath);
					}
				}
			}
		}
		m_pipeCtxDefault.m_loadingDynamicResCorutineCount = 1;
		Singleton<LoaderManager>.Instance.StartLoad(() =>
		{
			m_pipeCtxDefault.m_loadingDynamicResCorutineCount = 0;
			if (IsLoadAllResCompleted(m_pipeCtxDefault))
			{
				OnLoadAllResCompleted(m_pipeCtxDefault);
			}
		}, p2: true);
	}

	protected override void InitializeVirtualCameraComponent()
	{
		base.InitializeVirtualCameraComponent();
		switch (m_sceneType)
		{
		case SceneType.Arena:
		{
			int curDefensiveBattleMapId = m_playerContext.GamePlayer._0024lHD().CurDefensiveBattleMapId;
			ConfigDataArenaBattleInfo configDataArenaBattleInfo = ConfigDataLoader.Instance.GetConfigDataArenaBattleInfo(curDefensiveBattleMapId);
			Grid2D p = new Grid2D(configDataArenaBattleInfo.DefendCameraX, configDataArenaBattleInfo.DefendCameraY);
			MonoSingleton<BattleSceneCameraManager>.Instance.SetCameraLookAtPos(p, p2: true);
			break;
		}
		case SceneType.Guild:
		{
			ConfigDataGuildDefendBattleInfo configDataGuildDefendBattleInfo = ConfigDataLoader.Instance.GetConfigDataGuildDefendBattleInfo(BattleSceneInfo.ID);
			if (configDataGuildDefendBattleInfo != null)
			{
				Grid2D p2 = new Grid2D(configDataGuildDefendBattleInfo.DefendCameraX, configDataGuildDefendBattleInfo.DefendCameraY);
				MonoSingleton<BattleSceneCameraManager>.Instance.SetCameraLookAtPos(p2, p2: true);
			}
			break;
		}
		case SceneType.SBSect:
		{
			ConfigDataSelfBuildSectBattleInfo configDataSelfBuildSectBattleInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectBattleInfo(BattleSceneInfo.ID);
			if (configDataSelfBuildSectBattleInfo != null)
			{
				MonoSingleton<BattleSceneCameraManager>.Instance.SetCameraLookAtPos(new Grid2D(configDataSelfBuildSectBattleInfo.DefendCameraX, configDataSelfBuildSectBattleInfo.DefendCameraY), p2: true);
				MonoSingleton<BattleSceneCameraManager>.Instance.SetCameraZoomValue((float)configDataSelfBuildSectBattleInfo.DefendCameraZoomValue / 100f + 1f);
			}
			break;
		}
		}
		if (BattleSceneInfo != null)
		{
			MonoSingleton<BattleSceneCameraManager>.Instance.SwitchSceneMapCamera(BattleSceneInfo.CameraVisions.get_Item(0));
		}
	}

	protected override void UpdateView(MapSceneUpdatePipeLineCtxBase p1)
	{
		base.UpdateView(p1);
		InitFacilityObject();
	}

	protected override void OnStop()
	{
		foreach (GameObject facilityGameObject in m_facilityGameObjects)
		{
			UnityEngine.Object.DestroyImmediate(facilityGameObject);
		}
		m_facilityGameObjects.Clear();
		base.OnStop();
		Instance = null;
	}

	private void InitFacilityObject()
	{
		foreach (BattleSceneGridBuffSetupInfo gridBuffSetup in BattleSceneInfo.GridBuffSetups)
		{
			ConfigDataGroundBufInfo configDataGroundBufInfo = ConfigDataLoader.Instance.GetConfigDataGroundBufInfo(gridBuffSetup.GridBuffId);
			if (configDataGroundBufInfo == null)
			{
				continue;
			}
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(configDataGroundBufInfo.CharacterID);
			if (configDataCharacterInfo != null)
			{
				ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(configDataCharacterInfo.CharacterShowId);
				if (configDataCharacterShowInfo != null)
				{
					GameObject gameObject = GameObjectInstanteUtil.Instantiate(Singleton<LoaderManager>.Instance.GetResource<GameObject>(configDataCharacterShowInfo.ResPath));
					gameObject.transform.position = new Vector3(gridBuffSetup.X, 0f, gridBuffSetup.Y);
					m_facilityGameObjects.Add(gameObject);
				}
			}
		}
		foreach (BattleSceneFaciliteActorSetupInfo faciliteActorSetup in BattleSceneInfo.FaciliteActorSetups)
		{
			ConfigDataFacilitieInfo configDataFacilitieInfo = ConfigDataLoader.Instance.GetConfigDataFacilitieInfo(faciliteActorSetup.FaciliteId);
			if (configDataFacilitieInfo == null)
			{
				continue;
			}
			ConfigDataCharacterInfo configDataCharacterInfo2 = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(configDataFacilitieInfo.CharacterID);
			if (configDataCharacterInfo2 != null)
			{
				ConfigDataCharacterShowInfo configDataCharacterShowInfo2 = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(configDataCharacterInfo2.CharacterShowId);
				if (configDataCharacterShowInfo2 != null)
				{
					GameObject gameObject2 = GameObjectInstanteUtil.Instantiate(Singleton<LoaderManager>.Instance.GetResource<GameObject>(configDataCharacterShowInfo2.ResPath));
					gameObject2.transform.position = new Vector3(faciliteActorSetup.X, 0f, faciliteActorSetup.Y);
					gameObject2.transform.forward = new Vector3(faciliteActorSetup.DirX - faciliteActorSetup.X, 0f, faciliteActorSetup.DirY - faciliteActorSetup.Y);
					m_facilityGameObjects.Add(gameObject2);
				}
			}
		}
		if (m_sceneType != SceneType.Guild && m_sceneType != SceneType.SBSect)
		{
			return;
		}
		foreach (BattleSceneActorSetupInfo charActorSetup in BattleSceneInfo.CharActorSetups)
		{
			ConfigDataCharacterInfo configDataCharacterInfo3 = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(charActorSetup.CharacterId);
			if (configDataCharacterInfo3 != null)
			{
				ConfigDataCharacterShowInfo configDataCharacterShowInfo3 = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(configDataCharacterInfo3.CharacterShowId);
				if (configDataCharacterShowInfo3 != null)
				{
					GameObject gameObject3 = GameObjectInstanteUtil.Instantiate(Singleton<LoaderManager>.Instance.GetResource<GameObject>(configDataCharacterShowInfo3.ResPath));
					gameObject3.transform.position = new Vector3(charActorSetup.X, 0f, charActorSetup.Y);
					gameObject3.transform.forward = new Vector3(charActorSetup.DirX - charActorSetup.X, 0f, charActorSetup.DirY - charActorSetup.Y);
					m_facilityGameObjects.Add(gameObject3);
				}
			}
		}
	}
}
