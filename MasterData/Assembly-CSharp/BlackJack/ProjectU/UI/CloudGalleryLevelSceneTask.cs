using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BlackJack.ProjectU.UI;

public class CloudGalleryLevelSceneTask : MapSceneTaskBase, ICaveRaidScene
{
	public float m_moveSeconds = 2f;

	public float m_portalMoveDistance = 7f;

	public bool m_isPlaying;

	public Action actionOnEnemyClicked;

	private GameObject m_rootObj;

	private UnityEngine.SceneManagement.Scene m_scene;

	public bool m_isLoadComplete;

	public NormalSceneActor m_enemyObj;

	public float m_pos;

	public List<CaveRaidScrollBackground> m_bgList = new List<CaveRaidScrollBackground>();

	public List<CaveRaidActorController> m_actorCtrlList = new List<CaveRaidActorController>();

	public List<int> m_playerActorList = new List<int>();

	private LayerDesc[] m_layerDes = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "CloudGalleryLevelScene_layer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/Scenes/YiShiJiHuiSeries/Maps/YiShiJiHui01Scene.unity",
			m_isUILayer = false
		}
	};

	public GameObjectInventory m_inventory;

	public CaveRaidActorMoveController m_actorMoveController;

	public GameObject m_actorRoot;

	public GameObject m_slot1;

	public GameObject m_slot2;

	public GameObject m_slot3;

	public GameObject m_slot4;

	public GameObject m_slot5;

	public GameObject m_bgRoot;

	public ActiveTriggerController m_battleEfxController;

	public Camera m_mainCamera;

	public Camera m_charCamera;

	public SmoothChangeMaterialHandler m_materialHandler;

	public SmoothChangeSceneLightHandler m_sceneLightHandler;

	public GameObject m_battleEfxNormal;

	public GameObject m_battleEfxHard;

	public const string m_resPath = "Assets/GameProject/RuntimeAssets/Scenes/YiShiJiHuiSeries/Maps/YiShiJiHui01Scene.unity";

	protected override LayerDesc[] LayerDescArray => m_layerDes;

	public static void StopTask()
	{
		TaskManager.Instance.StopTaskWithTaskName(typeof(CloudGalleryLevelSceneTask).Name);
	}

	public CloudGalleryLevelSceneTask(string _1)
		: base(_1)
	{
	}

	protected override void OnPause()
	{
		ClearActorCtrlList();
		m_corutineHelper.CancelAll();
		m_isPlaying = false;
		base.OnPause();
	}

	protected override void OnStop()
	{
		ClearActorCtrlList();
		m_corutineHelper.CancelAll();
		m_isPlaying = false;
		base.OnStop();
	}

	protected override void OnLoadStaticResCompleted(MapSceneUpdatePipeLineCtxBase _1)
	{
		UnitySceneLayer unitySceneLayer = m_layerArray[0] as UnitySceneLayer;
		if (unitySceneLayer == null)
		{
			return;
		}
		m_scene = unitySceneLayer.Scene;
		m_rootObj = unitySceneLayer.UnitySceneRootObjs.Find((GameObject gameObject) => gameObject.name == "Root");
		if (m_rootObj == null)
		{
			return;
		}
		bool flag = CloudGalleryHelper.IsCurrentDifficultyHard();
		m_actorMoveController = m_rootObj.GetComponent<CaveRaidActorMoveController>();
		m_actorRoot = m_rootObj.transform.Find("ActorRoot").gameObject;
		m_slot1 = m_rootObj.transform.Find("ActorRoot/Slot1").gameObject;
		m_slot2 = m_rootObj.transform.Find("ActorRoot/Slot2").gameObject;
		m_slot3 = m_rootObj.transform.Find("ActorRoot/Slot3").gameObject;
		m_slot4 = m_rootObj.transform.Find("ActorRoot/Slot4").gameObject;
		m_slot5 = m_rootObj.transform.Find("ActorRoot/Slot5").gameObject;
		m_bgRoot = m_rootObj.transform.Find("Environment/Bg").gameObject;
		m_mainCamera = m_rootObj.transform.Find("MainCamera").GetComponent<Camera>();
		m_charCamera = m_rootObj.transform.Find("CharCamera").GetComponent<Camera>();
		m_materialHandler = m_rootObj.transform.GetComponent<SmoothChangeMaterialHandler>();
		m_sceneLightHandler = m_rootObj.transform.GetComponent<SmoothChangeSceneLightHandler>();
		m_battleEfxNormal = m_rootObj.transform.Find("MiddleResource/FxYiShiJiHui01Scene").gameObject;
		m_battleEfxHard = m_rootObj.transform.Find("MiddleResource/FxYiShiJiHui01Scene_an").gameObject;
		m_battleEfxNormal.SetActiveSafely(!flag);
		m_battleEfxHard.SetActiveSafely(flag);
		if (flag)
		{
			m_rootObj.transform.Find("Efx/Summon_chengzhen").SetActiveSafely(_1: false);
			m_battleEfxController = m_rootObj.transform.Find("Efx/Summon_chengzhen_kunnan").GetComponent<ActiveTriggerController>();
		}
		else
		{
			m_rootObj.transform.Find("Efx/Summon_chengzhen_kunnan").SetActiveSafely(_1: false);
			m_battleEfxController = m_rootObj.transform.Find("Efx/Summon_chengzhen").GetComponent<ActiveTriggerController>();
		}
		m_battleEfxController.SetActiveSafely(_1: true);
		if (m_bgList.Count == 0 && m_bgRoot != null)
		{
			m_bgList.AddRange(m_bgRoot.GetComponentsInChildren<CaveRaidScrollBackground>());
			for (int num = 0; num < m_bgList.Count; num++)
			{
				m_bgList.get_Item(num).Init();
			}
		}
		m_actorMoveController.Init(this);
		m_newCharacterManager = new NewCharacterManager();
		m_newCharacterManager.Init(null, m_charCamera);
		base.OnLoadStaticResCompleted(_1);
		m_isLoadComplete = true;
	}

	public void Tick(float _1)
	{
		if (!m_isLoadComplete)
		{
			return;
		}
		foreach (CaveRaidActorController actorCtrl in m_actorCtrlList)
		{
			actorCtrl.Tick(_1);
		}
		m_actorMoveController.Tick(_1);
	}

	public void RefreshActors()
	{
		if (m_actorRoot != null)
		{
			for (int i = m_actorCtrlList.Count; i < m_actorRoot.transform.childCount; i++)
			{
				CaveRaidActorController orAddComponent = m_actorRoot.transform.GetChild(i).gameObject.GetOrAddComponent<CaveRaidActorController>();
				m_actorCtrlList.Add(orAddComponent);
			}
			RefreshActorList();
			for (int j = 0; j < m_playerActorList.Count; j++)
			{
				int num = m_playerActorList.get_Item(j);
				m_actorCtrlList.get_Item(j).Init(num, m_newCharacterManager);
				m_actorCtrlList.get_Item(j).SetActiveSafely(_1: true);
			}
			for (int k = m_playerActorList.Count; k < m_actorCtrlList.Count; k++)
			{
				m_actorCtrlList.get_Item(k).Empty();
			}
		}
	}

	private void RefreshActorList()
	{
		m_playerActorList.Clear();
		int num = Mathf.Min(m_actorCtrlList.Count, GameStaticVar.gamePlayer._0024AhD().Count());
		int num2 = CloudGalleryHelper.CurrentCanStartLevelIndex();
		if (num2 == 0)
		{
			ConfigDataEquipSeparatorTypeInfo equipSeparatorTypeInfoByActivity = EquipSeparatorWrapper.GetEquipSeparatorTypeInfoByActivity(OperationalActivityType.OperationalActivityType_CloudGallery, 0);
			if (equipSeparatorTypeInfoByActivity != null)
			{
				EquipSeparatorWrapper.EnterEquipSeparator(Name, equipSeparatorTypeInfoByActivity.ESType, true);
				List<IStaticActor> list = EquipSeparatorWrapper.GetStaticActors().ToList();
				list.Sort((IStaticActor staticActor2, IStaticActor staticActor) => Mathf.Clamp(staticActor._0024GfC() - staticActor2._0024GfC(), -1, 1));
				for (int num3 = 0; num3 < num; num3++)
				{
					m_playerActorList.Add(list.get_Item(num3)._0024QeC());
				}
			}
		}
		else
		{
			CloudGalleryLevelInfo cloudGalleryLevelInfo = GameStaticVar.gamePlayer._0024bQd(CloudGalleryHelper.CurrentEntryId().Value).ToList().get_Item(num2 - 1);
			m_playerActorList.AddRange(cloudGalleryLevelInfo.CompleteCharIdList);
		}
	}

	private void ClearActorCtrlList()
	{
		if (m_enemyObj != null)
		{
			m_enemyObj.UnInitialize();
			SceneActorUtility.DespawnTransform(m_enemyObj.transform);
			m_enemyObj = null;
		}
		for (int i = 0; i < m_actorCtrlList.Count; i++)
		{
			m_actorCtrlList.get_Item(i).Empty();
			m_actorCtrlList.get_Item(i).SetActiveSafely(_1: false);
		}
		ResourceManager.Instance.UnloadUnusedAssets();
	}

	public void SetActive(bool _1)
	{
		if (_1)
		{
			UnityEngine.SceneManagement.SceneManager.SetActiveScene(m_scene);
		}
		else
		{
			ClearActorCtrlList();
		}
		m_rootObj.SetActiveSafely(_1);
	}

	public void ShowPortal(ConfigDataCloudGalleryLevelInfo _1, bool _1, Action _1)
	{
		if (_1)
		{
			m_corutineHelper.StartCorutine(ShowPortalCoroutine(_1, _1));
			return;
		}
		StopActorMove(0f);
		m_battleEfxController.SetActiveSafely(_1: true);
		m_battleEfxController.transform.localPosition = Vector3.zero;
		m_battleEfxController.Play(null, null, _1: true);
		CreateEnemy(_1.EnemyChaId);
		_1?.Invoke();
	}

	private IEnumerator ShowPortalCoroutine(ConfigDataCloudGalleryLevelInfo _1, Action _1)
	{
		if (m_isPlaying)
		{
			yield break;
		}
		m_isPlaying = true;
		m_battleEfxController.SetActiveSafely(_1: true);
		m_battleEfxController.Ready();
		m_battleEfxController.transform.localPosition = new Vector3(m_portalMoveDistance, 0f, 0f);
		StartActorMove(0.3f);
		yield return PortalMoveCoroutine();
		StopActorMove(0.3f);
		m_battleEfxController.Play(delegate
		{
			CreateEnemy(_1.EnemyChaId);
			m_isPlaying = false;
			if (_1 != null)
			{
				_1();
			}
		}, null);
	}

	private IEnumerator PortalMoveCoroutine()
	{
		float leftTime = m_moveSeconds;
		float speed = m_portalMoveDistance / m_moveSeconds;
		while (leftTime > 0f)
		{
			Vector3 localPosition = m_battleEfxController.transform.localPosition;
			localPosition.x -= Time.deltaTime * speed;
			localPosition.x = Mathf.Max(localPosition.x, 0f);
			m_battleEfxController.transform.localPosition = localPosition;
			leftTime -= Time.deltaTime;
			yield return null;
		}
	}

	public void HideGate()
	{
		m_battleEfxController.SetActiveSafely(_1: false);
		if (m_enemyObj != null)
		{
			m_enemyObj.UnInitialize();
			SceneActorUtility.DespawnTransform(m_enemyObj.transform);
			m_enemyObj = null;
		}
	}

	public void CreateEnemy(int _1)
	{
		int num = 0;
		Transform transform = m_battleEfxController.transform;
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
		if (configDataCharacterInfo != null)
		{
			num = configDataCharacterInfo.CharacterShowId;
		}
		m_enemyObj = SceneActorUtility.CreateNormalSceneActor(_1, 0, num, transform);
		if (m_enemyObj != null)
		{
			m_enemyObj.gameObject.SetLayer(LayerMask.NameToLayer("Character"));
			m_enemyObj.transform.localPosition = new Vector3(1.75f, 0.7f, 0f);
			m_enemyObj.transform.localEulerAngles = new Vector3(0f, -90f, 0f);
			GameObject gameObject = m_enemyObj.gameObject.FindChild("CapsuleCollider");
			if (gameObject != null)
			{
				EventTriggerListener.Get(gameObject).onClick = OnEnemyColliderClick;
			}
		}
	}

	private void OnEnemyColliderClick(GameObject _1)
	{
		if (actionOnEnemyClicked != null)
		{
			actionOnEnemyClicked();
		}
	}

	public float GetPos()
	{
		return m_pos;
	}

	public void SetPos(float _1)
	{
		m_pos = _1;
		for (int i = 0; i < m_bgList.Count; i++)
		{
			m_bgList.get_Item(i).SetPos(_1);
		}
	}

	public void SetActorPos(Vector3 _1)
	{
		m_actorRoot.transform.position = _1;
	}

	public void StartActorMove(float _1)
	{
		foreach (CaveRaidActorController actorCtrl in m_actorCtrlList)
		{
			if (!actorCtrl.isEmpty)
			{
				actorCtrl.StartMove(_1);
			}
		}
	}

	public void StopActorMove(float _1)
	{
		foreach (CaveRaidActorController actorCtrl in m_actorCtrlList)
		{
			if (!actorCtrl.isEmpty)
			{
				actorCtrl.StopMove(_1);
			}
		}
	}

	public void SetSmoothChangeProgress(bool _1)
	{
		m_materialHandler.SetProgress(_1 ? 1f : 0f);
		m_sceneLightHandler.SetProgress(_1 ? 1f : 0f);
	}
}
