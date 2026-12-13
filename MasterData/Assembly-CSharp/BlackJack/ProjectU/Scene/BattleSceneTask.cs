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

public class BattleSceneTask(string _1) : MapSceneBase(_1)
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

	public static void StartBattleSceneTask(int _1, Action _1 = null)
	{
		Instance = new BattleSceneTask(typeof(BattleSceneTask).Name)
		{
			m_pipeCtxDefault = 
			{
				m_updateViewAction = _1
			}
		};
		Instance.Start();
	}

	protected override void AnalyzeIntent(object _1)
	{
		BattleSceneInfo = Singleton<BattleManager>.Instance.mainBattle._0024eYC();
		PreBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(BattleSceneInfo.PreBattleSceneId);
		PostBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(BattleSceneInfo.PostBattleSceneId);
		UpdateBattleMapInfo();
	}

	protected override bool OnStart(object _1, Action<bool> _1)
	{
		Singleton<ProjectUGameStateMachine>.Instance._0024COb(ProjectUGameStateMachine.E_GAMESTATE.E_BATTLE);
		Register();
		return base.OnStart(_1, _1);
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

	protected override void StartLoadStaticRes(MapSceneUpdatePipeLineCtxBase _1)
	{
		m_layerDescs = new LayerDesc[2];
		m_layerDescs[0].m_layerResPath = string.Format("Assets/GameProject/RuntimeAssets/Scenes/{0}{1}{2}.unity", BattleSceneInfo.BattleMapResPath, BattleSceneInfo.BattleMapId, "");
		m_layerDescs[0].m_layerName = $"BattleMap_{BattleSceneInfo.BattleMapId}";
		m_layerDescs[1].m_layerResPath = string.Format("Assets/GameProject/RuntimeAssets/Scenes/{0}{1}{2}.unity", BattleSceneInfo.BattleMapResPath, BattleSceneInfo.BattleMapId, "_Battle01");
		m_layerDescs[1].m_layerName = $"BattleMap_{BattleSceneInfo.BattleMapId}_Battle01";
		base.StartLoadStaticRes(_1);
	}

	protected override void OnLoadAllResCompleted(MapSceneUpdatePipeLineCtxBase _1)
	{
		if (State == TaskState.Stopped)
		{
			ClearAllContextAndRes();
			if (_1.m_updateViewAction != null)
			{
				_1.m_updateViewAction();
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
					int num = j / 2;
					SceneLayerLoadEndHandle(m_mapLayers[j] as UnitySceneLayer, num);
				}
			}
			LoadSceneByIndex(m_curMapIndex + 1);
		}
		CollectSceneObject(MapType.E_MAIN);
		CollectSceneObject(MapType.E_BATTLE);
		CollectCombatOverridePositionComponent(MapType.E_BATTLE);
		ToggleScene(MapType.E_MAIN, _1: true);
		base.OnLoadAllResCompleted(_1);
	}

	protected override void InitLayerStateOnLoadAllResCompleted(MapSceneUpdatePipeLineCtxBase _1)
	{
		base.InitLayerStateOnLoadAllResCompleted(_1);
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

	protected override void UpdateView(MapSceneUpdatePipeLineCtxBase _1)
	{
		base.UpdateView(_1);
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
			MonoSingleton<BattleSceneCameraManager>.Instance.SetCameraLookAtPos(GetAttackBattleCampCameraDefaultPos(), true);
		}
	}

	protected override void ClearAllContextAndRes()
	{
		if (IsMultiScene)
		{
			SceneLayerBase[] mapLayers = m_mapLayers;
			foreach (SceneLayerBase sceneLayerBase in mapLayers)
			{
				SceneManager.Instance.FreeLayer(sceneLayerBase);
			}
			m_layerArray = null;
		}
		UnRegister();
		base.ClearAllContextAndRes();
	}

	public void UpdateCombatSceneOffset(Vector3 _1, Vector3 _1, float _1)
	{
		foreach (GameObject item in m_mapObjectDic.get_Item(MapType.E_BATTLE))
		{
			item.transform.rotation = Quaternion.Euler(Vector3.zero);
			item.transform.position = new Vector3(_1.x, 0f, _1.z);
			item.transform.RotateAround(_1, Vector3.up, _1);
		}
	}

	public void ShowOrHideAllTreasureBox(bool _1)
	{
		foreach (KeyValuePair<int, BattleTreasureBoxView> item in m_treasureBoxMap)
		{
			if (_1)
			{
				item.Value.Show();
			}
			else
			{
				item.Value.Hide();
			}
		}
	}

	public void OpenTreasureBox(int _1)
	{
		if (m_treasureBoxMap.TryGetValue(_1, out var value))
		{
			value.Open();
		}
	}

	public void DestroyTreasureBox(int _1)
	{
		if (m_treasureBoxMap.TryGetValue(_1, out var value))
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
			IBattleCompReferee battleCompReferee = Singleton<BattleManager>.Instance.mainBattle._0024SyC();
			if (battleCompReferee != null)
			{
				List<Grid2D> battleLoseConditionGrid = GetBattleLoseConditionGrid(battleCompReferee._0024oVC());
				List<Grid2D> battleLoseConditionGrid2 = GetBattleLoseConditionGrid(battleCompReferee._0024pVC());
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
		List<int> list = Singleton<BattleManager>.Instance.mainBattle._0024FXA().ToList();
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
		ShowOrHideAllTreasureBox(_1: false);
	}

	private void InitializeLineRenderHandler()
	{
		GameObject resource = Singleton<LoaderManager>.Instance.GetResource<GameObject>("Assets/GameProject/RuntimeAssets/FX/CommonFX/CommonFX_ABS/BattleLineRenderFX/Prefab/BattleLine.prefab");
		Singleton<BattleLineHandler>.Instance.Init(resource);
	}

	private List<Grid2D> GetBattleLoseConditionGrid(List<ConfigDataBattleWinConditionInfo> _1)
	{
		List<Grid2D> grids = new List<Grid2D>();
		foreach (ConfigDataBattleWinConditionInfo item in _1)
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
		}, _1: true);
	}

	private void CollectBattleSceneActor(ConfigDataBattleSceneInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		foreach (BattleSceneActorSetupInfo charActorSetup in _1.CharActorSetups)
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(charActorSetup.CharacterId);
			if (configDataCharacterInfo != null)
			{
				LoaderCombatCharacter loaderCombatCharacter = new LoaderCombatCharacter(charActorSetup.CharacterId, 0, configDataCharacterInfo.CharacterShowId);
				Singleton<LoaderManager>.Instance.AddLoader(loaderCombatCharacter);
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
		int num = m_playerContext.GamePlayer._0024EFd(BattleSceneInfo);
		IStaticActorPool staticActorPool = m_playerContext.GamePlayer._0024OhD(BattleSceneInfo.AttackStaticActorPoolId, num);
		if (staticActorPool != null)
		{
			foreach (IStaticActor item in staticActorPool._0024Lld())
			{
				list.Add(item._0024QeC());
			}
		}
		int num2 = Singleton<BattleManager>.Instance.mainBattle._0024WtC();
		if (BattleStaticVar.isTeamUpMode)
		{
			num2 = Singleton<BattleManager>.Instance.mainBattle._0024ftC(BattleStaticVar.hostTeamControllerId).Count;
		}
		foreach (KeyValuePair<int, Grid2D> item2 in recommendFormationCharIds)
		{
			if (num2 <= 0)
			{
				break;
			}
			int key = item2.Key;
			if (list.Contains(key))
			{
				int weaponGrade = PlayerContext.GetWeaponGrade(key);
				int skinId = PlayerContext.GetSkinId(key);
				LoaderCombatCharacter loaderCombatCharacter = new LoaderCombatCharacter(key, weaponGrade, skinId);
				Singleton<LoaderManager>.Instance.AddLoader(loaderCombatCharacter);
				num2--;
			}
		}
	}

	private void CollectCombatOverridePositionComponent(MapType _1)
	{
		foreach (GameObject item in m_mapObjectDic.get_Item(_1))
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
		loaderBase.AddResourcePath("Assets/GameProject/RuntimeAssets/Characters/Common_ABS/3CSkillAnnounceDrama.prefab");
		ConfigDataCharacterEffectInfo configDataCharacterEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterEffectInfo(10000007);
		if (configDataCharacterEffectInfo != null)
		{
			loaderBase.AddResourcePath(configDataCharacterEffectInfo.ResPath);
		}
	}

	private void Register()
	{
		Singleton<EventManager>.Instance._0024MNb(EventID.BattleManager_OnReplayingEnd, EventOnReplayingEnd);
	}

	private void UnRegister()
	{
		Singleton<EventManager>.Instance._0024pNb(EventID.BattleManager_OnReplayingEnd, EventOnReplayingEnd);
	}

	private void EventOnReplayingEnd()
	{
		if (IsMultiScene)
		{
			int num = Singleton<BattleManager>.Instance.mainBattle._0024kUC();
			if (m_curMapIndex != num)
			{
				ChangeSceneByIndex(num, null, _1: true);
			}
		}
	}

	private void LoadSceneLayer(string _1, string _1, Action<SceneLayerBase> _1 = null)
	{
		SceneManager.Instance.CreateLayer(typeof(UnitySceneLayer), _1, _1, (SceneLayerBase sceneLayerBase) =>
		{
			if (sceneLayerBase == null)
			{
				Debug.LogError($"Load Layer fail task={ToString()} layer={_1}");
			}
			else
			{
				HandleResourceInLoading4Stop(sceneLayerBase);
				if (_1 != null)
				{
					_1(sceneLayerBase);
				}
			}
		});
	}

	private void UnloadSceneLayer(SceneLayerBase _1)
	{
		if (!(_1 == null))
		{
			SceneManager.Instance.FreeLayer(_1);
		}
	}

	private void UnloadSceneByIndex(int _1)
	{
	}

	private void LoadSceneByIndex(int _1, Action<int> _1 = null)
	{
		if (m_mapInLoadingFlagSet.Contains(_1))
		{
			return;
		}
		if (_1 < 0 || _1 >= BattleSceneInfo.Maps.Count)
		{
			if (_1 != null)
			{
				_1(-1);
			}
			return;
		}
		int num = BattleSceneInfo.Maps.get_Item(_1);
		int arrIndex = _1 * 2;
		if (m_mapLayers[arrIndex] != null)
		{
			if (_1 != null)
			{
				_1(-1);
			}
			return;
		}
		string empty = string.Empty;
		string empty2 = string.Empty;
		string empty3 = string.Empty;
		string empty4 = string.Empty;
		if (_1 == 0)
		{
			empty2 = string.Format("Assets/GameProject/RuntimeAssets/Scenes/{0}{1}{2}.unity", BattleSceneInfo.BattleMapResPath, BattleSceneInfo.BattleMapId, "");
			empty = $"BattleMap_{BattleSceneInfo.BattleMapId}";
			empty4 = string.Format("Assets/GameProject/RuntimeAssets/Scenes/{0}{1}{2}.unity", BattleSceneInfo.BattleMapResPath, BattleSceneInfo.BattleMapId, "_Battle01");
			empty3 = $"BattleMap_{BattleSceneInfo.BattleMapId}_Battle01";
		}
		else
		{
			ConfigDataBattleMapResInfo configDataBattleMapResInfo = ConfigDataLoader.Instance.GetConfigDataBattleMapResInfo(num);
			empty2 = string.Format("Assets/GameProject/RuntimeAssets/Scenes/{0}{1}{2}.unity", configDataBattleMapResInfo.Res, configDataBattleMapResInfo.BattleMapId, "");
			empty = $"BattleMap_{configDataBattleMapResInfo.BattleMapId}";
			empty4 = string.Format("Assets/GameProject/RuntimeAssets/Scenes/{0}{1}{2}.unity", configDataBattleMapResInfo.Res, configDataBattleMapResInfo.BattleMapId, "_Battle01");
			empty3 = $"BattleMap_{configDataBattleMapResInfo.BattleMapId}_Battle01";
		}
		m_mapInLoadingFlagSet.Add(_1);
		LoadSceneLayer(empty, empty2, (SceneLayerBase sceneLayerBase) =>
		{
			LoadMultiSceneComplete(arrIndex, sceneLayerBase, _1);
		});
		LoadSceneLayer(empty3, empty4, (SceneLayerBase sceneLayerBase) =>
		{
			LoadMultiSceneComplete(arrIndex + 1, sceneLayerBase, _1);
		});
	}

	private bool SceneExitByIndex(int _1)
	{
		int num = _1 * 2;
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

	private void LoadMultiSceneComplete(int _1, SceneLayerBase _1, Action<int> _1 = null)
	{
		int num = _1 / 2;
		SceneLayerLoadEndHandle(_1 as UnitySceneLayer, num);
		m_mapLayers[_1] = _1;
		ShowOrHideSceneLayer(_1: false, num);
		ToggleScene(m_currentScene, _1: true);
		if (SceneExitByIndex(num))
		{
			_1?.Invoke(num);
			if (m_mapInLoadingFlagSet.Contains(num))
			{
				m_mapInLoadingFlagSet.Remove(num);
			}
		}
	}

	private void SceneLayerLoadEndHandle(UnitySceneLayer _1, int _1)
	{
		if (_1 == null)
		{
			return;
		}
		foreach (GameObject unitySceneRootObj in _1.UnitySceneRootObjs)
		{
			QualityGameObject[] componentsInChildren = unitySceneRootObj.GetComponentsInChildren<QualityGameObject>(includeInactive: true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].mMapIndex = _1;
			}
		}
	}

	protected override void ResetBeforeChangeScene(bool _1 = false)
	{
		base.ResetBeforeChangeScene(_1);
		m_mapObjectDic.Clear();
		MonoSingleton<BattleSceneCameraManager>.Instance.Clear(_1: false);
		Singleton<BattleSceneGridManager>.Instance.Reset();
		if (!_1)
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

	public override void ChangeSceneByIndex(int _1, Action _1 = null, bool _1 = false)
	{
		if (!IsMultiScene || m_curMapIndex == _1)
		{
			if (_1 != null)
			{
				_1();
			}
			return;
		}
		int num = _1 * 2;
		if (num < 0 || num >= m_mapLayers.Length)
		{
			if (_1 != null)
			{
				_1();
			}
		}
		else if (!SceneExitByIndex(_1))
		{
			Debug.Log($"scene layer is null, index = {_1}");
			LoadSceneByIndex(_1, (int num2) =>
			{
				ChangeSceneIfSceneExit(num2, _1, _1);
			});
		}
		else
		{
			ChangeSceneIfSceneExit(_1, _1, _1);
		}
	}

	private void ChangeSceneIfSceneExit(int _1, Action _1 = null, bool _1 = false)
	{
		int num = _1 * 2;
		int curMapIndex = m_curMapIndex;
		m_curMapIndex = _1;
		ResetBeforeChangeScene(_1);
		ShowOrHideSceneLayer(_1: false, curMapIndex);
		m_layerArray[0] = m_mapLayers[num];
		m_layerArray[1] = m_mapLayers[num + 1];
		ShowOrHideSceneLayer(_1: true, m_curMapIndex);
		int num2 = BattleSceneInfo.Maps.get_Item(_1);
		UpdateBattleMapInfo(num2);
		Singleton<BattleSceneManager>.Instance.UpdateBattleMapInfo(num2);
		m_mainBattleLayer = m_layerArray[0] as UnitySceneLayer;
		CollectSceneObject(MapType.E_MAIN);
		CollectSceneObject(MapType.E_BATTLE);
		CollectCombatOverridePositionComponent(MapType.E_BATTLE);
		ToggleScene(MapType.E_MAIN, _1: true);
		MonoSingleton<TimelineManager>.Instance.UpdateBetweenSceneChange();
		StartUpdateView(m_pipeCtxDefault);
		List<BattleSceneObjectInfo> list = null;
		list = ((num2 != 0) ? ConfigDataLoader.Instance.GetConfigDataBattleMapResInfo(num2).SceneObjectList : BattleSceneInfo.SceneObjectList);
		LoadSceneObjs(list);
		UpdateSceneObjState(list);
		LoadSceneByIndex(m_curMapIndex + 1, delegate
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
		_1?.Invoke();
	}

	private void UpdateBattleMapInfo(int _1 = 0)
	{
		int num = ((_1 == 0) ? BattleSceneInfo.BattleMapId : ConfigDataLoader.Instance.GetConfigDataBattleMapResInfo(_1).BattleMapId);
		BattleMapInfo = ConfigDataBattleMapLoader.Instance.GetConfigDataBattleMapInfo(num);
	}

	private void ShowOrHideSceneLayer(bool _1, int _1 = -1)
	{
		if (_1 < 0)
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
					unitySceneRootObj.SetActiveSafely(_1);
				}
			}
			return;
		}
		_1 *= 2;
		if (_1 >= m_mapLayers.Length)
		{
			return;
		}
		for (int j = _1; j < _1 + 2; j++)
		{
			UnitySceneLayer unitySceneLayer2 = m_mapLayers[j] as UnitySceneLayer;
			if (unitySceneLayer2 == null)
			{
				continue;
			}
			foreach (GameObject unitySceneRootObj2 in unitySceneLayer2.UnitySceneRootObjs)
			{
				unitySceneRootObj2.SetActiveSafely(_1);
			}
		}
	}

	private Grid2D GetAttackBattleCampCameraDefaultPos()
	{
		Grid2D result = (result = BattleSceneInfo.GetAttackBattleCampCameraDefaultPos());
		if (m_curMapIndex > 0)
		{
			int num = BattleSceneInfo.Maps.get_Item(m_curMapIndex);
			List<int> cameraDefaultPosition = ConfigDataLoader.Instance.GetConfigDataBattleMapResInfo(num).CameraDefaultPosition;
			if (cameraDefaultPosition.Count >= 2)
			{
				result = new Grid2D(cameraDefaultPosition.get_Item(0), cameraDefaultPosition.get_Item(1));
			}
		}
		return result;
	}
}
