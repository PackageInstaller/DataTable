using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;

namespace Azur.Gameplay.WorldPlayable.PushBox;

public class PushBox : IUpdatablePlayableModule, IPlayableModule, IClass, IPushBoxController
{
	private PlayableObjectBase m_Root;

	private List<PlayableObjectBase> m_PoBox = new List<PlayableObjectBase>();

	private List<PlayableObjectBase> m_PoObstacle = new List<PlayableObjectBase>();

	private List<PlayableObjectBase> m_PoDestination = new List<PlayableObjectBase>();

	private PushBoxLogicControl m_LogicControl;

	private PushBoxAnimControl m_AnimControl;

	private PushBoxCameraControl m_CameraControl;

	private readonly Dictionary<int, EPbObjectType> m_WaitCreateObjects = new Dictionary<int, EPbObjectType>();

	private bool m_IsInitializing;

	private PushBoxCfgData m_InitData;

	private PlayableUnit m_PlayableUnit;

	public EPbState CurState { get; private set; }

	public PlayableUnit playableUnit => m_PlayableUnit;

	public uint objIndex { get; set; }

	public int version { get; set; }

	PlayableUnit IPlayableModule.playableUnit
	{
		get
		{
			return m_PlayableUnit;
		}
		set
		{
			m_PlayableUnit = value;
		}
	}

	public bool isUnique => false;

	public void Init(PushBoxCfgData initData)
	{
		m_InitData = initData;
		if (m_PlayableUnit?.node == null)
		{
			MJLog.LogError("【推箱子】初始化失败,所属玩法unit node还未创建", ELogModule.Playable);
			return;
		}
		InitRootObjs(m_PlayableUnit);
		InitBoxObjs(m_PlayableUnit);
		InitObstacleObjs(m_PlayableUnit);
		InitDestinationObjs(m_PlayableUnit);
		m_IsInitializing = true;
		if (m_WaitCreateObjects.Count == 0)
		{
			OnAllObjectsReady();
		}
	}

	public void ArriveDestination()
	{
		m_InitData?.onArrive?.Invoke();
	}

	private void OnStart()
	{
		if (CurState == EPbState.Idle)
		{
			m_LogicControl.OnStartPlay();
			SetState(EPbState.Start);
			m_InitData?.onStart?.Invoke();
		}
	}

	private void OnStop()
	{
		bool flag = CurState == EPbState.Finished;
		m_LogicControl.ResetAll();
		m_AnimControl?.ResetAll();
		m_InitData.onStop?.Invoke();
		if (!flag)
		{
			SetState(EPbState.None);
		}
	}

	public void OnSuccess()
	{
		SetState(EPbState.Finished);
		m_LogicControl.OnGameSuccess();
		for (int i = 0; i < m_PoDestination.Count; i++)
		{
			m_AnimControl.PlayDestinationAnim(i, EDestinationAnimState.Disappear);
		}
		m_InitData.onFinish?.Invoke();
	}

	public void Restart()
	{
		m_LogicControl?.ResetAll();
		m_AnimControl?.ResetAll();
		m_CameraControl?.Reset();
		SetState(EPbState.Idle);
		Init(m_InitData);
	}

	private void ResetAll()
	{
		m_LogicControl?.ResetAll();
		m_AnimControl?.ResetAll();
		m_CameraControl?.Reset();
		ClearData();
		SetState(EPbState.None);
	}

	private void ClearData()
	{
		UnregisterEvent(m_PoBox);
		UnregisterEvent(m_PoObstacle);
		UnregisterEvent(m_PoDestination);
		m_WaitCreateObjects.Clear();
		m_PoBox.Clear();
		m_PoObstacle.Clear();
		m_PoDestination.Clear();
		m_IsInitializing = false;
	}

	private void UnregisterEvent(List<PlayableObjectBase> poBox)
	{
		using List<PlayableObjectBase>.Enumerator enumerator = poBox.GetEnumerator();
		while (enumerator.MoveNext() && enumerator.Current is PlayableObjectSpawner { sealedUnit: var sealedUnit })
		{
			WorldUnitInstanceComponent worldUnitInstanceComponent = sealedUnit?.GetComponent<WorldUnitInstanceComponent>();
			if (worldUnitInstanceComponent == null)
			{
				break;
			}
			worldUnitInstanceComponent.EventOnInstanceCreated -= OnEntityCreated;
		}
	}

	private void SetState(EPbState nextState)
	{
		if (nextState != CurState)
		{
			CurState = nextState;
		}
	}

	private void OnAnimStateChange(int index, EPbObjectType objectType, int animState)
	{
		switch (objectType)
		{
		case EPbObjectType.Box:
			m_AnimControl.PlayBoxAnim(index, (EBoxAnimState)animState);
			CheckCameraShake(animState);
			break;
		case EPbObjectType.Obstacle:
			m_AnimControl.PlayObstacleAnim(index, (EObstacleAnimState)animState);
			break;
		case EPbObjectType.Destination:
			m_AnimControl.PlayDestinationAnim(index, (EDestinationAnimState)animState);
			break;
		}
	}

	private void CheckCameraShake(int animState)
	{
		switch (animState)
		{
		case 9:
			m_CameraControl.StartShake(m_InitData.cameraShakeHitBlock);
			break;
		case 3:
		case 4:
		case 5:
		case 6:
			m_CameraControl.StartShake(m_InitData.cameraShakeHit);
			break;
		case 7:
			m_CameraControl.StartShake(m_InitData.cameraShakeStop);
			break;
		case 8:
			break;
		}
	}

	private void OnAnimPlaybackEnded(int index, EPbObjectType objectType, int animState)
	{
		if (objectType == EPbObjectType.Obstacle && (animState == 2 || animState == 1 || animState == 3))
		{
			m_LogicControl.OnObstacleAnimStateChanged(index, (EObstacleAnimState)animState);
		}
	}

	private void WaitCreate(PlayableObjectBase playableObjectBase, EPbObjectType objectType)
	{
		if (playableObjectBase is PlayableObjectSpawner { sealedUnit: var sealedUnit })
		{
			WorldUnitInstanceComponent worldUnitInstanceComponent = sealedUnit?.GetComponent<WorldUnitInstanceComponent>();
			if (worldUnitInstanceComponent != null && worldUnitInstanceComponent.createState != EPlayableObjInstanceCreateState.Created)
			{
				m_WaitCreateObjects.set_Item(playableObjectBase.id, objectType);
				worldUnitInstanceComponent.EventOnInstanceCreated += OnEntityCreated;
			}
		}
	}

	private void OnEntityCreated(AzurUnitInstanceComponentBase instanceComponentBase)
	{
		if (!m_IsInitializing || !(instanceComponentBase is WorldUnitInstanceComponent { belongObject: not null } worldUnitInstanceComponent))
		{
			return;
		}
		int id = worldUnitInstanceComponent.belongObject.id;
		if (m_WaitCreateObjects.Remove(id, out var _))
		{
			worldUnitInstanceComponent.EventOnInstanceCreated -= OnEntityCreated;
			if (m_WaitCreateObjects.Count == 0)
			{
				OnAllObjectsReady();
			}
		}
	}

	private void OnAllObjectsReady()
	{
		playableUnit.TryGetFirstPlayableObject("root", out m_Root);
		if (m_Root == null)
		{
			MJLog.LogError("【推箱子】tag为{0}的玩法根节点对象未找到！！！！ ", "root", ELogModule.Playable);
		}
		m_LogicControl = new PushBoxLogicControl();
		m_LogicControl.Init(this, m_InitData, m_Root, m_PoBox, m_PoObstacle, m_PoDestination);
		m_LogicControl.onAnimStateChange = OnAnimStateChange;
		if (!CheckFinish())
		{
			m_AnimControl = new PushBoxAnimControl();
			m_AnimControl.Init(m_PoBox, m_PoObstacle, m_PoDestination, m_InitData.stateData);
			m_AnimControl.onAnimPlaybackEnded = OnAnimPlaybackEnded;
			InitObstacleAnimState();
			m_CameraControl = new PushBoxCameraControl();
			SetState(EPbState.Idle);
			m_InitData.onInit?.Invoke(m_InitData.boxDataList.Count);
		}
	}

	private bool CheckFinish()
	{
		PlayableStore store = StoreManager.GetStore<PlayableStore>();
		if (store != null && store.CheckIsFinish((uint)m_PlayableUnit.id))
		{
			m_LogicControl.PlaceBoxesToDestinations();
			SetState(EPbState.Finished);
			m_LogicControl.OnGameSuccess();
			return true;
		}
		return false;
	}

	private void InitObstacleAnimState()
	{
		for (int i = 0; i < m_InitData.obstacleDataList.Count && i < m_PoObstacle.Count; i++)
		{
			EObstacleAnimState state = ((!m_InitData.obstacleDataList.get_Item(i).initOpen) ? EObstacleAnimState.Up : EObstacleAnimState.Down);
			m_AnimControl.PlayObstacleAnim(i, state);
		}
	}

	private void InitBoxObjs(PlayableUnit unit)
	{
		m_PoBox.Clear();
		unit.TryGetPlayableObjects("box", ref m_PoBox);
		if (m_PoBox.Count == 0 || m_PoBox.Count < m_InitData.boxDataList.Count)
		{
			MJLog.LogError("【推箱子】初始化失败,箱子子对象未配置或配置数量不足 检查tag为{0}的物体", "box", ELogModule.Playable);
		}
		foreach (PlayableObjectBase item in m_PoBox)
		{
			WaitCreate(item, EPbObjectType.Box);
		}
	}

	private void InitRootObjs(PlayableUnit unit)
	{
		unit.TryGetFirstPlayableObject("root", out m_Root);
		if (m_Root == null)
		{
			WaitCreate(m_Root, EPbObjectType.Root);
		}
	}

	private void InitObstacleObjs(PlayableUnit unit)
	{
		m_PoObstacle.Clear();
		unit.TryGetPlayableObjects("za", ref m_PoObstacle);
		if (m_PoObstacle.Count < m_InitData.obstacleDataList.Count)
		{
			MJLog.LogError("【推箱子】初始化失败,按压板子对象配置数量不足 检查tag为{0}的物体", "za", ELogModule.Playable);
		}
		foreach (PlayableObjectBase item in m_PoObstacle)
		{
			WaitCreate(item, EPbObjectType.Obstacle);
		}
	}

	private void InitDestinationObjs(PlayableUnit unit)
	{
		m_PoDestination.Clear();
		unit.TryGetPlayableObjects("des", ref m_PoDestination);
		if (m_PoDestination.Count == 0 || m_PoDestination.Count < m_InitData.destinationDataList.Count)
		{
			MJLog.LogError("【推箱子】初始化失败,终点子对象未配置或配置数量不足 检查tag为{0}的物体", "des", ELogModule.Playable);
		}
		foreach (PlayableObjectBase item in m_PoDestination)
		{
			WaitCreate(item, EPbObjectType.Destination);
		}
	}

	public void OnReset()
	{
		ResetAll();
	}

	public void OnCreate()
	{
	}

	public void OnPlayableStart()
	{
		OnStart();
	}

	public void OnPlayableStop()
	{
		OnStop();
	}

	public void RegisterOnStartEvent(Action<IPlayableModule> cb)
	{
	}

	public void UnregisterOnStartEvent(Action<IPlayableModule> cb)
	{
	}

	public void RegisterOnStopEvent(Action<IPlayableModule, bool> cb)
	{
	}

	public void UnregisterOnStopEvent(Action<IPlayableModule, bool> cb)
	{
	}

	public void OnUpdate(float deltaTime)
	{
		if (CurState == EPbState.Start)
		{
			m_LogicControl.UpdateBoxMoveInteract();
		}
	}

	public void OnWorldUpdate(float deltaTime)
	{
	}

	public void OnRenderUpdate(float deltaTime)
	{
		if (CurState == EPbState.Start)
		{
			m_LogicControl.UpdateMovingBoxes(deltaTime);
			m_CameraControl.UpdateShake(deltaTime);
		}
	}
}
