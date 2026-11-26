using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.World.WorldInteract;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.Azur.WorldHud;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Runtime.Collision;
using UnityEngine;

namespace Azur.Gameplay.WorldPlayable.BellFlower;

public class BellFlowerModule : IPlayableModule, IClass
{
	public enum EState
	{
		[Tooltip("未初始化时的默认状态")]
		None,
		[Tooltip("已经初始化, 入口实例化完成, 等待交互触发开始")]
		Idle,
		[Tooltip("玩法开始")]
		Start,
		[Tooltip("触发所有风铃草后, 播放相应表演")]
		Performance,
		[Tooltip("玩法完成状态")]
		Finish
	}

	private PlayableUnit m_PlayableUnit;

	private BellFlowerInitData m_InitData;

	private List<PlayableObjectBase> m_AllFlowerObjs;

	private PlayableObjectBase m_QiboObj;

	private EntityHandle m_QiboEntityHandle;

	private int m_InteractId;

	private bool m_QiboProbeRegistered;

	private int m_MoveFlowerIndex;

	private bool m_IsMoveToEnd;

	private PlayableEntityMoveComponent m_MoveComp;

	private int m_TriggerFlowerIndex;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public bool isUnique => true;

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

	public EState curState { get; private set; }

	private int m_FlowerCount
	{
		get
		{
			if (m_AllFlowerObjs != null)
			{
				return m_AllFlowerObjs.Count;
			}
			return 0;
		}
	}

	public void OnReset()
	{
		curState = EState.None;
		m_QiboObj?.UnregisterInstanceCreateCallback(OnQiboObjCreated);
		InternalReset();
	}

	public void OnCreate()
	{
	}

	public void OnPlayableStart()
	{
		if (curState != EState.Idle)
		{
			MJLog.LogError("风铃草玩法{0}当前状态不是Idle, 不能开始", m_PlayableUnit?.id, ELogModule.Playable);
		}
		else
		{
			SetCurrentState(EState.Start);
		}
	}

	public void OnPlayableStop()
	{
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

	public void Initialize(BellFlowerInitData initData)
	{
		if (curState != EState.None)
		{
			MJLog.LogError("风铃草玩法{0}已初始化,不能重复初始化", m_PlayableUnit?.id, ELogModule.Playable);
			return;
		}
		m_InitData = initData;
		SetCurrentState(EState.Idle);
	}

	public void OnPlayableStartFail()
	{
		AddInteract();
	}

	public void OnStayDelayOver()
	{
		OnQiboStayDelayOver();
	}

	private void SetCurrentState(EState state)
	{
		if (curState == state)
		{
			return;
		}
		_ = curState;
		switch (state)
		{
		case EState.Idle:
			EnsureFlowerEntities();
			CheckCreateQibo();
			if (CheckIsRewardReceived())
			{
				SetCurrentState(EState.Finish);
			}
			break;
		case EState.Start:
			EnableFlowerTriggers();
			StartQiboMovement();
			break;
		case EState.Performance:
			StopQiboMovement();
			m_InitData.onPerformanceBegin?.Invoke();
			SetCurrentState(EState.Finish);
			break;
		case EState.Finish:
			CleanupQibo();
			break;
		}
		curState = state;
	}

	private void InternalReset(Action<AzurUnitInstanceComponentBase> onTargetDestroy = null)
	{
		if (m_AllFlowerObjs != null)
		{
			foreach (PlayableObjectBase allFlowerObj in m_AllFlowerObjs)
			{
				if (allFlowerObj != null)
				{
					allFlowerObj.UnregisterInstanceCreateCallback(OnSingleFlowerCreated);
					allFlowerObj.RemoveComponent<PlayableEntityTriggerComponent>();
					allFlowerObj.RemoveComponent<PlayableObjectPerformComponent>();
				}
			}
		}
		m_AllFlowerObjs?.Clear();
		m_AllFlowerObjs = null;
		m_TriggerFlowerIndex = 0;
		RemoveInteract();
		UnregisterPhysicsDetector();
		m_QiboObj?.RemoveComponent<PlayableEntityFrameUpdateDisComponent>();
		m_QiboObj?.RemoveComponent<PlayableEntityMoveComponent>();
		m_MoveComp = null;
		m_QiboObj?.DestroyInstance();
		m_QiboObj = null;
		m_QiboEntityHandle = null;
		m_MoveFlowerIndex = 0;
	}

	private void CleanupQibo()
	{
		RemoveInteract();
		if (m_QiboObj != null)
		{
			m_QiboObj.UnregisterInstanceCreateCallback(OnQiboObjCreated);
			m_QiboObj.DestroyInstance();
		}
		m_QiboEntityHandle = null;
	}

	private void EnsureFlowerEntities()
	{
		if (m_AllFlowerObjs == null)
		{
			m_AllFlowerObjs = new List<PlayableObjectBase>();
		}
		m_AllFlowerObjs.Clear();
		if (!m_PlayableUnit.TryGetPlayableObjects(m_InitData.flowerTag, ref m_AllFlowerObjs))
		{
			MJLog.LogError("风铃草玩法{0}获取所有风铃草失败", m_PlayableUnit?.id, ELogModule.Playable);
		}
		m_AllFlowerObjs.Sort((PlayableObjectBase a, PlayableObjectBase b) => a.id.CompareTo(b.id));
		foreach (PlayableObjectBase allFlowerObj in m_AllFlowerObjs)
		{
			allFlowerObj.AddComponent<PlayableObjectPerformComponent>();
			allFlowerObj.RegisterInstanceCreateCallback(OnSingleFlowerCreated, invokeCallbackIfCreated: true);
		}
	}

	private void OnSingleFlowerCreated(AzurUnitInstanceComponentBase instanceComponentBase)
	{
		PlayableObjectSpawner belongObject = instanceComponentBase.belongObject;
		if (belongObject.TryGetWorldEntity(out var entityHandle))
		{
			m_InitData.onFlowerCreatedComplete?.Invoke(entityHandle);
		}
		if (curState == EState.Start)
		{
			TrySetIsTrigger(belongObject, m_InitData.flowerTriggerChildName, m_InitData.flowerIsTrigger);
		}
	}

	private void CheckCreateQibo()
	{
		if (CheckIsRewardReceived())
		{
			if (m_PlayableUnit.TryGetFirstPlayableObject(m_InitData.qiboTag, out var target))
			{
				target.UnregisterInstanceCreateCallback(OnQiboObjCreated);
				target.DestroyInstance();
			}
		}
		else if (!CheckIsRewardReceived())
		{
			if (!m_PlayableUnit.TryGetFirstPlayableObject(m_InitData.qiboTag, out m_QiboObj))
			{
				MJLog.LogError("风铃草玩法{0}获取奇波失败", m_PlayableUnit?.id, ELogModule.Playable);
				return;
			}
			m_QiboObj.RegisterInstanceCreateCallback(OnQiboObjCreated, invokeCallbackIfCreated: true);
			m_QiboObj.CreateInstance();
		}
	}

	private void OnQiboObjCreated(AzurUnitInstanceComponentBase instanceComponentBase)
	{
		if (curState != EState.Finish && curState != EState.Performance)
		{
			if (!m_QiboObj.TryGetWorldEntity(out m_QiboEntityHandle))
			{
				MJLog.LogError("风铃草玩法{0}获取奇波entity失败", m_PlayableUnit?.id, ELogModule.Playable);
			}
			AddInteract();
		}
	}

	private void AddInteract()
	{
		AzurWorld.InteractMgr.TrySetWorldInteractComponentVisible(m_QiboEntityHandle, visible: true);
		WorldInteractObject worldInteractObject = AzurWorld.InteractMgr.AddMonoInteractByConfigId(m_QiboEntityHandle.entity.transform.gameObject, m_InitData.interactId, m_QiboEntityHandle);
		if (worldInteractObject == null)
		{
			MJLog.LogError("风铃草玩法 创建交互 注册失败}", ELogModule.Playable);
		}
		WorldInteractData data = worldInteractObject.GetData();
		if (data == null)
		{
			MJLog.LogError("风铃草玩法 创建交互 注册数据为空}", ELogModule.Playable);
		}
		m_InteractId = data.sId;
		data.playAnimation = m_InitData.isInteractPlayAnim;
		if (!string.IsNullOrEmpty(m_InitData.interactButtonText))
		{
			TDWords data2 = TDWordsTable.GetData(m_InitData.interactButtonText);
			if (data2 != null)
			{
				data.SetLangString(data2.words);
			}
			else
			{
				data.SetCustomBtnName(m_InitData.interactButtonText);
			}
		}
		worldInteractObject.SetInteractionAction(OnClickInteractBtn);
	}

	private void RemoveInteract()
	{
		if (m_QiboEntityHandle != null && m_QiboEntityHandle.IsValid())
		{
			AzurWorld.InteractMgr.RemoveMonoInteractBySId(m_QiboEntityHandle.entity.transform.gameObject, m_InteractId);
			m_InteractId = -1;
		}
	}

	private void OnClickInteractBtn()
	{
		RemoveInteract();
		m_InitData.onInteractStartTask();
	}

	private void EnableFlowerTriggers()
	{
		m_TriggerFlowerIndex = 0;
		string flowerTriggerChildName = m_InitData.flowerTriggerChildName;
		bool flowerIsTrigger = m_InitData.flowerIsTrigger;
		for (int i = 0; i < m_AllFlowerObjs.Count; i++)
		{
			int index = i;
			PlayableObjectBase playableObjectBase = m_AllFlowerObjs.get_Item(i);
			TrySetIsTrigger(playableObjectBase, flowerTriggerChildName, flowerIsTrigger);
			PlayableEntityTriggerComponent playableEntityTriggerComponent = playableObjectBase.AddComponent<PlayableEntityTriggerComponent>();
			playableEntityTriggerComponent.RegisterEnterTrigger(new List<EEntityType>
			{
				EEntityType.Hero,
				EEntityType.PuzzleItem
			}, (EEntityType entityType) =>
			{
				OnEnterTrigger(index, entityType);
			});
			playableEntityTriggerComponent.RegisterExitTrigger(new List<EEntityType> { EEntityType.PuzzleItem }, (EEntityType entityType) =>
			{
				OnExitTrigger(index, entityType);
			});
		}
	}

	private bool TrySetIsTrigger(PlayableObjectBase flowerObj, string childName, bool isTrigger)
	{
		if (string.IsNullOrEmpty(childName) || string.IsNullOrWhiteSpace(childName))
		{
			return false;
		}
		if (!flowerObj.TryGetWorldEntity(out var entityHandle))
		{
			return false;
		}
		AliveEntity entity = entityHandle.GetEntity<AliveEntity>();
		if (entity == null)
		{
			return false;
		}
		IModel model = entity.model;
		if (model == null)
		{
			return false;
		}
		Transform transform = model.gameObject.transform.FindInChildrenTransform(childName, includeHidden: true);
		if (transform == null)
		{
			return false;
		}
		if (transform.TryGetComponent<BoxCollider>(out var component))
		{
			component.isTrigger = isTrigger;
			return true;
		}
		return false;
	}

	private void OnEnterTrigger(int index, EEntityType entityType)
	{
		if (curState == EState.Start && index >= 0 && index < m_AllFlowerObjs.Count)
		{
			PlayableObjectBase playableObjectBase = m_AllFlowerObjs.get_Item(index);
			switch (entityType)
			{
			case EEntityType.Hero:
				OnHeroEnterFlower(index, playableObjectBase);
				break;
			case EEntityType.PuzzleItem:
				m_InitData.onQiboEnterFlower(playableObjectBase);
				break;
			}
		}
	}

	private void OnExitTrigger(int index, EEntityType entityType)
	{
		if (curState == EState.Start && index >= 0 && index < m_AllFlowerObjs.Count)
		{
			PlayableObjectBase obj = m_AllFlowerObjs.get_Item(index);
			if (entityType == EEntityType.PuzzleItem)
			{
				m_InitData.onQiboExitFlower(obj);
			}
		}
	}

	private void OnHeroEnterFlower(int index, PlayableObjectBase flowerObj)
	{
		if (index == m_TriggerFlowerIndex)
		{
			m_InitData.onHeroEnterCorrectFlower?.Invoke(index, flowerObj);
			bool flag = m_TriggerFlowerIndex >= m_AllFlowerObjs.Count - 1;
			m_TriggerFlowerIndex++;
			if (flag)
			{
				SetCurrentState(EState.Performance);
			}
		}
	}

	private void StartQiboMovement()
	{
		m_IsMoveToEnd = false;
		m_MoveFlowerIndex = 0;
		m_QiboObj.AddComponent<PlayableEntityFrameUpdateDisComponent>().SetData(m_InitData.frameUpdatePriorityDistance);
		CommonArgs commonArgs = ClassManager.Get<CommonArgs>();
		commonArgs.SetValue("reason", WorldHudDefine.EHudHideReason.Blueprint);
		m_QiboEntityHandle?.entity?.Transmit(ETransmitType.HideAllHud, commonArgs);
		ClassManager.Free(commonArgs);
		RegisterPhysicsDetector();
		m_MoveComp = m_QiboObj.AddComponent<PlayableEntityMoveComponent>();
		LerpMoveEngineInitData engineData = new LerpMoveEngineInitData
		{
			LerpTime = m_InitData.moveTime,
			LerpStyle = EEaseInOutType.EaseInOut
		};
		m_MoveComp.SetMoveEngine(ItemMoveConst.EItemMoveEngineType.MoveByTime, engineData);
		m_MoveComp.SetIsExtra(isExtra: false);
		MoveQiboToNextFlower(m_MoveFlowerIndex);
	}

	private void MoveQiboToNextFlower(int flowerIndex)
	{
		if (m_IsMoveToEnd)
		{
			MoveQiboToDes();
		}
		else
		{
			if (flowerIndex < 0 || flowerIndex >= m_AllFlowerObjs.Count)
			{
				return;
			}
			if (!m_AllFlowerObjs.get_Item(flowerIndex).TryGetWorldEntity(out var entityHandle))
			{
				MJLog.LogError("风铃草玩法{0}获取目标风铃草entity失败", m_PlayableUnit?.id, ELogModule.Playable);
				return;
			}
			ItemMoveConst.EMoveNavigatorType navigatorType = (false ? ItemMoveConst.EMoveNavigatorType.PolyLineWithNavMesh : ItemMoveConst.EMoveNavigatorType.PolyLine);
			PolyLinePoint item = new PolyLinePoint
			{
				Target = entityHandle.entity.transform.GetRawTransform(),
				LocalPosition = Vector3.zero
			};
			PolyLineNavigatorInitData polyLineNavigatorInitData = new PolyLineNavigatorInitData();
			PolyLineNavigatorInitData polyLineNavigatorInitData2 = polyLineNavigatorInitData;
			if (polyLineNavigatorInitData2.WayPointList == null)
			{
				polyLineNavigatorInitData2.WayPointList = new List<PolyLinePoint>();
			}
			polyLineNavigatorInitData.WayPointList.Add(item);
			m_MoveComp.SetNavigator(navigatorType, polyLineNavigatorInitData);
			m_MoveComp.StartItemMove(OnMoveToFlowerDone);
		}
	}

	private void OnMoveToFlowerDone(bool suc)
	{
		if (m_MoveFlowerIndex >= 0 && m_MoveFlowerIndex < m_AllFlowerObjs.Count)
		{
			m_InitData.onStayFlowerBegin(m_MoveFlowerIndex, m_AllFlowerObjs.get_Item(m_MoveFlowerIndex));
		}
	}

	private void OnQiboStayDelayOver()
	{
		m_MoveFlowerIndex++;
		if (m_MoveFlowerIndex >= m_AllFlowerObjs.Count)
		{
			m_MoveFlowerIndex = 0;
		}
		MoveQiboToNextFlower(m_MoveFlowerIndex);
	}

	private void StopQiboMovement()
	{
		m_IsMoveToEnd = true;
		UnregisterPhysicsDetector();
	}

	private void MoveQiboToDes()
	{
		if (m_PlayableUnit.TryGetFirstPlayableObject(m_InitData.qiboDesTag, out var target) && m_QiboEntityHandle != null)
		{
			m_QiboEntityHandle.entity.data.transform.position = target.Pos;
			AzurWorld.Instance.worldTimer.Once((float t) =>
			{
				m_QiboEntityHandle = null;
				m_QiboObj?.DestroyInstance();
			}, m_InitData.qiboDestroyDelayTime);
		}
	}

	private void RegisterPhysicsDetector()
	{
		if (m_QiboProbeRegistered || m_QiboEntityHandle == null || !m_QiboEntityHandle.IsValid())
		{
			return;
		}
		m_QiboEntityHandle.entity.AddSystem(ClassManager.Get<AliveCollisionProbeSystem>()).Forget();
		ECollisionMask collisionLayerFromEntityType = EntityCollisionDispatcherHelper.GetCollisionLayerFromEntityType(m_QiboEntityHandle.entity.data.entityType, logErrorWhenCantGet: true);
		if (collisionLayerFromEntityType == ECollisionMask.None)
		{
			return;
		}
		using RegisterCollisionProbeArgs registerCollisionProbeArgs = ClassManager.Get<RegisterCollisionProbeArgs>();
		registerCollisionProbeArgs.mask = collisionLayerFromEntityType;
		registerCollisionProbeArgs.radius = 0f;
		m_QiboEntityHandle.entity.Transmit(ETransmitType.RegisterCollisionProbe, registerCollisionProbeArgs);
		m_QiboProbeRegistered = true;
	}

	private void UnregisterPhysicsDetector()
	{
		if (m_QiboProbeRegistered)
		{
			if (m_QiboEntityHandle != null && m_QiboEntityHandle.IsValid())
			{
				m_QiboEntityHandle.entity.Transmit(ETransmitType.UnRegisterCollisionProbe, null);
			}
			m_QiboProbeRegistered = false;
		}
	}

	private bool CheckIsRewardReceived()
	{
		return StoreManager.GetStore<PlayableStore>().CheckIsFinish((uint)m_PlayableUnit.id);
	}
}
