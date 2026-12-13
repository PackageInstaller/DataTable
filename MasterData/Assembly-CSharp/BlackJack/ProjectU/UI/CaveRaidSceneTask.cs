using System;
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

public class CaveRaidSceneTask : MapSceneTaskBase, ICaveRaidScene
{
	private struct SceneObj
	{
		public GameObject go;

		public float pos;

		public float depth;
	}

	private enum EObj
	{
		Camera,
		ActorRoot,
		BgRoot,
		Summon_Snow,
		Summon_Desert,
		Summon_Cave,
		Summon_City,
		Summon_Grass,
		CharCamera,
		SceneObjRoot,
		EscapeEfx,
		AngryEfx,
		Door,
		Pray,
		Lottery
	}

	private LayerDesc[] m_layerDes = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "CaveRaid_layer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/Scenes/CaveRaid/CaveRaid_ABS/Maps/CaveRaidScene.unity",
			m_isUILayer = false
		}
	};

	private List<CaveRaidActorController> m_actorCtrlList = new List<CaveRaidActorController>();

	private List<CaveRaidScrollBackground> m_bgList = new List<CaveRaidScrollBackground>();

	private Dictionary<int, ActiveTriggerController> m_triggerMap = new Dictionary<int, ActiveTriggerController>();

	private GameObject m_actorRootObj;

	private Camera m_mainCamera;

	private Camera m_charCamera;

	private GameObject m_doorObj;

	private GameObject m_rootObj;

	private GameObject m_sceneObjRoot;

	private GameObject m_lastSceneObj;

	private UnityEngine.SceneManagement.Scene m_scene;

	private bool m_isLoadComplete;

	private float m_pos;

	private CaveRaidActorMoveController m_moveCtrl;

	private List<SceneObj> m_dynamicSceneObjList = new List<SceneObj>();

	private List<SceneObj> m_summonSceneObjList = new List<SceneObj>();

	private List<SceneObj> m_doorSceneObjList = new List<SceneObj>();

	private NormalSceneActor m_enemyObj;

	private ActiveTriggerController m_escapeEfxCtrl;

	private ActiveTriggerController m_angryEfxCtrl;

	private ActiveTriggerController m_prayEfxCtrl;

	private ActiveTriggerController m_lotteryEfxCtrl;

	public Action actionOnEnemyClicked;

	public Action actionOnSceneObjClicked;

	protected override LayerDesc[] LayerDescArray => m_layerDes;

	public bool isLoadComplete => m_isLoadComplete;

	public Camera mainCamera => m_mainCamera;

	public Camera charCamera => m_charCamera;

	public GameObject enemyObj => m_enemyObj.gameObject;

	public Transform enemyHudRootTrans
	{
		get
		{
			if (m_enemyObj != null)
			{
				return m_enemyObj.transform.Find("HudRoot");
			}
			return null;
		}
	}

	public static void StopTask()
	{
		TaskManager.Instance.StopTaskWithTaskName(typeof(CaveRaidSceneTask).Name);
		TaskManager.Instance.StopTaskWithTaskName(typeof(CloudGalleryLevelSceneTask).Name);
	}

	public CaveRaidSceneTask(string _1)
		: base(_1)
	{
	}

	protected override void OnPause()
	{
		ClearActorCtrlList();
		base.OnPause();
	}

	protected override void OnStop()
	{
		ClearActorCtrlList();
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
		m_rootObj = unitySceneLayer.UnitySceneRootObjs.Find((GameObject gameObject2) => gameObject2.name == "Root");
		if (m_rootObj == null)
		{
			return;
		}
		m_moveCtrl = m_rootObj.GetComponent<CaveRaidActorMoveController>();
		m_moveCtrl.Init(this);
		GameObjectInventory component = m_rootObj.GetComponent<GameObjectInventory>();
		m_mainCamera = component.GetComponent<Camera>(0);
		m_charCamera = component.GetComponent<Camera>(8);
		m_actorRootObj = component.Get(1);
		m_sceneObjRoot = component.Get(9);
		m_escapeEfxCtrl = component.GetComponent<ActiveTriggerController>(10);
		m_angryEfxCtrl = component.GetComponent<ActiveTriggerController>(11);
		m_prayEfxCtrl = component.GetComponent<ActiveTriggerController>(13);
		m_lotteryEfxCtrl = component.GetComponent<ActiveTriggerController>(14);
		m_lotteryEfxCtrl.autoTick = false;
		m_doorObj = component.Get(12);
		GameObject gameObject = component.Get(2);
		if (m_bgList.Count == 0 && gameObject != null)
		{
			m_bgList.AddRange(gameObject.GetComponentsInChildren<CaveRaidScrollBackground>());
			for (int num = 0; num < m_bgList.Count; num++)
			{
				m_bgList.get_Item(num).Init();
			}
		}
		InitActiveTrigger(component, EObj.Summon_Snow, MountainBattleGateType.MountainBattleGateType_Snow);
		InitActiveTrigger(component, EObj.Summon_Desert, MountainBattleGateType.MountainBattleGateType_Desert);
		InitActiveTrigger(component, EObj.Summon_Cave, MountainBattleGateType.MountainBattleGateType_Cave);
		InitActiveTrigger(component, EObj.Summon_City, MountainBattleGateType.MountainBattleGateType_City);
		InitActiveTrigger(component, EObj.Summon_Grass, MountainBattleGateType.MountainBattleGateType_Grass);
		SceneObj item = new SceneObj
		{
			go = m_doorObj
		};
		m_doorSceneObjList.Add(item);
		m_newCharacterManager = new NewCharacterManager();
		m_newCharacterManager.Init(null, m_charCamera);
		base.OnLoadStaticResCompleted(_1);
		m_isLoadComplete = true;
	}

	public void RefreshActors()
	{
		if (!(m_actorRootObj != null))
		{
			return;
		}
		for (int i = m_actorCtrlList.Count; i < m_actorRootObj.transform.childCount; i++)
		{
			CaveRaidActorController orAddComponent = m_actorRootObj.transform.GetChild(i).gameObject.GetOrAddComponent<CaveRaidActorController>();
			m_actorCtrlList.Add(orAddComponent);
		}
		List<int> list = new List<int> { 100100000, 100100700, 100100200 };
		IStaticActor[] array = GameStaticVar.gamePlayer._0024AhD().ToArray();
		int num = Mathf.Min(m_actorCtrlList.Count, array.Length);
		while (list.Count < num)
		{
			int num2 = UnityEngine.Random.Range(0, array.Length);
			int num3 = array[num2]._0024QeC();
			if (!list.Contains(num3) && GameStaticVar.gamePlayer._0024ahD(num3) != null)
			{
				list.Add(num3);
			}
		}
		for (int j = 0; j < list.Count; j++)
		{
			int num4 = list.get_Item(j);
			m_actorCtrlList.get_Item(j).Init(num4, m_newCharacterManager);
			m_actorCtrlList.get_Item(j).SetActiveSafely(_1: true);
		}
		for (int k = list.Count; k < m_actorCtrlList.Count; k++)
		{
			m_actorCtrlList.get_Item(k).Empty();
		}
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
		SetSceneObjListPos(m_dynamicSceneObjList, _1);
		SetSceneObjListPos(m_summonSceneObjList, _1);
		SetSceneObjListPos(m_doorSceneObjList, _1);
	}

	public GameObject CreateSceneObj(ConfigDataMountainModelInfo _1, float _1)
	{
		m_lastSceneObj = null;
		GameObject gameObject = null;
		GameObject gameObject2 = ResourceManager.Instance.LoadAssetSync<GameObject>(_1.ResPath);
		gameObject = ((!(gameObject2 != null)) ? GameObject.CreatePrimitive(PrimitiveType.Cube) : GameObjectInstanteUtil.Instantiate(gameObject2, m_sceneObjRoot.transform));
		if (gameObject != null)
		{
			gameObject.SetLayer(LayerMask.NameToLayer("Default"));
			gameObject.transform.localEulerAngles = new Vector3(_1.RotX, _1.RotY, _1.RotZ);
			float num = _1 + 2f + _1.Offset;
			AddSceneObj(gameObject, num, _1.Depth);
			Collider collider = gameObject.GetComponentInChildren<Collider>();
			if (collider == null)
			{
				GameObject gameObject3 = new GameObject("Collider");
				collider = gameObject3.AddComponent<SphereCollider>();
				gameObject3.transform.SetParent(gameObject.transform);
				gameObject3.transform.localPosition = Vector3.zero;
				gameObject3.transform.localEulerAngles = Vector3.zero;
				gameObject3.transform.localScale = Vector3.one;
			}
			if (collider != null)
			{
				EventTriggerListener.Get(collider.gameObject).onClick = OnSceneObjColliderClick;
			}
			m_lastSceneObj = gameObject;
		}
		return gameObject;
	}

	public void AddSceneObj(GameObject _1, float _1, float _1)
	{
		SceneObj item = new SceneObj
		{
			go = _1,
			pos = _1,
			depth = _1
		};
		m_dynamicSceneObjList.Add(item);
		SetPos(m_pos);
	}

	public void ClearSceneObj()
	{
		for (int i = 0; i < m_dynamicSceneObjList.Count; i++)
		{
			UnityEngine.Object.Destroy(m_dynamicSceneObjList.get_Item(i).go);
		}
		m_dynamicSceneObjList.Clear();
		for (int j = 0; j < m_summonSceneObjList.Count; j++)
		{
			m_summonSceneObjList.get_Item(j).go.SetActiveSafely(_1: false);
		}
		for (int k = 0; k < m_doorSceneObjList.Count; k++)
		{
			m_doorSceneObjList.get_Item(k).go.SetActiveSafely(_1: false);
		}
		for (int l = 0; l < m_actorCtrlList.Count; l++)
		{
			m_actorCtrlList.get_Item(l).ResetState();
		}
		if (m_enemyObj != null)
		{
			m_enemyObj.UnInitialize();
			SceneActorUtility.DespawnTransform(m_enemyObj.transform);
			m_enemyObj = null;
		}
		if (m_moveCtrl != null)
		{
			m_moveCtrl.ResetState();
		}
		m_escapeEfxCtrl.SetActiveSafely(_1: false);
		m_angryEfxCtrl.SetActiveSafely(_1: false);
		m_prayEfxCtrl.SetActiveSafely(_1: false);
		m_lotteryEfxCtrl.SetActiveSafely(_1: false);
		m_lastSceneObj = null;
	}

	public void SetActorPos(Vector3 _1)
	{
		m_actorRootObj.transform.position = _1;
	}

	public void ActorPrepareEnter()
	{
		m_moveCtrl.PrepareEnter();
	}

	public void ActorEnter(Action _1, bool _1 = false)
	{
		m_moveCtrl.Enter(_1, _1);
	}

	public void ActorExit(Action _1, bool _1 = false)
	{
		m_moveCtrl.Exit(_1, _1);
	}

	public void ActorMove(float _1, bool _1, Action _1, bool _1 = false)
	{
		m_moveCtrl.Move(_1, _1, _1, _1);
	}

	public void ActorDead(Action _1)
	{
		_1?.Invoke();
	}

	public void ActorPickDown(Action _1)
	{
		m_actorCtrlList.get_Item(0).PlayPickDown(0.2f, _1);
	}

	public void ActorPickUp(Action _1)
	{
		m_actorCtrlList.get_Item(0).PlayPickUp(0.2f, _1);
	}

	public void ShowDoor(float _1)
	{
		Vector3 vector = m_charCamera.ScreenToWorldPoint(new Vector2(Screen.width, 0f));
		SceneObj value = new SceneObj
		{
			go = m_doorSceneObjList.get_Item(0).go,
			pos = _1 + vector.x - m_actorRootObj.transform.position.x
		};
		m_doorSceneObjList.set_Item(0, value);
		m_doorObj.SetActiveSafely(_1: true);
		SetPos(m_pos);
	}

	public void HideDoor()
	{
		m_doorObj.SetActiveSafely(_1: false);
	}

	public void PlayAngry(Vector3 _1, Action _1, bool _1)
	{
		m_angryEfxCtrl.transform.position = _1;
		m_angryEfxCtrl.SetActiveSafely(_1: true);
		m_angryEfxCtrl.Play(null, () =>
		{
			if (_1 != null)
			{
				_1();
			}
			m_angryEfxCtrl.SetActiveSafely(_1: false);
		}, _1);
	}

	public void PlayEscape(Vector3 _1, Action _1, bool _1)
	{
		m_escapeEfxCtrl.transform.position = _1;
		m_escapeEfxCtrl.SetActiveSafely(_1: true);
		m_escapeEfxCtrl.Play(null, () =>
		{
			if (_1 != null)
			{
				_1();
			}
			m_escapeEfxCtrl.SetActiveSafely(_1: false);
		}, _1);
	}

	public void PlayLottery(Action _1, bool _1)
	{
		m_lotteryEfxCtrl.transform.position = m_lastSceneObj.transform.position;
		m_lotteryEfxCtrl.SetActiveSafely(_1: true);
		m_lotteryEfxCtrl.Play(null, () =>
		{
			if (_1 != null)
			{
				_1();
			}
			m_lotteryEfxCtrl.SetActiveSafely(_1: false);
		}, _1);
	}

	public void PlayPray(Action _1, bool _1)
	{
		m_prayEfxCtrl.transform.position = m_lastSceneObj.transform.position;
		m_prayEfxCtrl.SetActiveSafely(_1: true);
		m_prayEfxCtrl.Play(null, () =>
		{
			if (_1 != null)
			{
				_1();
			}
			m_prayEfxCtrl.SetActiveSafely(_1: false);
		}, _1);
	}

	public void ActiveGate(MountainBattleGateType _1, float _1)
	{
		if (!m_triggerMap.TryGetValue((int)_1, out var value))
		{
			return;
		}
		for (int i = 0; i < m_summonSceneObjList.Count; i++)
		{
			if (m_summonSceneObjList.get_Item(i).go == value.gameObject)
			{
				GameObject go = m_summonSceneObjList.get_Item(i).go;
				SceneObj value2 = new SceneObj
				{
					go = go,
					pos = _1,
					depth = m_summonSceneObjList.get_Item(i).depth
				};
				m_summonSceneObjList.set_Item(i, value2);
				break;
			}
		}
		value.SetActiveSafely(_1: true);
		value.Ready();
		SetPos(m_pos);
	}

	public void CloseGate(MountainBattleGateType _1)
	{
		if (m_triggerMap.TryGetValue((int)_1, out var value))
		{
			value.SetActiveSafely(_1: false);
			if (m_enemyObj != null)
			{
				m_enemyObj.UnInitialize();
				SceneActorUtility.DespawnTransform(m_enemyObj.transform);
				m_enemyObj = null;
			}
		}
	}

	public void Summon(CaveRaidBattleNodeInfo _1, Action _1, bool _1, bool _1)
	{
		ConfigDataMountainBattleInfo battleConfig = ConfigDataLoader.Instance.GetConfigDataMountainBattleInfo(_1.info.BattleId);
		MountainBattleGateType gateType = battleConfig.GateType;
		if (m_triggerMap.TryGetValue((int)gateType, out var ctrl))
		{
			ctrl.Play(delegate
			{
				if (_1)
				{
					CreateEnemy(battleConfig.CharacterID, ctrl.transform);
				}
				if (_1 != null)
				{
					_1();
				}
			}, null, _1);
		}
		else if (_1 != null)
		{
			_1();
		}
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
		m_moveCtrl.Tick(_1);
		m_lotteryEfxCtrl.Tick(_1);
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

	private void InitActiveTrigger(GameObjectInventory _1, EObj _1, MountainBattleGateType _1)
	{
		ActiveTriggerController component = _1.GetComponent<ActiveTriggerController>((int)_1);
		if (!(component == null))
		{
			m_triggerMap.Add((int)_1, component);
			SceneObj item = new SceneObj
			{
				go = component.gameObject
			};
			m_summonSceneObjList.Add(item);
		}
	}

	private void SetSceneObjListPos(List<SceneObj> _1, float _1)
	{
		foreach (SceneObj item in _1)
		{
			float num = item.pos - _1;
			Vector3 position = m_actorRootObj.transform.position;
			item.go.transform.position = new Vector3(position.x + num, position.y, position.z + item.depth);
		}
	}

	private void CreateEnemy(int _1, Transform _1)
	{
		int num = 0;
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
		if (configDataCharacterInfo != null)
		{
			num = configDataCharacterInfo.CharacterShowId;
		}
		m_enemyObj = SceneActorUtility.CreateNormalSceneActor(_1, 0, num, _1);
		if (m_enemyObj != null)
		{
			m_enemyObj.gameObject.SetLayer(LayerMask.NameToLayer("Character"));
			m_enemyObj.transform.localPosition = Vector3.zero;
			m_enemyObj.transform.localEulerAngles = new Vector3(0f, -90f, 0f);
			m_newCharacterManager.AddActor(_1, m_enemyObj);
			GameObject gameObject = m_enemyObj.gameObject.FindChild("CapsuleCollider");
			if (gameObject != null)
			{
				EventTriggerListener.Get(gameObject).onClick = OnEnemyColliderClick;
			}
		}
	}

	private void OnSceneObjColliderClick(GameObject _1)
	{
		if (actionOnSceneObjClicked != null)
		{
			actionOnSceneObjClicked();
		}
	}

	private void OnEnemyColliderClick(GameObject _1)
	{
		if (actionOnEnemyClicked != null)
		{
			actionOnEnemyClicked();
		}
	}

	private void ClearActorCtrlList()
	{
		if (m_enemyObj != null)
		{
			m_newCharacterManager.RemoveActor(m_enemyObj.CharacterId);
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
}
