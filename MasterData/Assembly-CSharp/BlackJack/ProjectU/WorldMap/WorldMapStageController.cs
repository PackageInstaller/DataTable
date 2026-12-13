using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Tick;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.WorldMap;

public class WorldMapStageController : PrefabControllerBase
{
	private bool m_isOut;

	private bool m_useSceneActor;

	private List<int> m_charcterSkinId = new List<int>();

	public const float m_desPosY = -4.260552f;

	public const float m_delayOuttime = 0.35f;

	private List<int> m_characterList = new List<int>();

	private Camera m_stageCamera;

	private int m_cameraDepth = 79;

	private bool m_changeCameraDepth;

	protected WorldMapTaskBase m_mapTaskBase;

	private List<WorldMapStageActorCharacterController> m_playerActorCtrl = new List<WorldMapStageActorCharacterController>();

	private WorldMapStageActorCharacterController m_kniteChrActorCtrl;

	private WorldStageCharacterEventController m_characterEventCtrl;

	private WorldMapStageMonsterActorController m_monsterActorCtrl;

	private WorldMapStageGroundController m_stageGroundCtrl;

	private WorldMapStageGroundController m_newStageGroundCtrl;

	private List<string> m_resList = new List<string>();

	private List<GameObject> m_threeTeamObj = new List<GameObject>();

	private List<GameObject> m_fourTeamObj = new List<GameObject>();

	private List<GameObject> m_fiveTeamObj = new List<GameObject>();

	private List<GameObject> m_twoTeamObj = new List<GameObject>();

	private Animator m_monsterAnimator;

	private NewCharacterManager m_newCharacterManager;

	[AutoBind("./WorldMapGround", AutoBindAttribute.InitState.NotInit, false)]
	public Animator m_stageAni;

	[AutoBind("./WorldMapGround/WorldMapStage3DPrefab/PlatformRoot", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_platform;

	[AutoBind("./WorldMapGround/WorldMapStage3DPrefab/PlatformRoot/Team5P", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_team5P;

	[AutoBind("./WorldMapGround/WorldMapStage3DPrefab/PlatformRoot/Team4P", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_team4P;

	[AutoBind("./WorldMapGround/WorldMapStage3DPrefab/PlatformRoot/Team3P", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_team3P;

	[AutoBind("./WorldMapGround/WorldMapStage3DPrefab/PlatformRoot/Team2P", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_team2P;

	[AutoBind("./WorldMapGround/WorldMapStage3DPrefab/PlatformRoot/Root_Knite/Root_Knite", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_kniteChrObj;

	[AutoBind("./WorldMapGround/WorldMapStage3DPrefab/Root_NPC/Root003/Bone002/Dummy_NPC/EventNPC", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dummyMonster;

	[AutoBind("./WorldMapGround/WorldMapStage3DPrefab/Root_NPC", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rootMonster;

	[AutoBind("./WorldMapGround/WorldMapStage3DPrefab/ArenaDummy/SceneRoot", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dummyArea;

	[AutoBind("./WorldMapGround/WorldMapStage3DPrefab/ArenaDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_areaRoot;

	[AutoBind("./WorldMapGround", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_mapGroundRoot;

	[AutoBind("./WorldMapGround/WorldMapStage3DPrefab", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_mapStage3DPrefab;

	[AutoBind("./WorldMapGround/WorldMapStage3DPrefab/Root_NPC/Root003/Bone002/Dummy_NPC/EventNPC/EFx/Efx", AutoBindAttribute.InitState.NotInit, false)]
	public ParticleSystem m_particel;

	protected ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public static WorldMapStageController CreateStageCtrl(WorldMapTaskBase _1, GameObject _1, int _1)
	{
		WorldMapStageController worldMapStageController = GameObjectUtility.AddControllerToGameObject<WorldMapStageController>(_1);
		worldMapStageController.Initialize(_1, _1);
		return worldMapStageController;
	}

	public void Initialize(WorldMapTaskBase _1, int _1)
	{
		m_mapTaskBase = _1;
		m_monsterAnimator = m_rootMonster.GetComponent<Animator>();
		m_stageCamera = gameObject.GetComponentInChildren<Camera>(includeInactive: true);
		m_newCharacterManager = new NewCharacterManager();
		m_newCharacterManager.Init(null, m_stageCamera);
		InitCharacterTeamObj();
		CreateGround(_1);
		ResumeCameraDepth();
		UpdateStageActors();
		SetActorAndGroundSpeed(false, false);
		SetMonsterCanAni();
	}

	public void UnInitialize()
	{
		DestoryMonsterActor();
		foreach (WorldMapStageActorCharacterController item in m_playerActorCtrl)
		{
			if (item.SceneActor() != null)
			{
				m_newCharacterManager.RemoveActor(item.SceneActor().CharacterId);
			}
			item.UnInitialize();
			Object.DestroyImmediate(item.gameObject);
		}
		m_playerActorCtrl.Clear();
	}

	public void UpdateStage(int _1)
	{
		CreateGround(_1);
		UpdateStageActors();
		ResumeCameraDepth();
	}

	public void SetPlayerStandState()
	{
		SetMonsterStartAni();
		SetPlayerState(StageActorState.Walk);
	}

	private void OnEnable()
	{
		SetPlayerState(StageActorState.Walk);
	}

	public void Tick()
	{
		if (m_stageCamera != null && m_changeCameraDepth)
		{
			m_stageCamera.depth = m_cameraDepth;
		}
		if (m_newCharacterManager != null)
		{
			m_newCharacterManager.Update();
		}
	}

	public void StageEventEnd()
	{
		DestoryMonsterActor();
		SetActorAndGroundSpeed(false, false);
		ShowInAni();
		m_mapTaskBase.ShowUIState(WorldUIShowState.WorldMapIn);
	}

	private void CreateGround(int _1)
	{
		if (_1 != 0)
		{
			if (m_stageGroundCtrl != null)
			{
				Object.DestroyImmediate(m_stageGroundCtrl.gameObject);
				m_stageGroundCtrl = null;
			}
			m_stageGroundCtrl = WorldMapStageGroundController.CreateGroundController(_1, m_dummyArea);
		}
	}

	public void UpdateStageActors()
	{
		UpdateCharacterList();
		CreateStageActors();
	}

	private void UpdateCharacterList()
	{
		m_characterList.Clear();
		WorldMapUtil.GetCharacterLst(ref m_characterList, ref m_charcterSkinId, ref m_useSceneActor);
	}

	public void CreateStageActors()
	{
		int count = m_characterList.FindAll((int num3) => num3 > 0).Count;
		List<GameObject> list = ((count <= 2) ? m_twoTeamObj : (count switch
		{
			3 => m_threeTeamObj, 
			4 => m_fourTeamObj, 
			_ => m_fiveTeamObj, 
		}));
		ClearPlayerActor();
		int num = 0;
		for (int num2 = 0; num2 < m_characterList.Count; num2++)
		{
			if (m_characterList.get_Item(num2) != 0)
			{
				if (num >= m_fiveTeamObj.Count)
				{
					break;
				}
				WorldMapStageActorCharacterController worldMapStageActorCharacterController = WorldMapStageActorCharacterController.CreateStageActor(m_characterList.get_Item(num2), list.get_Item(num).transform, m_mapTaskBase, m_charcterSkinId.get_Item(num2), m_useSceneActor);
				if ((bool)worldMapStageActorCharacterController)
				{
					m_newCharacterManager.AddActor(m_characterList.get_Item(num2), worldMapStageActorCharacterController.SceneActor());
					m_playerActorCtrl.Add(worldMapStageActorCharacterController);
					worldMapStageActorCharacterController.m_isFirst = num == 0;
				}
				num++;
			}
		}
		UpdateKinteActor();
		if (m_characterEventCtrl != null)
		{
			Object.DestroyImmediate(m_characterEventCtrl.gameObject);
		}
		m_characterEventCtrl = WorldStageCharacterEventController.CreatEventSign(list.get_Item(0).transform, WayPointEventFuncType.WayPointEventFuncType_Unknow);
		m_characterEventCtrl.SetActiveSafely(_1: false);
	}

	private void ClearPlayerActor()
	{
		if (m_playerActorCtrl.Count > 0)
		{
			for (int i = 0; i < m_playerActorCtrl.Count; i++)
			{
				WorldMapStageActorCharacterController worldMapStageActorCharacterController = m_playerActorCtrl.get_Item(i);
				if (worldMapStageActorCharacterController.SceneActor() != null)
				{
					m_newCharacterManager.RemoveActor(worldMapStageActorCharacterController.SceneActor().CharacterId);
				}
				worldMapStageActorCharacterController.UnInitialize();
				SceneActorUtility.DespawnTransform(worldMapStageActorCharacterController.transform);
				Object.DestroyImmediate(worldMapStageActorCharacterController);
			}
		}
		m_playerActorCtrl.Clear();
	}

	public void UpdateKinteActor()
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_Pet, _1: false))
		{
			return;
		}
		if ((bool)m_kniteChrActorCtrl)
		{
			Object.DestroyImmediate(m_kniteChrActorCtrl.gameObject);
			m_kniteChrActorCtrl = null;
		}
		if (WorldMapUtil.GetCurMapInfo() == null || WorldMapUtil.GetCurMapInfo().Type == WorldMapType.WorldMapType_StrangeMaze || WorldMapUtil.GetCurMapInfo().Type == WorldMapType.WorldMapType_XianJian)
		{
			return;
		}
		int num = m_playerContext.GamePlayer._0024JID();
		ConfigDataPetInfo configDataPetInfo = ConfigDataLoader.Instance.GetConfigDataPetInfo(num);
		if (num > 0 && configDataPetInfo != null && !string.IsNullOrEmpty(configDataPetInfo.Mode))
		{
			Transform transform = m_kniteChrObj.transform;
			if (!string.IsNullOrEmpty(configDataPetInfo.ModelStagePosPoint) && (bool)GameObjectUtility.FindChildGameObject(m_platform.gameObject, configDataPetInfo.ModelStagePosPoint))
			{
				transform = GameObjectUtility.FindChildGameObject(m_platform.gameObject, configDataPetInfo.ModelStagePosPoint).transform;
			}
			m_kniteChrActorCtrl = WorldMapStageActorCharacterController.CreatePetActor(configDataPetInfo, transform, m_mapTaskBase);
			if (m_kniteChrActorCtrl != null)
			{
				m_kniteChrActorCtrl.SetWalkAnim();
			}
		}
	}

	public void ChangeIndexActor(int _1, int _1)
	{
		if (_1 >= m_characterList.Count)
		{
			Debug.LogError("in  ChangeIndexActor, slotIndex is too big");
			return;
		}
		m_characterList.set_Item(_1, _1);
		CreateStageActors();
		SetPlayerStandState();
	}

	private void InitCharacterTeamObj()
	{
		if (m_twoTeamObj.Count == 0)
		{
			InitTeamObj(m_twoTeamObj, m_team2P);
		}
		if (m_threeTeamObj.Count == 0)
		{
			InitTeamObj(m_threeTeamObj, m_team3P);
		}
		if (m_fourTeamObj.Count == 0)
		{
			InitTeamObj(m_fourTeamObj, m_team4P);
		}
		if (m_fiveTeamObj.Count == 0)
		{
			InitTeamObj(m_fiveTeamObj, m_team5P);
		}
	}

	private void InitTeamObj(List<GameObject> _1, GameObject _1)
	{
		int childCount = _1.transform.childCount;
		for (int i = 0; i < childCount; i++)
		{
			GameObject item = _1.transform.GetChild(i).gameObject.transform.Find("Root_Character/Root_Character").gameObject;
			_1.Add(item);
		}
	}

	public void ShowCharacterSign(WayPointEventFuncType _1)
	{
		if (m_characterEventCtrl != null)
		{
			m_characterEventCtrl.SetActive(_1 != WayPointEventFuncType.WayPointEventFuncType_Unknow);
			m_characterEventCtrl.Initialize(_1);
			Singleton<TimerManager>.Instance.Start(3f, () =>
			{
				m_characterEventCtrl.SetActiveSafely(_1: false);
			});
		}
	}

	public void ClearStageActor()
	{
		foreach (WorldMapStageActorCharacterController item in m_playerActorCtrl)
		{
			Object.Destroy(item.gameObject);
		}
		m_playerActorCtrl.Clear();
		if ((bool)m_kniteChrActorCtrl)
		{
			Object.Destroy(m_kniteChrActorCtrl.gameObject);
		}
		m_kniteChrActorCtrl = null;
	}

	private void DestoryMonsterActor()
	{
		if (m_monsterActorCtrl != null)
		{
			if (m_monsterActorCtrl.SceneActor() != null)
			{
				m_newCharacterManager.RemoveActor(m_monsterActorCtrl.SceneActor().CharacterId);
			}
			m_monsterActorCtrl.UnInitialize();
			SceneActorUtility.DespawnTransform(m_monsterActorCtrl.transform);
			Object.DestroyImmediate(m_monsterActorCtrl);
		}
		m_monsterActorCtrl = null;
	}

	private bool IsNeedLoadRes(int _1, ref List<string> _1)
	{
		bool result = false;
		ConfigDataWayPointInfo configDataWayPointInfo = ConfigDataLoader.Instance.GetConfigDataWayPointInfo(_1);
		if (m_stageGroundCtrl != null && configDataWayPointInfo.StageId != m_stageGroundCtrl.WorldMapStageInfo.ID)
		{
			result = true;
			ConfigDataWorldMapStageInfo configDataWorldMapStageInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapStageInfo(configDataWayPointInfo.StageId);
			if (configDataWorldMapStageInfo != null && !string.IsNullOrEmpty(configDataWorldMapStageInfo.GroundRes))
			{
				_1.Add(configDataWorldMapStageInfo.GroundRes);
			}
		}
		return result;
	}

	private void CheckCReateNewGround(int _1)
	{
		if (!(m_stageGroundCtrl == null) && ConfigDataLoader.Instance.GetConfigDataWayPointInfo(_1).StageId != m_stageGroundCtrl.WorldMapStageInfo.ID)
		{
			m_newStageGroundCtrl = WorldMapStageGroundController.CreateGroundController(_1, m_dummyArea);
			m_stageGroundCtrl.SetShowAniAndAlpha(true, false);
			m_newStageGroundCtrl.SetShowAniAndAlpha(true, true);
			m_newStageGroundCtrl.SetMatAlpha(0f, 0f, 1f);
		}
	}

	public void OnPlayerState_Move(int _1)
	{
		SetPlayerState(StageActorState.Run);
		m_resList.Clear();
		if (IsNeedLoadRes(_1, ref m_resList))
		{
			m_mapTaskBase.LoadResAndUpdate(m_resList, () =>
			{
				CheckCReateNewGround(_1);
			});
		}
		else
		{
			DestoryMonsterActor();
		}
	}

	public void OnPlayerState_ArrivedEnd(int _1)
	{
		if (m_newStageGroundCtrl != null)
		{
			m_newStageGroundCtrl.SetMatAlpha(1f, 1f, 1f);
			Object.Destroy(m_stageGroundCtrl.gameObject);
			m_stageGroundCtrl = m_newStageGroundCtrl;
			m_newStageGroundCtrl = null;
		}
		if (m_stageGroundCtrl != null)
		{
			m_stageGroundCtrl.SetShowAniAndAlpha(false, true);
		}
	}

	public void OnMonsterShow_StateEnter(int _1)
	{
		CreateMonsterActor(_1);
		int happeningEventIdOnWayPoint = WorldMapUtil.GetHappeningEventIdOnWayPoint(_1);
		ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(happeningEventIdOnWayPoint);
		if (m_monsterActorCtrl != null)
		{
			SetPlayerState(StageActorState.Run);
			if (configDataWayPointEventInfo != null && configDataWayPointEventInfo.FuncType == WayPointEventFuncType.WayPointEventFuncType_Monster && (bool)m_particel)
			{
				m_particel.Play();
			}
		}
		SetMonsterCanAni();
	}

	public void OnGroundOut_OnEnterState(int _1)
	{
		if (WorldMapUtil.GetHappeningEventIdOnWayPoint(_1) > 0)
		{
			SetMonsterCanAni(_1: false);
			Singleton<TimerManager>.Instance.Start(0.35f, ShowOutAni);
			m_mapTaskBase.ShowUIState(WorldUIShowState.WorldMapOut, null, _1: false);
		}
	}

	public void SetPlayerState(StageActorState _1, int _1 = 0)
	{
		bool flag = false;
		if (_1 != 0)
		{
			ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(_1);
			if (configDataWayPointEventInfo != null)
			{
				flag = configDataWayPointEventInfo.CombatIdle;
			}
		}
		foreach (WorldMapStageActorCharacterController item in m_playerActorCtrl)
		{
			SetCharacterAni(item, _1, flag);
		}
		if ((bool)m_kniteChrActorCtrl)
		{
			SetCharacterAni(m_kniteChrActorCtrl, _1, flag);
		}
		switch (_1)
		{
		case StageActorState.Walk:
			SetActorAndGroundSpeed(false, false);
			break;
		case StageActorState.Run:
			SetActorAndGroundSpeed(true, false);
			break;
		case StageActorState.Idle:
			SetActorAndGroundSpeed(true, true);
			break;
		}
	}

	private void SetCharacterAni(WorldMapStageActorCharacterController _1, StageActorState _1, bool _1)
	{
		switch (_1)
		{
		case StageActorState.Idle:
			_1.SetCombatIdleAnim(_1);
			break;
		case StageActorState.Walk:
			_1.SetWalkAnim();
			break;
		case StageActorState.Run:
			_1.SetRunAnim();
			break;
		}
	}

	public void SetActorAndGroundSpeed(bool _1, bool _1 = false)
	{
		if (m_stageGroundCtrl != null)
		{
			m_stageGroundCtrl.SetGroundSpeed(_1, _1);
		}
		if ((bool)m_newStageGroundCtrl)
		{
			m_newStageGroundCtrl.SetGroundSpeed(_1, _1);
		}
	}

	public void SetCameraDepth(int _1)
	{
		if (m_stageCamera != null)
		{
			m_stageCamera.depth = _1;
		}
		m_cameraDepth = _1;
		m_changeCameraDepth = true;
	}

	public void ResumeCameraDepth()
	{
		if (m_stageCamera != null)
		{
			m_stageCamera.depth = 79f;
		}
		m_cameraDepth = 79;
		m_changeCameraDepth = false;
	}

	public void SetCameraEnable(bool _1)
	{
		if (m_stageCamera != null)
		{
			m_stageCamera.enabled = _1;
		}
		m_changeCameraDepth = false;
	}

	public void InitStartPos()
	{
		m_mapStage3DPrefab.transform.position = new Vector3(m_areaRoot.transform.position.x, -4.260552f, 0f);
	}

	public void InitPos()
	{
		m_mapStage3DPrefab.transform.position = new Vector3(m_areaRoot.transform.position.x, 0f, 0f);
	}

	public void ShowOutAni()
	{
		m_stageAni.Play("GroundOut");
	}

	public void ShowInAni()
	{
		m_stageAni.Play("GroundIn");
	}

	public void CreateMonsterActor(int _1)
	{
		DestoryMonsterActor();
		int happeningEventIdOnWayPoint = WorldMapUtil.GetHappeningEventIdOnWayPoint(_1);
		if (happeningEventIdOnWayPoint >= 0)
		{
			ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(happeningEventIdOnWayPoint);
			m_monsterActorCtrl = WorldMapStageMonsterActorController.CreateStageActor(configDataWayPointEventInfo, m_dummyMonster.transform);
		}
		if ((bool)m_monsterActorCtrl)
		{
			NormalSceneActor normalSceneActor = m_monsterActorCtrl.SceneActor();
			if (normalSceneActor != null)
			{
				m_newCharacterManager.AddActor(normalSceneActor.CharacterId, normalSceneActor);
			}
			SetMonsterGoAni();
		}
	}

	public void MonsterPlayOpenAni()
	{
		if ((bool)m_monsterActorCtrl)
		{
			m_monsterActorCtrl.PlayOpenAni();
		}
		AudioPlayUtility.PlaySoundIndependently("UI_TreasureChest_Open");
	}

	private void SetMonsterGoAni()
	{
		if ((bool)m_monsterAnimator && m_monsterAnimator.gameObject.activeInHierarchy)
		{
			m_monsterAnimator.Play("RootNPC_Go");
		}
	}

	private void SetMonsterCanAni(bool _1 = true)
	{
		if ((bool)m_monsterAnimator && m_monsterAnimator.gameObject.activeInHierarchy)
		{
			m_monsterAnimator.speed = (_1 ? 1 : 0);
		}
	}

	private void SetMonsterStartAni()
	{
		if ((bool)m_monsterAnimator && m_monsterAnimator.gameObject.activeInHierarchy)
		{
			m_monsterAnimator.Play("RootNPC_Start");
		}
	}
}
