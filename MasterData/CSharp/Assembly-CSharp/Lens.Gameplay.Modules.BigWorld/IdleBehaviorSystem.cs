using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Flows;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Azur.Gameplay.World.Proxy;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.World;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class IdleBehaviorSystem : ISystem, IClass, ITransmit, IUpdate
{
	[Flags]
	private enum PauseMask
	{
		None = 0,
		StoryEvent = 1,
		WorldProxy = 2,
		UIPause = 4,
		StatePause = 8,
		OperatePause = 0x10,
		PlayablePause = 0x20,
		RemotePlayer = 0x40,
		Airship = 0x80
	}

	private enum PlayPersonalState
	{
		NoPersonal,
		ReadyPersonal,
		PersonalStart
	}

	private EntityHandle m_playerEntity;

	private int mainContorlEntityId;

	private float curWaitTime;

	private int constNeedWaitTime;

	private PauseMask _pauseMask;

	private PlayPersonalState m_playPersonalState;

	private const int MaxRandomIndex = 3;

	private int m_readomIndex = UnityEngine.Random.Range(1, 4);

	private int curIndex = -1;

	private ReferenceClipLoadTaskHandle m_clipLoadTaskHandle;

	public string className { get; set; } = "IdleBehaviorSystem";

	public bool isUpdateFrameAble { get; } = true;

	private bool isRuning => _pauseMask == PauseMask.None;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public bool staticBeforeUpdateCondition => false;

	public bool staticLateUpdateCondition => false;

	private void SetPauseFlag(PauseMask flag)
	{
		_pauseMask |= flag;
	}

	private void ClearPauseFlag(PauseMask flag)
	{
		_pauseMask &= ~flag;
	}

	public async UniTask Initialize(EntityHandle entity)
	{
		_pauseMask = PauseMask.None;
		m_playerEntity = entity;
		constNeedWaitTime = TDGameClientTable.QueryInt(GameClientConstType.PERSONAL_WAIT_TIME);
		m_playerEntity.GetEntity<PlayerEntity>().handler.onControllingEntitySwitch.Add(SetMainControl);
		EventAdapter<EStoryEvent>.instance.Listen(EStoryEvent.StoryStart, OnStoryStart);
		EventAdapter<EStoryEvent>.instance.Listen(EStoryEvent.StoryEnd, OnStoryEnd);
		GameFlow.flowEvent.Listen(EGameFlowEvent.CutWorldComplete, OnCutWorldComplete);
		GameFlow.flowEvent.Listen(EGameFlowEvent.OnPlayerEntityCreate, OnPlayerEntityCreate);
		SetMainControl();
		if (EntityManager.MainPlayer != null && m_playerEntity != EntityManager.MainPlayer)
		{
			SetPauseFlag(PauseMask.RemotePlayer);
		}
	}

	private void OnPlayerEntityCreate(EGameFlowEvent id, VarList args)
	{
		if (m_playerEntity != EntityManager.MainPlayer)
		{
			SetPauseFlag(PauseMask.RemotePlayer);
		}
		else
		{
			ClearPauseFlag(PauseMask.RemotePlayer);
		}
	}

	private void OnCutWorldComplete(EGameFlowEvent id, VarList args)
	{
		if (AzurWorld.proxyCenter.curProxy.proxyType != EWorldType.World)
		{
			SetPauseFlag(PauseMask.WorldProxy);
		}
		else
		{
			ClearPauseFlag(PauseMask.WorldProxy);
		}
	}

	private void OnStoryEnd(EStoryEvent id, VarList args)
	{
		ClearPauseFlag(PauseMask.StoryEvent);
	}

	private void OnStoryStart(EStoryEvent id, VarList args)
	{
		SetPauseFlag(PauseMask.StoryEvent);
	}

	private void SetMainControl(EntityHandle lastEntity = null, EntityHandle nextEntity = null)
	{
		Entity entity = EntityManager.GetEntity(mainContorlEntityId)?.entity;
		Entity entity2 = m_playerEntity.GetEntity<PlayerEntity>().data.controllingEntity?.entity;
		if (entity2 == null || !entity2.IsValid())
		{
			if (entity != null && entity.IsValid())
			{
				entity.handler.onFsmStateChange.Remove(OnMainHeroStateChange);
			}
		}
		else
		{
			if (mainContorlEntityId == entity2.data.entityId)
			{
				return;
			}
			entity = EntityManager.GetEntity(mainContorlEntityId)?.entity;
			if (entity != null && entity.IsValid())
			{
				entity.handler.onFsmStateChange.Remove(OnMainHeroStateChange);
			}
			if (entity2.data.entityType != EEntityType.Hero)
			{
				mainContorlEntityId = 0;
				return;
			}
			mainContorlEntityId = entity2.data.entityId;
			entity2.handler.onFsmStateChange.Add(OnMainHeroStateChange);
			if (entity2.state.currentFsmStateType != EFsmStateType.Idle)
			{
				SetPauseFlag(PauseMask.StatePause);
			}
			else
			{
				ClearPauseFlag(PauseMask.StatePause);
			}
		}
	}

	private void OnMainHeroStateChange(EFsmStateType arg1, EFsmStateType arg2)
	{
		if (EFsmStateType.Idle == arg2)
		{
			ClearPauseFlag(PauseMask.StatePause);
		}
		else
		{
			SetPauseFlag(PauseMask.StatePause);
		}
		if (arg2 != EFsmStateType.Idle && arg2 != EFsmStateType.Personal && !BattleManager.IsInBattle((m_playerEntity?.GetEntity<PlayerEntity>())?.data?.controllingEntity))
		{
			((CameraManager.GetTactics(ECameraType.NewWorld) as NewBigWorldCameraTacticsManager).fixFollow as CameraFixedFollow).ZoomOutWithTarget();
		}
	}

	void IClass.OnReset()
	{
		Entity entity = EntityManager.GetEntity(mainContorlEntityId)?.entity;
		if (entity != null && entity.IsValid())
		{
			entity.handler.onFsmStateChange.Remove(OnMainHeroStateChange);
		}
		EventAdapter<EStoryEvent>.instance.Cancel(EStoryEvent.StoryStart, OnStoryStart);
		EventAdapter<EStoryEvent>.instance.Cancel(EStoryEvent.StoryEnd, OnStoryEnd);
		GameFlow.flowEvent.Cancel(EGameFlowEvent.CutWorldComplete, OnCutWorldComplete);
		GameFlow.flowEvent.Cancel(EGameFlowEvent.OnPlayerEntityCreate, OnPlayerEntityCreate);
		if (m_clipLoadTaskHandle.isValid)
		{
			m_clipLoadTaskHandle.Release();
			m_clipLoadTaskHandle = default;
		}
	}

	private void OnPageClose(EUIStatus id, VarList args)
	{
	}

	private void OnPageOpened(EUIStatus id, VarList args)
	{
		args.GetString(0);
	}

	void ITransmit.OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		switch (type)
		{
		case ETransmitType.OperateIdleBehavior:
			if ((args as CommonValueTransmitArgs).GetBool())
			{
				SetPauseFlag(PauseMask.OperatePause);
			}
			else
			{
				ClearPauseFlag(PauseMask.OperatePause);
			}
			break;
		case ETransmitType.PlayableOperateIdleBehavior:
			_pauseMask ^= PauseMask.PlayablePause;
			break;
		}
	}

	public void OnBeforeUpdate()
	{
	}

	void IUpdate.OnUpdateDeltaTime(float deltaTime)
	{
		if (!isRuning)
		{
			if (curWaitTime > 0f)
			{
				curWaitTime = 0f;
			}
		}
		else
		{
			if (!(curWaitTime >= 0f) || constNeedWaitTime <= 0)
			{
				return;
			}
			Entity entity = EntityManager.GetEntity(mainContorlEntityId)?.entity;
			if (entity == null || !entity.IsValid())
			{
				return;
			}
			curWaitTime += deltaTime;
			PlayPersonalState playPersonalState = m_playPersonalState;
			if (curWaitTime <= (float)constNeedWaitTime * 0.5f)
			{
				m_playPersonalState = PlayPersonalState.NoPersonal;
			}
			else if (curWaitTime > (float)constNeedWaitTime * 0.5f && curWaitTime <= (float)constNeedWaitTime)
			{
				m_playPersonalState = PlayPersonalState.ReadyPersonal;
			}
			else
			{
				m_playPersonalState = PlayPersonalState.PersonalStart;
			}
			if (playPersonalState == m_playPersonalState)
			{
				return;
			}
			if (m_playPersonalState == PlayPersonalState.NoPersonal)
			{
				if (m_clipLoadTaskHandle.isValid)
				{
					m_clipLoadTaskHandle.Release();
					m_clipLoadTaskHandle = default;
				}
			}
			else if (m_playPersonalState == PlayPersonalState.ReadyPersonal)
			{
				if (curIndex == -1)
				{
					curIndex = m_readomIndex;
				}
				else
				{
					curIndex++;
				}
				if (curIndex == 4)
				{
					curIndex = 1;
				}
				else if (curIndex == m_readomIndex)
				{
					m_readomIndex = UnityEngine.Random.Range(1, 4);
					curIndex = m_readomIndex;
				}
				if (m_clipLoadTaskHandle.isValid)
				{
					m_clipLoadTaskHandle.Release();
				}
				m_clipLoadTaskHandle = AnimatorControllerManager.AsyncLoadClip(entity.data.controllerHash, "Personal" + curIndex, StatePriority.Lod1);
			}
			else
			{
				curWaitTime = 0f;
				DoPersonalAnim();
			}
		}
	}

	private void DoPersonalAnim()
	{
		AliveEntity aliveEntity = EntityManager.GetEntity(mainContorlEntityId)?.GetEntity<AliveEntity>();
		if (aliveEntity != null && aliveEntity.IsValid() && aliveEntity.data.isMainControl && (!(aliveEntity is HeroEntity heroEntity) || !heroEntity.data.isPhotoHero) && aliveEntity.data.controlProperty.show && !(aliveEntity.characterMovement?.movingPlatform.platform != null))
		{
			aliveEntity.state.globalData.randomPersonalIndex = curIndex;
			aliveEntity.state.ChangeState(EFsmStateType.Personal);
		}
	}

	public void OnLateUpdate()
	{
	}
}
