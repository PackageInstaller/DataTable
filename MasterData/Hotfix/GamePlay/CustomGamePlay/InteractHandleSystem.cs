using CSnap.Core;
using CustomGamePlay.MessageService;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

public class InteractHandleSystem : ExecuteSystemBase<Game>
{
	private BoundaryListenerComponent mBoundaryListenerComponent;

	private InteractHandleStateComponent mHandleStateComponent;

	private bool mInputVersionDirty;

	public InteractHandleSystem()
		: base((IMatcher)null)
	{
		m_Matcher = Matcher.AllOfTags(1009);
	}

	protected override void Execute(Entity _interacteEntity)
	{
		World world = GetWorld();
		if (world == null)
		{
			return;
		}
		mBoundaryListenerComponent = _interacteEntity.GetComponent<BoundaryListenerComponent>();
		if (mBoundaryListenerComponent == null)
		{
			return;
		}
		mHandleStateComponent = _interacteEntity.GetComponent<InteractHandleStateComponent>();
		if (mHandleStateComponent == null)
		{
			return;
		}
		CombatActorInteract combatActor = PawnUtil.GetCombatActor<CombatActorInteract>(_interacteEntity);
		if (combatActor == null)
		{
			return;
		}
		mInputVersionDirty = false;
		foreach (uint frameEnter in mBoundaryListenerComponent.FrameEnterList)
		{
			ProcessFrameEnter(_interacteEntity, combatActor, world.GetEntity(frameEnter));
		}
		foreach (uint frameExit in mBoundaryListenerComponent.FrameExitList)
		{
			ProcessFrameExit(_interacteEntity, combatActor, frameExit);
		}
		foreach (uint stayEntity in mBoundaryListenerComponent.StayEntityList)
		{
			ProcessStay(_interacteEntity, combatActor, world.GetEntity(stayEntity));
		}
		ProccessBoundaryTeamChange(_interacteEntity);
		if (mInputVersionDirty)
		{
			mHandleStateComponent.WaitInputList.Version++;
		}
		if (mHandleStateComponent.TimeChangeTargetState > 0 && world.CommandFrameTime - mHandleStateComponent.EnterStateTime > mHandleStateComponent.TimeChangeTotalTime)
		{
			combatActor.ChangeHandleState(mHandleStateComponent.TimeChangeTargetState, world.CommandFrameTime);
		}
	}

	private void ProcessFrameEnter(Entity _interactEntity, CombatActorInteract _combatActorInteract, Entity _handlingCollector)
	{
		if (_handlingCollector == null || _interactEntity.HasTag(17))
		{
			return;
		}
		HandlingInteractComponent component = _handlingCollector.GetComponent<HandlingInteractComponent, Game>();
		if (component == null || !component.BoundaryInteractSet.Add(_interactEntity.ID))
		{
			return;
		}
		if (PawnUtil.IsRolePawn(_handlingCollector))
		{
			if (_combatActorInteract.CheckSubLogicType(EInteractTypeEnum.SafeArea))
			{
				if (_handlingCollector.HasTag(39))
				{
					_handlingCollector.AddTag(39);
					ActorRemoteEvent_SafeAreaTagNotify oneObject = CommonObjectPool.Instance().GetOneObject<ActorRemoteEvent_SafeAreaTagNotify>();
					oneObject.roleEntityId = _handlingCollector.ID;
					oneObject.isAdd = true;
					_handlingCollector.GetComponent<ActorEventComponent>()?.AddActorRemoteEvent(GetWorld(), _handlingCollector, oneObject);
				}
			}
			else if (_combatActorInteract.CheckSubLogicType(EInteractTypeEnum.StrongHold) && component.CurInStrongHoldId != _interactEntity.ID)
			{
				component.CurInStrongHoldId = _interactEntity.ID;
				_handlingCollector.ModifyComponent<HandlingInteractComponent>(1);
			}
		}
		int handlePriority = _combatActorInteract.GetInstanceXls().HandlePriority;
		for (int i = 0; i < component.FrameEnterInteract.Count; i++)
		{
			InteractInstance instanceXls = component.FrameEnterInteract[i].GetInstanceXls();
			if (instanceXls == null || handlePriority >= instanceXls.HandlePriority)
			{
				component.FrameEnterInteract.Insert(i, _combatActorInteract);
				return;
			}
		}
		component.FrameEnterInteract.Add(_combatActorInteract);
	}

	private void ProcessFrameExit(Entity _interactEntity, CombatActorInteract _combatActorInteract, uint _handlingCollectorId)
	{
		if (mHandleStateComponent.WaitInputList.Contains(_handlingCollectorId))
		{
			mHandleStateComponent.WaitInputList.Remove(_handlingCollectorId);
			mInputVersionDirty = true;
		}
		Entity entity = GetWorld()?.GetEntity(_handlingCollectorId);
		if (entity == null)
		{
			return;
		}
		HandlingInteractComponent component = entity.GetComponent<HandlingInteractComponent, Game>();
		if (component == null)
		{
			return;
		}
		if (component.BoundaryInteractSet.Remove(_interactEntity.ID))
		{
			component.FrameExitInteract.Add(_combatActorInteract);
		}
		if (!PawnUtil.IsRolePawn(entity))
		{
			return;
		}
		if (_combatActorInteract.CheckSubLogicType(EInteractTypeEnum.SafeArea))
		{
			if (entity.HasTag(39))
			{
				entity.RemoveTag(39);
				ActorRemoteEvent_SafeAreaTagNotify oneObject = CommonObjectPool.Instance().GetOneObject<ActorRemoteEvent_SafeAreaTagNotify>();
				oneObject.roleEntityId = _handlingCollectorId;
				oneObject.isAdd = false;
				entity.GetComponent<ActorEventComponent>()?.AddActorRemoteEvent(GetWorld(), entity, oneObject);
			}
		}
		else if (_combatActorInteract.CheckSubLogicType(EInteractTypeEnum.StrongHold) && component.CurInStrongHoldId == _interactEntity.ID)
		{
			component.CurInStrongHoldId = 0u;
			entity.ModifyComponent<HandlingInteractComponent>(1);
		}
	}

	private void ProcessStay(Entity _interactEntity, CombatActorInteract _combatActorInteract, Entity _handlingCollector)
	{
		if (_handlingCollector == null)
		{
			return;
		}
		uint iD = _handlingCollector.ID;
		InteractHandleState handleStateXls = _combatActorInteract.GetHandleStateXls();
		if (mHandleStateComponent.CheckContainsCurHandlingCollector(GetWorld(), iD))
		{
			if (_combatActorInteract.GetHandleMaxTime() > 0f && !handleStateXls.HandleStopType.Contains(4) && mHandleStateComponent.WaitInputList.Contains(iD))
			{
				mHandleStateComponent.WaitInputList.Remove(iD);
				mInputVersionDirty = true;
			}
		}
		else if (!_combatActorInteract.CheckHandleEntityTypeLegal(handleStateXls, _handlingCollector) || !_combatActorInteract.CheckHandleCampTypeLegal(handleStateXls, _handlingCollector))
		{
			if (mHandleStateComponent.WaitInputList.Contains(iD))
			{
				mHandleStateComponent.WaitInputList.Remove(iD);
				mInputVersionDirty = true;
			}
		}
		else if (handleStateXls.HandleType != EInteractHandleType.BoundaryInput)
		{
			if (mHandleStateComponent.WaitInputList.Contains(iD))
			{
				mHandleStateComponent.WaitInputList.Remove(iD);
				mInputVersionDirty = true;
			}
		}
		else if (!mHandleStateComponent.WaitInputList.Contains(_handlingCollector.ID))
		{
			mHandleStateComponent.WaitInputList.Add(_handlingCollector.ID);
		}
	}

	private void ProccessBoundaryTeamChange(Entity _interacteEntity)
	{
		if (!mHandleStateComponent.SendBoundaryTeamMsg)
		{
			return;
		}
		InteractNetDataComponent component = _interacteEntity.GetComponent<InteractNetDataComponent>();
		if (component != null)
		{
			IMessageSystem service = GetWorld().GetService<IMessageSystem>("MessageService");
			if (mBoundaryListenerComponent.FrameEnterList.Count > 0 || mBoundaryListenerComponent.FrameExitList.Count > 0)
			{
				service.DoBroadCast(31001u, component.EventName, component.InstanceId, _interacteEntity.ID);
			}
			if (mBoundaryListenerComponent.CurInBoudaryTeamType != mBoundaryListenerComponent.LastInBoudaryTeamType)
			{
				uint eventID = 30002u;
				string eventName = component.EventName;
				service.DoBroadCast(eventID, eventName, _interacteEntity.ID, (int)mBoundaryListenerComponent.CurInBoudaryTeamType);
			}
		}
	}
}
