using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.Scene;

public class BattleSceneTask(string p1) : MapSceneBase(p1)
{
	private CombatOverridePosition m_combatOverridePosition;

	private UnitySceneLayer m_combatBattleLayer;

	private readonly Dictionary<int, BattleTreasureBoxView> m_treasureBoxMap = new Dictionary<int, BattleTreasureBoxView>();

	private int m_curMapIndex;

	private SceneLayerBase[] m_mapLayers;

	private HashSet<int> m_mapInLoadingFlagSet;

	public static BattleSceneTask Instance { get; private set; }

	protected ConfigDataBattleSceneInfo PreBattleSceneInfo { get; private set; }

	protected ConfigDataBattleSceneInfo PostBattleSceneInfo { get; private set; }

	private ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public int CurMapIndex => m_curMapIndex;

	public static void StartBattleSceneTask(int p1, Action p2 = null)
	{
		Instance = new BattleSceneTask(typeof(BattleSceneTask).Name)
		{
			m_pipeCtxDefault = 
			{
				m_updateViewAction = p2
			}
		};
		Instance.Start();
	}

	protected override void AnalyzeIntent(object p1)
	{
		BattleSceneInfo = Singleton<BattleManager>.Instance.mainBattle._0024ied();
		PreBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(BattleSceneInfo.PreBattleSceneId);
		PostBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(BattleSceneInfo.PostBattleSceneId);
		UpdateBattleMapInfo();
	}

	protected override bool OnStart(object p1, Action<bool> p2)
	{
		Singleton<ProjectUGameStateMachine>.Instance._0024Npb(ProjectUGameStateMachine.E_GAMESTATE.E_BATTLE);
		Register();
		return base.OnStart(p1, p2);
	}

	protected override void OnStop()
	{
		Singleton<BattleSceneEffectManager>.DestroyInstance();
		Singleton<BattleLineHandler>.DestroyInstance();
		Singleton<TimeScaleManager>.Instance.ClearOnBattleEnd();
		MonoSingleton<VirtualCameraShake>.DestroyInstance();
		PlayerContext.ClearBattleSceneInfo();
		m_treasureBoxMap.Clear();
		base.OnStop();
		Instance = null;
	}

	protected override void StartLoadStaticRes(MapSceneUpdatePipeLineCtxBase p1)
	{
		m_layerDescs = new LayerDesc[2];
		m_layerDescs[0].m_layerResPath = string.Format("Assets/GameProject/RuntimeAssets/Scenes/{0}{1}{2}.unity", BattleSceneInfo.BattleMapResPath, BattleSceneInfo.BattleMapId, "");
		m_layerDescs[0].m_layerName = $"BattleMap_{BattleSceneInfo.BattleMapId}";
		m_layerDescs[1].m_layerResPath = string.Format("Assets/GameProject/RuntimeAssets/Scenes/{0}{1}{2}.unity", BattleSceneInfo.BattleMapResPath, BattleSceneInfo.BattleMapId, "_Battle01");
		m_layerDescs[1].m_layerName = $"BattleMap_{BattleSceneInfo.BattleMapId}_Battle01";
		base.StartLoadStaticRes(p1);
	}

	protected override void OnLoadAllResCompleted(MapSceneUpdatePipeLineCtxBase p1)
	{
		if (State == TaskState.Stopped)
		{
			ClearAllContextAndRes();
			if (p1.m_updateViewAction != null)
			{
				p1.m_updateViewAction();
			}
			return;
		}
		if (IsMultiScene)
		{
			int count = BattleSceneInfo.Maps.Count;
			count *= 2;
			m_mapLayers = new SceneLayerBase[count];
			m_mapInLoadingFlagSet = new HashSet<int>();
			for (int i = 0; i < m_layerArray.Length; i++)
			{
				m_mapLayers[i] = m_layerArray[i];
			}
			for (int j = 0; j < count; j++)
			{
				if (!(m_mapLayers[j] == null))
				{
					int p2 = j / 2;
					SceneLayerLoadEndHandle(m_mapLayers[j] as UnitySceneLayer, p2);
				}
			}
			LoadSceneByIndex(m_curMapIndex + 1);
		}
		CollectSceneObject(MapType.E_MAIN);
		CollectSceneObject(MapType.E_BATTLE);
		CollectCombatOverridePositionComponent(MapType.E_BATTLE);
		ToggleScene(MapType.E_MAIN, p2: true);
		base.OnLoadAllResCompleted(p1);
	}

	protected override void InitLayerStateOnLoadAllResCompleted(MapSceneUpdatePipeLineCtxBase p1)
	{
		base.InitLayerStateOnLoadAllResCompleted(p1);
		if (m_layerArray.Length > 1)
		{
			m_combatBattleLayer = m_layerArray[1] as UnitySceneLayer;
			if (m_combatBattleLayer == null)
			{
				Debug.LogError("战斗场景地图加载失败");
			}
			else if (m_combatBattleLayer.State != SceneLayerBase.LayerState.InStack)
			{
				SceneManager.Instance.PushLayer(m_combatBattleLayer);
			}
		}
	}

	protected override void UpdateView(MapSceneUpdatePipeLineCtxBase p1)
	{
		base.UpdateView(p1);
		UpdateBattleWinConditionGrid();
		InitializeTreasureBox();
		InitializeLineRenderHandler();
	}

	protected override void InitializeVirtualCameraComponent()
	{
		base.InitializeVirtualCameraComponent();
		if (BattleSceneInfo != null)
		{
			MonoSingleton<BattleSceneCameraManager>.Instance.SwitchSceneMapCamera(BattleSceneInfo.CameraVisions.get_Item(0));
			MonoSingleton<BattleSceneCameraManager>.Instance.SetCameraLookAtPos(GetAttackBattleCampCameraDefaultPos(), p2: true);
		}
	}

	protected override void ClearAllContextAndRes()
	{
		if (IsMultiScene)
		{
			SceneLayerBase[] mapLayers = m_mapLayers;
			foreach (SceneLayerBase p in mapLayers)
			{
				SceneManager.Instance.FreeLayer(p);
			}
			m_layerArray = null;
		}
		UnRegister();
		base.ClearAllContextAndRes();
	}

	public void UpdateCombatSceneOffset(Vector3 p1, Vector3 p2, float p3)
	{
		foreach (GameObject item in m_mapObjectDic.get_Item(MapType.E_BATTLE))
		{
			item.transform.rotation = Quaternion.Euler(Vector3.zero);
			item.transform.position = new Vector3(p1.x, 0f, p1.z);
			item.transform.RotateAround(p2, Vector3.up, p3);
		}
	}

	public void ShowOrHideAllTreasureBox(bool p1)
	{
		foreach (KeyValuePair<int, BattleTreasureBoxView> item in m_treasureBoxMap)
		{
			if (p1)
			{
				item.Value.Show();
			}
			else
			{
				item.Value.Hide();
			}
		}
	}

	public void OpenTreasureBox(int p1)
	{
		if (m_treasureBoxMap.TryGetValue(p1, out var value))
		{
			value.Open();
		}
	}

	public void DestroyTreasureBox(int p1)
	{
		if (m_treasureBoxMap.TryGetValue(p1, out var value))
		{
			value.Hide();
			value.Destroy();
		}
	}

	public void ReviveAllTreasureBox()
	{
		foreach (KeyValuePair<int, BattleTreasureBoxView> item in m_treasureBoxMap)
		{
			item.Value.Revive();
		}
	}

	public void UpdateBattleWinConditionGrid()
	{
		if (Singleton<BattleManager>.HasInstance && Singleton<BattleManager>.Instance.mainBattle != null)
		{
			IBattleCompReferee battleCompReferee = Singleton<BattleManager>.Instance.mainBattle._0024WDd();
			if (battleCompReferee != null)
			{
				List<Grid2D> battleLoseConditionGrid = GetBattleLoseConditionGrid(battleCompReferee._0024rbd());
				List<Grid2D> battleLoseConditionGrid2 = GetBattleLoseConditionGrid(battleCompReferee._0024sbd());
				Singleton<BattleSceneGridManager>.Instance.ShowBattleAimRange(battleLoseConditionGrid, battleLoseConditionGrid2);
			}
		}
	}

	public CombatOverridePosition GetCombatOverridePosition()
	{
		return m_combatOverridePosition;
	}

	private void InitializeTreasureBox()
	{
		List<int> list = Singleton<BattleManager>.Instance.mainBattle._0024byA().ToList();
		if (list.Count == 0)
		{
			return;
		}
		foreach (int item in list)
		{
			ConfigDataBattleTreasureBoxInfo configDataBattleTreasureBoxInfo = ConfigDataLoader.Instance.GetConfigDataBattleTreasureBoxInfo(item);
			GameObject gameObject = Singleton<LoaderManager>.Instance.GetResource(configDataBattleTreasureBoxInfo.Model) as GameObject;
			if (gameObject == null)
			{
				continue;
			}
			GameObject gameObject2 = GameObjectInstanteUtil.Instantiate(gameObject, SceneEffectRoot.transform);
			if (!(gameObject2 == null))
			{
				gameObject2.transform.position = SceneUtility.GetPhysicsPosition(BattleMapInfo.GetPosFollowGrid(configDataBattleTreasureBoxInfo.PositionX, configDataBattleTreasureBoxInfo.PositionY));
				BattleTreasureBoxView component = gameObject2.GetComponent<BattleTreasureBoxView>();
				if (component != null)
				{
					component.Init();
					m_treasureBoxMap.Add(item, component);
				}
			}
		}
		ShowOrHideAllTreasureBox(p1: false);
	}

	private void InitializeLineRenderHandler()
	{
		GameObject resource = Singleton<LoaderManager>.Instance.GetResource<GameObject>("Assets/GameProject/RuntimeAssets/FX/CommonFX/CommonFX_ABS/BattleLineRenderFX/Prefab/BattleLine.prefab");
		Singleton<BattleLineHandler>.Instance.Init(resource);
	}

	private List<Grid2D> GetBattleLoseConditionGrid(List<ConfigDataBattleWinConditionInfo> p1)
	{
		List<Grid2D> grids = new List<Grid2D>();
		foreach (ConfigDataBattleWinConditionInfo item in p1)
		{
			if (item.WinConditionType == BattleWinConditionType.BattleWinConditionType_TeamActorReachZone || item.WinConditionType == BattleWinConditionType.BattleWinConditionType_ActorReachZone || item.WinConditionType == BattleWinConditionType.BattleWinConditionType_TeamActorAllInZone)
			{
				item.Param3.ForEach((GridPosition gridPosition) =>
				{
					grids.Add(new Grid2D(gridPosition.X, gridPosition.Y));
				});
			}
			else
			{
				if (item.WinConditionType != BattleWinConditionType.BattleWinConditionType_SceneActionCompleteTime || item.Param1 == 1)
				{
					continue;
				}
				foreach (int item2 in item.Param4)
				{
					ConfigDataBattleEventTriggerInfo configDataBattleEventTriggerInfo = ConfigDataLoader.Instance.GetConfigDataBattleEventTriggerInfo(item2);
					if (configDataBattleEventTriggerInfo == null)
					{
						Debug.LogError("BattleEventTriggerInfo，id不存在：" + item2);
					}
					else if (configDataBattleEventTriggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_ActorReachPosition && configDataBattleEventTriggerInfo.Param3 != null)
					{
						configDataBattleEventTriggerInfo.Param3.ForEach((GridPosition gridPosition) =>
						{
							grids.Add(new Grid2D(gridPosition.X, gridPosition.Y));
						});
					}
				}
			}
		}
		return grids;
	}

	protected override void PreloadSceneResource()
	{
		CollectBattleSceneActor(PreBattleSceneInfo);
		if (PreBattleSceneInfo == null)
		{
			CollectBattleSceneActor(BattleSceneInfo);
		}
		CollectRecommendFormationActor();
		CollectOtherResource();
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

	private void CollectBattleSceneActor(ConfigDataBattleSceneInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		foreach (BattleSceneActorSetupInfo charActorSetup in p1.CharActorSetups)
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(charActorSetup.CharacterId);
			if (configDataCharacterInfo != null)
			{
				LoaderCombatCharacter p2 = new LoaderCombatCharacter(charActorSetup.CharacterId, 0, configDataCharacterInfo.CharacterShowId);
				Singleton<LoaderManager>.Instance.AddLoader(p2);
			}
		}
	}

	private void CollectRecommendFormationActor()
	{
		if (Singleton<BattleManager>.Instance.isReportReplay)
		{
			return;
		}
		Dictionary<int, Grid2D> recommendFormationCharIds = m_playerContext.GetRecommendFormationCharIds(out var _);
		if (recommendFormationCharIds == null)
		{
			return;
		}
		List<int> list = new List<int>();
		int p2 = m_playerContext.GamePlayer._0024jld(BattleSceneInfo);
		IStaticActorPool staticActorPool = m_playerContext.GamePlayer._0024GND(BattleSceneInfo.AttackStaticActorPoolId, p2);
		if (staticActorPool != null)
		{
			foreach (IStaticActor item in staticActorPool._0024QQd())
			{
				list.Add(item._0024IJC());
			}
		}
		int num = Singleton<BattleManager>.Instance.mainBattle._0024ZYC();
		if (BattleStaticVar.isTeamUpMode)
		{
			num = Singleton<BattleManager>.Instance.mainBattle._0024iYC(BattleStaticVar.hostTeamControllerId).Count;
		}
		foreach (KeyValuePair<int, Grid2D> item2 in recommendFormationCharIds)
		{
			if (num <= 0)
			{
				break;
			}
			int key = item2.Key;
			if (list.Contains(key))
			{
				int weaponGrade = PlayerContext.GetWeaponGrade(key);
				int skinId = PlayerContext.GetSkinId(key);
				LoaderCombatCharacter p3 = new LoaderCombatCharacter(key, weaponGrade, skinId);
				Singleton<LoaderManager>.Instance.AddLoader(p3);
				num--;
			}
		}
	}

	private void CollectCombatOverridePositionComponent(MapType p1)
	{
		foreach (GameObject item in m_mapObjectDic.get_Item(p1))
		{
			CombatOverridePosition component = item.GetComponent<CombatOverridePosition>();
			if (component != null)
			{
				m_combatOverridePosition = component;
				break;
			}
		}
	}

	private void CollectOtherResource()
	{
		LoaderBase loaderBase = new LoaderBase(99999);
		Singleton<LoaderManager>.Instance.AddLoader(loaderBase);
		foreach (KeyValuePair<int, ConfigDataCharacterEffectInfo> item in ConfigDataLoader.Instance.GetAllConfigDataCharacterEffectInfo())
		{
			if (item.Value.IsPreload)
			{
				loaderBase.AddResourcePath(item.Value.ResPath);
			}
		}
		foreach (int battleTreasureBoxId in BattleSceneInfo.BattleTreasureBoxIds)
		{
			ConfigDataBattleTreasureBoxInfo configDataBattleTreasureBoxInfo = ConfigDataLoader.Instance.GetConfigDataBattleTreasureBoxInfo(battleTreasureBoxId);
			loaderBase.AddResourcePath(configDataBattleTreasureBoxInfo.Model);
		}
		loaderBase.AddResourcePath("Assets/GameProject/RuntimeAssets/Noise_ABS/Presets/Noise/ProjectUBattleCameraShake.asset");
		loaderBase.AddResourcePath("Assets/GameProject/RuntimeAssets/FX/CommonFX/GridFX_ABS/Prefab/SetupPrefab_Mine.prefab");
		loaderBase.AddResourcePath("Assets/GameProject/RuntimeAssets/FX/CommonFX/GridFX_ABS/Prefab/SetupArrowPrefab_Mine.prefab");
		loaderBase.AddResourcePath("Assets/GameProject/RuntimeAssets/FX/CommonFX/GridFX_ABS/Prefab/SetupPrefab_Enemy.prefab");
		loaderBase.AddResourcePath("Assets/GameProject/RuntimeAssets/FX/CommonFX/GridFX_ABS/Prefab/SetupArrowPrefab_Enemy.prefab");
		loaderBase.AddResourcePath("Assets/GameProject/RuntimeAssets/FX/CommonFX/GridFX_ABS/Prefab/Activable.prefab");
		loaderBase.AddResourcePath("Assets/GameProject/RuntimeAssets/FX/CommonFX/GridFX_ABS/Prefab/Active.prefab");
		loaderBase.AddResourcePath("Assets/GameProject/RuntimeAssets/FX/CommonFX/GridFX_ABS/Prefab/Attackable.prefab");
		loaderBase.AddResourcePath("Assets/GameProject/RuntimeAssets/FX/CommonFX/GridFX_ABS/Prefab/SkillDirRange.prefab");
		loaderBase.AddResourcePath("Assets/GameProject/RuntimeAssets/FX/CommonFX/GridFX_ABS/Prefab/SkillRangeOfRed.prefab");
		loaderBase.AddResourcePath("Assets/GameProject/RuntimeAssets/FX/CommonFX/GridFX_ABS/Prefab/SkillRangeOfBlue.prefab");
		loaderBase.AddResourcePath("Assets/GameProject/RuntimeAssets/FX/CommonFX/GridFX_ABS/Prefab/SkillRangeOfGreen.prefab");
		loaderBase.AddResourcePath("Assets/GameProject/RuntimeAssets/FX/CommonFX/GridFX_ABS/Prefab/SkillRangeOfdiamond2.prefab");
		loaderBase.AddResourcePath("Assets/GameProject/RuntimeAssets/FX/SkillFX_ABS/Hero1041/Prefab/PlayEFx_Hero1041_Caution.prefab");
		loaderBase.AddResourcePath("Assets/GameProject/RuntimeAssets/FX/CommonFX/GridFX_ABS/Prefab/SkillRangeOfdiamond.prefab");
		loaderBase.AddResourcePath("Assets/GameProject/RuntimeAssets/Scenes/CommonPrefab_ABS/CinemachineCameraPrefab.prefab");
		loaderBase.AddResourcePath("Assets/GameProject/RuntimeAssets/Scenes/CommonPrefab_ABS/FogOfWarPrefab.prefab");
		loaderBase.AddResourcePath("Assets/GameProject/RuntimeAssets/Materials_ABS/GridMaterial/GridMatPathOfGuidePath.mat");
		loaderBase.AddResourcePath("Assets/GameProject/RuntimeAssets/Materials_ABS/GridMaterial/GridMatPathOfNormalDecal.mat");
		loaderBase.AddResourcePath("Assets/GameProject/RuntimeAssets/Materials_ABS/GridMaterial/GridMatPathOfSelected.mat");
		loaderBase.AddResourcePath("Assets/GameProject/RuntimeAssets/Characters/Common_ABS/Material_Effect_Ice.mat");
		loaderBase.AddResourcePath("Assets/GameProject/RuntimeAssets/Characters/Common_ABS/Material_Effect_Fire.mat");
		loaderBase.AddResourcePath("Assets/GameProject/RuntimeAssets/Characters/Common_ABS/Material_Effect_Thunder.mat");
		loaderBase.AddResourcePath("Assets/GameProject/RuntimeAssets/Characters/Common_ABS/Material_Effect_Light.mat");
		loaderBase.AddResourcePath("Assets/GameProject/RuntimeAssets/Characters/Common_ABS/Material_Effect_Dark.mat");
		loaderBase.AddResourcePath("Assets/GameProject/RuntimeAssets/Characters/Common_ABS/Material_Effect_Dusk.mat");
		loaderBase.AddResourcePath("Assets/GameProject/RuntimeAssets/Characters/Common_ABS/Material_Effect_Aacred.mat");
		loaderBase.AddResourcePath("Assets/GameProject/RuntimeAssets/Characters/Common_ABS/Material_Effect_Demon.mat");
		loaderBase.AddResourcePath("Assets/GameProject/RuntimeAssets/Characters/Common_ABS/Material_Effect_Summon.mat");
		loaderBase.AddResourcePath("Assets/GameProject/RuntimeAssets/FX/CommonFX/CommonFX_ABS/BattleLineRenderFX/Prefab/BattleLine.prefab");
		loaderBase.AddResourcePath("Assets/GameProject/RuntimeAssets/FX/CommonFX/CommonFX_ABS/BattleLineRenderFX/Prefab/BattleLinePreview.prefab");
		loaderBase.AddResourcePath("Assets/GameProject/RuntimeAssets/Characters/Common_ABS/Material_Effect_Preview.mat");
		loaderBase.AddResourcePath("Assets/GameProject/RuntimeAssets/Characters/Common_ABS/3CSkillAnnounceDrama.prefab");
		ConfigDataCharacterEffectInfo configDataCharacterEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterEffectInfo(10000007);
		if (configDataCharacterEffectInfo != null)
		{
			loaderBase.AddResourcePath(configDataCharacterEffectInfo.ResPath);
		}
	}

	private void Register()
	{
		Singleton<EventManager>.Instance._0024wob(EventID.BattleManager_OnReplayingEnd, EventOnReplayingEnd);
	}

	private void UnRegister()
	{
		Singleton<EventManager>.Instance._0024Yob(EventID.BattleManager_OnReplayingEnd, EventOnReplayingEnd);
	}

	private void EventOnReplayingEnd()
	{
		if (IsMultiScene)
		{
			int num = Singleton<BattleManager>.Instance.mainBattle._0024nad();
			if (m_curMapIndex != num)
			{
				ChangeSceneByIndex(num, null, p3: true);
			}
		}
	}

	private void LoadSceneLayer(string p1, string p2, Action<SceneLayerBase> p3 = null)
	{
		SceneManager.Instance.CreateLayer(typeof(UnitySceneLayer), p1, p2, (SceneLayerBase sceneLayerBase) =>
		{
			if (sceneLayerBase == null)
			{
				Debug.LogError($"Load Layer fail task={ToString()} layer={p1}");
			}
			else
			{
				HandleResourceInLoading4Stop(sceneLayerBase);
				if (p3 != null)
				{
					p3(sceneLayerBase);
				}
			}
		});
	}

	private void UnloadSceneLayer(SceneLayerBase p1)
	{
		if (!(p1 == null))
		{
			SceneManager.Instance.FreeLayer(p1);
		}
	}

	private void UnloadSceneByIndex(int p1)
	{
	}

	private void LoadSceneByIndex(int p1, Action<int> p2 = null)
	{
		if (m_mapInLoadingFlagSet.Contains(p1))
		{
			return;
		}
		if (p1 < 0 || p1 >= BattleSceneInfo.Maps.Count)
		{
			if (p2 != null)
			{
				p2(-1);
			}
			return;
		}
		int p3 = BattleSceneInfo.Maps.get_Item(p1);
		int arrIndex = p1 * 2;
		if (m_mapLayers[arrIndex] != null)
		{
			if (p2 != null)
			{
				p2(-1);
			}
			return;
		}
		string empty = string.Empty;
		string empty2 = string.Empty;
		string empty3 = string.Empty;
		string empty4 = string.Empty;
		if (p1 == 0)
		{
			empty2 = string.Format("Assets/GameProject/RuntimeAssets/Scenes/{0}{1}{2}.unity", BattleSceneInfo.BattleMapResPath, BattleSceneInfo.BattleMapId, "");
			empty = $"BattleMap_{BattleSceneInfo.BattleMapId}";
			empty4 = string.Format("Assets/GameProject/RuntimeAssets/Scenes/{0}{1}{2}.unity", BattleSceneInfo.BattleMapResPath, BattleSceneInfo.BattleMapId, "_Battle01");
			empty3 = $"BattleMap_{BattleSceneInfo.BattleMapId}_Battle01";
		}
		else
		{
			ConfigDataBattleMapResInfo configDataBattleMapResInfo = ConfigDataLoader.Instance.GetConfigDataBattleMapResInfo(p3);
			empty2 = string.Format("Assets/GameProject/RuntimeAssets/Scenes/{0}{1}{2}.unity", configDataBattleMapResInfo.Res, configDataBattleMapResInfo.BattleMapId, "");
			empty = $"BattleMap_{configDataBattleMapResInfo.BattleMapId}";
			empty4 = string.Format("Assets/GameProject/RuntimeAssets/Scenes/{0}{1}{2}.unity", configDataBattleMapResInfo.Res, configDataBattleMapResInfo.BattleMapId, "_Battle01");
			empty3 = $"BattleMap_{configDataBattleMapResInfo.BattleMapId}_Battle01";
		}
		m_mapInLoadingFlagSet.Add(p1);
		LoadSceneLayer(empty, empty2, (SceneLayerBase p4) =>
		{
			LoadMultiSceneComplete(arrIndex, p4, p2);
		});
		LoadSceneLayer(empty3, empty4, (SceneLayerBase p4) =>
		{
			LoadMultiSceneComplete(arrIndex + 1, p4, p2);
		});
	}

	private bool SceneExitByIndex(int p1)
	{
		int num = p1 * 2;
		if (num >= m_mapLayers.Length)
		{
			return false;
		}
		if (m_mapLayers[num] == null || m_mapLayers[num + 1] == null)
		{
			return false;
		}
		return true;
	}

	private void LoadMultiSceneComplete(int p1, SceneLayerBase p2, Action<int> p3 = null)
	{
		int num = p1 / 2;
		SceneLayerLoadEndHandle(p2 as UnitySceneLayer, num);
		m_mapLayers[p1] = p2;
		ShowOrHideSceneLayer(p1: false, num);
		ToggleScene(m_currentScene, p2: true);
		if (SceneExitByIndex(num))
		{
			p3?.Invoke(num);
			if (m_mapInLoadingFlagSet.Contains(num))
			{
				m_mapInLoadingFlagSet.Remove(num);
			}
		}
	}

	private void SceneLayerLoadEndHandle(UnitySceneLayer p1, int p2)
	{
		if (p1 == null)
		{
			return;
		}
		foreach (GameObject unitySceneRootObj in p1.UnitySceneRootObjs)
		{
			QualityGameObject[] componentsInChildren = unitySceneRootObj.GetComponentsInChildren<QualityGameObject>(includeInactive: true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].mMapIndex = p2;
			}
		}
	}

	protected override void ResetBeforeChangeScene(bool p1 = false)
	{
		base.ResetBeforeChangeScene(p1);
		m_mapObjectDic.Clear();
		MonoSingleton<BattleSceneCameraManager>.Instance.Clear(p1: false);
		Singleton<BattleSceneGridManager>.Instance.Reset();
		if (!p1)
		{
			Singleton<BattleSceneEffectManager>.Instance.RemoveAllEffect();
		}
		for (int i = 0; i < SceneEclipses.Length; i++)
		{
			SceneEclipses[i] = null;
		}
		for (int num = m_mainBattleLayer.UnitySceneRootObjs.Count - 1; num >= 0; num--)
		{
			GameObject gameObject = m_mainBattleLayer.UnitySceneRootObjs.get_Item(num);
			if (!(gameObject == null))
			{
				switch (gameObject.name)
				{
				case "SceneActorRoot":
				case "SceneEffectRoot":
				case "SceneObjContainer":
					m_mainBattleLayer.UnitySceneRootObjs.Remove(gameObject);
					break;
				}
			}
		}
		if (MonoSingleton<VirtualCameraShake>.HasInstance())
		{
			MonoSingleton<VirtualCameraShake>.Instance.Reset();
		}
	}

	public override void ChangeSceneByIndex(int p1, Action p2 = null, bool p3 = false)
	{
		if (!IsMultiScene || m_curMapIndex == p1)
		{
			if (p2 != null)
			{
				p2();
			}
			return;
		}
		int num = p1 * 2;
		if (num < 0 || num >= m_mapLayers.Length)
		{
			if (p2 != null)
			{
				p2();
			}
		}
		else if (!SceneExitByIndex(p1))
		{
			Debug.Log($"scene layer is null, index = {p1}");
			LoadSceneByIndex(p1, (int p4) =>
			{
				ChangeSceneIfSceneExit(p4, p2, p3);
			});
		}
		else
		{
			ChangeSceneIfSceneExit(p1, p2, p3);
		}
	}

	private void ChangeSceneIfSceneExit(int p1, Action p2 = null, bool p3 = false)
	{
		int num = p1 * 2;
		int curMapIndex = m_curMapIndex;
		m_curMapIndex = p1;
		ResetBeforeChangeScene(p3);
		ShowOrHideSceneLayer(p1: false, curMapIndex);
		m_layerArray[0] = m_mapLayers[num];
		m_layerArray[1] = m_mapLayers[num + 1];
		ShowOrHideSceneLayer(p1: true, m_curMapIndex);
		int num2 = BattleSceneInfo.Maps.get_Item(p1);
		UpdateBattleMapInfo(num2);
		Singleton<BattleSceneManager>.Instance.UpdateBattleMapInfo(num2);
		m_mainBattleLayer = m_layerArray[0] as UnitySceneLayer;
		CollectSceneObject(MapType.E_MAIN);
		CollectSceneObject(MapType.E_BATTLE);
		CollectCombatOverridePositionComponent(MapType.E_BATTLE);
		ToggleScene(MapType.E_MAIN, p2: true);
		MonoSingleton<TimelineManager>.Instance.UpdateBetweenSceneChange();
		StartUpdateView(m_pipeCtxDefault);
		List<BattleSceneObjectInfo> list = null;
		list = ((num2 != 0) ? ConfigDataLoader.Instance.GetConfigDataBattleMapResInfo(num2).SceneObjectList : BattleSceneInfo.SceneObjectList);
		LoadSceneObjs(list);
		UpdateSceneObjState(list);
		LoadSceneByIndex(m_curMapIndex + 1, (int num3) =>
		{
			if (SceneEclipses[0] != null)
			{
				SceneEclipses[0].Refresh();
			}
		});
		UnloadSceneByIndex(curMapIndex);
		if (BattleSceneActorManager.Instance != null)
		{
			BattleSceneActorManager.Instance.AdjustAllActorPhysicsHeight();
			BattleSceneActorManager.Instance.RefreshSceneActorBufEffectAfterChangeScene();
		}
		p2?.Invoke();
	}

	private void UpdateBattleMapInfo(int p1 = 0)
	{
		int p2 = ((p1 == 0) ? BattleSceneInfo.BattleMapId : ConfigDataLoader.Instance.GetConfigDataBattleMapResInfo(p1).BattleMapId);
		BattleMapInfo = ConfigDataBattleMapLoader.Instance.GetConfigDataBattleMapInfo(p2);
	}

	private void ShowOrHideSceneLayer(bool p1, int p2 = -1)
	{
		if (p2 < 0)
		{
			SceneLayerBase[] mapLayers = m_mapLayers;
			for (int i = 0; i < mapLayers.Length; i++)
			{
				UnitySceneLayer unitySceneLayer = mapLayers[i] as UnitySceneLayer;
				if (unitySceneLayer == null)
				{
					continue;
				}
				foreach (GameObject unitySceneRootObj in unitySceneLayer.UnitySceneRootObjs)
				{
					unitySceneRootObj.SetActiveSafely(p1);
				}
			}
			return;
		}
		p2 *= 2;
		if (p2 >= m_mapLayers.Length)
		{
			return;
		}
		for (int j = p2; j < p2 + 2; j++)
		{
			UnitySceneLayer unitySceneLayer2 = m_mapLayers[j] as UnitySceneLayer;
			if (unitySceneLayer2 == null)
			{
				continue;
			}
			foreach (GameObject unitySceneRootObj2 in unitySceneLayer2.UnitySceneRootObjs)
			{
				unitySceneRootObj2.SetActiveSafely(p1);
			}
		}
	}

	private Grid2D GetAttackBattleCampCameraDefaultPos()
	{
		Grid2D result = (result = BattleSceneInfo.GetAttackBattleCampCameraDefaultPos());
		if (m_curMapIndex > 0)
		{
			int p = BattleSceneInfo.Maps.get_Item(m_curMapIndex);
			List<int> cameraDefaultPosition = ConfigDataLoader.Instance.GetConfigDataBattleMapResInfo(p).CameraDefaultPosition;
			if (cameraDefaultPosition.Count >= 2)
			{
				result = new Grid2D(cameraDefaultPosition.get_Item(0), cameraDefaultPosition.get_Item(1));
			}
		}
		return result;
	}
}
