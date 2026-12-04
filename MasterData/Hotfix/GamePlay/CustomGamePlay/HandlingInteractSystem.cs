using System.Collections.Generic;
using CSnap.Core;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

public class HandlingInteractSystem : ExecuteSystemBase<Game>
{
	private Entity? mInputSelectedInteract;

	private Entity? mInputCanceledInteract;

	private CombatActorInteract mWaitingHandlingInteract;

	private List<HandlingRecordData> mWaitRemoveRecordDataList;

	public HandlingInteractSystem()
		: base((IMatcher)null)
	{
		m_Matcher = Matcher.AllOf(ComponentIndex<Game, HandlingInteractComponent>.value);
		mWaitRemoveRecordDataList = new List<HandlingRecordData>();
	}

	protected override void Execute(Entity _handlingCollector)
	{
		if (GetWorld() == null || _handlingCollector == null)
		{
			return;
		}
		HandlingInteractComponent component = _handlingCollector.GetComponent<HandlingInteractComponent, Game>();
		if (component == null)
		{
			return;
		}
		mWaitRemoveRecordDataList.Clear();
		mInputCanceledInteract = component.InputCancelInteract;
		foreach (HandlingRecordData value in component.GetAllRecordData.Values)
		{
			if (HandlingRecordDataState.Active == value.State)
			{
				if (CheckHandlingSucceed(_handlingCollector, component, value))
				{
					HandlingSucceed(_handlingCollector, component, value);
				}
				else if (CheckHandlingInterrupted(_handlingCollector, component, value))
				{
					HandlingInterrupted(_handlingCollector, component, value);
				}
			}
		}
		component.InputCancelInteract = null;
		for (int num = mWaitRemoveRecordDataList.Count - 1; num >= 0; num--)
		{
			component.RemoveHandlingRecord(mWaitRemoveRecordDataList[num]);
		}
		mInputSelectedInteract = component.InputHandlingInteract;
		component.InputHandlingInteract = null;
		mWaitingHandlingInteract = null;
		if (CheckHandlingTriggered(_handlingCollector, component))
		{
			HandlingTriggered(_handlingCollector, component);
		}
		component.FrameExitInteract.Clear();
	}

	private bool CheckHandlingInterrupted(Entity _handlingCollector, HandlingInteractComponent _handlingInteractComponent, HandlingRecordData _handlingRecordData)
	{
		if (_handlingRecordData.CurHandlingTargetInteractId == 0)
		{
			return false;
		}
		if (CheckInterrupt_HandleState(_handlingRecordData))
		{
			return true;
		}
		if (!CheckInerrupt_BtnInput(_handlingCollector, _handlingInteractComponent, _handlingRecordData) && !CheckInerrupt_ChangeRole(_handlingCollector, _handlingRecordData) && !CheckInterrupt_OutBoundary(_handlingInteractComponent, _handlingRecordData) && !CheckInterrupt_Move(_handlingCollector, _handlingRecordData) && !CheckInterrupt_BeHit(_handlingCollector, _handlingRecordData) && !CheckInterrupt_Firing(_handlingCollector, _handlingRecordData))
		{
			return CheckInterrupt_ProceduralMove(_handlingCollector, _handlingRecordData);
		}
		return true;
	}

	private bool CheckInerrupt_BtnInput(Entity _handlingCollector, HandlingInteractComponent _handlingInteractComponent, HandlingRecordData _handlingRecordData)
	{
		if (mInputCanceledInteract != null)
		{
			return mInputCanceledInteract.ID == _handlingRecordData.CurHandlingTargetInteractId;
		}
		return false;
	}

	private bool CheckInerrupt_ChangeRole(Entity _handlingCollector, HandlingRecordData _handlingRecordData)
	{
		return false;
	}

	private bool CheckInterrupt_OutBoundary(HandlingInteractComponent _handlingInteractComponent, HandlingRecordData _handlingRecordData)
	{
		InteractHandleState interactHandleState = GetWorld().GetService<IPbConfigService>(EServiceType.PbConfig)?.GetTables().TbInteractHandleState.Get(_handlingRecordData.CurHandlingStateId);
		if (interactHandleState == null)
		{
			return true;
		}
		if (interactHandleState.HandleType == EInteractHandleType.BoundaryExitAuto)
		{
			return false;
		}
		if (interactHandleState.HandleType == EInteractHandleType.HealthZero)
		{
			return false;
		}
		if (interactHandleState.HandleType == EInteractHandleType.HpZero)
		{
			return false;
		}
		if (interactHandleState.HandleStopType.Contains(3))
		{
			return false;
		}
		return !_handlingInteractComponent.BoundaryInteractSet.Contains(_handlingRecordData.CurHandlingTargetInteractId);
	}

	private bool CheckInterrupt_HandleState(HandlingRecordData _handlingRecordData)
	{
		Entity entity = GetWorld().GetEntity(_handlingRecordData.CurHandlingTargetInteractId);
		if (entity == null)
		{
			return true;
		}
		InteractHandleStateComponent component = entity.GetComponent<InteractHandleStateComponent>();
		if (component == null)
		{
			return true;
		}
		return component.HandleStateId != _handlingRecordData.CurHandlingStateId;
	}

	private bool CheckInterrupt_ProceduralMove(Entity handlingCollector, HandlingRecordData handlingRecordData)
	{
		InteractHandleState interactHandleState = GetWorld().GetService<IPbConfigService>(EServiceType.PbConfig)?.GetTables().TbInteractHandleState.Get(handlingRecordData.CurHandlingStateId);
		if (interactHandleState == null)
		{
			return true;
		}
		if (!interactHandleState.HandleStopType.Contains(6))
		{
			return false;
		}
		AdditiveMovementFSMComponent component = handlingCollector.GetComponent<AdditiveMovementFSMComponent>();
		if (component == null)
		{
			return false;
		}
		if (component.CurrentState == 2 && component.SubMoveState == ESubMoveState.Procedural_Normal)
		{
			return true;
		}
		MovementFSMComponent component2 = handlingCollector.GetComponent<MovementFSMComponent>();
		if (component2 == null)
		{
			return false;
		}
		if (component2.CurrentState == 11 && component2.SubMoveState == ESubMoveState.Procedural_Normal)
		{
			return true;
		}
		return false;
	}

	private bool CheckInterrupt_Move(Entity _handlingCollector, HandlingRecordData _handlingRecordData)
	{
		InteractHandleState interactHandleState = GetWorld().GetService<IPbConfigService>(EServiceType.PbConfig)?.GetTables().TbInteractHandleState.Get(_handlingRecordData.CurHandlingStateId);
		if (interactHandleState == null)
		{
			return true;
		}
		if (!interactHandleState.HandleStopType.Contains(2))
		{
			return false;
		}
		MovementFSMComponent component = _handlingCollector.GetComponent<MovementFSMComponent>();
		if (component == null)
		{
			return false;
		}
		return component.CurrentState != 0;
	}

	private bool CheckInterrupt_BeHit(Entity _handlingCollector, HandlingRecordData _handlingRecordData)
	{
		InteractHandleState interactHandleState = GetWorld().GetService<IPbConfigService>(EServiceType.PbConfig)?.GetTables().TbInteractHandleState.Get(_handlingRecordData.CurHandlingStateId);
		if (interactHandleState == null)
		{
			return true;
		}
		interactHandleState.HandleStopType.Contains(1);
		return false;
	}

	private bool CheckInterrupt_Firing(Entity handlingCollector, HandlingRecordData _handlingRecordData)
	{
		InteractHandleState interactHandleState = GetWorld().GetService<IPbConfigService>(EServiceType.PbConfig)?.GetTables().TbInteractHandleState.Get(_handlingRecordData.CurHandlingStateId);
		if (interactHandleState == null)
		{
			return true;
		}
		if (!interactHandleState.HandleStopType.Contains(5))
		{
			return false;
		}
		PlayerInputComponent component = handlingCollector.GetComponent<PlayerInputComponent>();
		if (handlingCollector.HasTag(1001))
		{
			component = GetWorld().GetEntity(handlingCollector.GetComponent<RoleAvatarInfoComponent, Game>().PlayerEntityId).GetComponent<PlayerInputComponent, Game>();
		}
		return component?.IsPlayerFiring ?? false;
	}

	private bool CheckHandlingSucceed(Entity _handlingCollector, HandlingInteractComponent _handlingInteractComponent, HandlingRecordData _handlingRecordData)
	{
		if (_handlingRecordData.CurHandlingTargetInteractId == 0)
		{
			return false;
		}
		Entity entity = GetWorld().GetEntity(_handlingRecordData.CurHandlingTargetInteractId);
		if (entity == null)
		{
			return false;
		}
		CombatActorInteract combatActor = PawnUtil.GetCombatActor<CombatActorInteract>(entity);
		InteractHandleState handleStateXls = combatActor.GetHandleStateXls();
		int handleUIType = handleStateXls.HandleUIType;
		InteractHandleStateComponent component = entity.GetComponent<InteractHandleStateComponent, Game>();
		if (component.HandleStateId != _handlingRecordData.CurHandlingStateId)
		{
			return false;
		}
		if (3 == handleUIType)
		{
			return component.FillItemList.Count == 0;
		}
		float handleMaxTime = combatActor.GetHandleMaxTime();
		if (0f == handleMaxTime)
		{
			return true;
		}
		float num = GetWorld().ConstantCommandFrameInterval * (float)GetWorld().CommandFrame;
		if (4 == handleUIType || 5 == handleUIType)
		{
			foreach (InteractMultiHandleData handlingTeam in component.HandlingTeamList)
			{
				float num2 = combatActor.CalcTeamProgressSpeed((uint)handlingTeam.CurrentHandleList.Count, handleStateXls.HandleUITypeParam) * (num - handlingTeam.LastHandleTime);
				if (handlingTeam.CurrentProcess + num2 >= handleMaxTime)
				{
					return true;
				}
			}
			return false;
		}
		float num3 = _handlingRecordData.HandlingStartTime + handleMaxTime - _handlingRecordData.RecordedHandlingTime;
		return num > num3;
	}

	private bool CheckHandlingTriggered(Entity _handlingCollector, HandlingInteractComponent _handlingInteractComponent)
	{
		if (_handlingCollector.HasTag(17))
		{
			return false;
		}
		if (PawnUtil.IsRolePawn(_handlingCollector) && !GamePlayStaticUtils.CheckIsVisualPlayerRole(GetWorld(), _handlingCollector.ID))
		{
			_handlingInteractComponent.FrameEnterInteract.Clear();
			_handlingInteractComponent.FrameExitInteract.Clear();
			return false;
		}
		if (mInputSelectedInteract != null)
		{
			CombatActorInteract combatActor = PawnUtil.GetCombatActor<CombatActorInteract>(mInputSelectedInteract);
			if (!CheckInteractHandleable(combatActor, EInteractHandleType.BoundaryInput, _handlingCollector.ID) && !CheckInteractHandleable(combatActor, EInteractHandleType.LastHandlerAuto, _handlingCollector.ID))
			{
				return false;
			}
			if (!CheckInteractAttachHandleableRequired(combatActor, _handlingCollector))
			{
				return false;
			}
			mWaitingHandlingInteract = combatActor;
			mInputSelectedInteract = null;
			return true;
		}
		while (_handlingInteractComponent.FrameEnterInteract.Count > 0)
		{
			CombatActorInteract combatActorInteract = _handlingInteractComponent.FrameEnterInteract[0];
			_handlingInteractComponent.FrameEnterInteract.RemoveAt(0);
			if (CheckInteractHandleable(combatActorInteract, EInteractHandleType.BoundaryEnterAuto, _handlingCollector.ID) && CheckInteractAttachHandleableRequired(combatActorInteract, _handlingCollector))
			{
				mWaitingHandlingInteract = combatActorInteract;
				return true;
			}
		}
		while (_handlingInteractComponent.FrameExitInteract.Count > 0)
		{
			CombatActorInteract combatActorInteract2 = _handlingInteractComponent.FrameExitInteract[0];
			_handlingInteractComponent.FrameExitInteract.RemoveAt(0);
			if (CheckInteractHandleable(combatActorInteract2, EInteractHandleType.BoundaryExitAuto, _handlingCollector.ID) && CheckInteractAttachHandleableRequired(combatActorInteract2, _handlingCollector))
			{
				mWaitingHandlingInteract = combatActorInteract2;
				return true;
			}
		}
		foreach (uint item in _handlingInteractComponent.BoundaryInteractSet)
		{
			CombatActorInteract combatActor2 = PawnUtil.GetCombatActor<CombatActorInteract>(GetWorld().GetEntity(item));
			if (combatActor2 != null && CheckInteractHandleable(combatActor2, EInteractHandleType.StayInBoundary, _handlingCollector.ID) && CheckInteractAttachHandleableRequired(combatActor2, _handlingCollector))
			{
				mWaitingHandlingInteract = combatActor2;
				return true;
			}
		}
		return false;
	}

	private bool CheckInteractHandleable(CombatActorInteract _combatActorInteract, EInteractHandleType _specificHandleType, uint _handlingCollectorId)
	{
		if (_combatActorInteract == null)
		{
			return false;
		}
		Entity attachedEntity = _combatActorInteract.AttachedEntity;
		if (attachedEntity == null)
		{
			return false;
		}
		if (attachedEntity.HasTag(17))
		{
			return false;
		}
		if (EInteractHandleType.BoundaryExitAuto == _specificHandleType && attachedEntity.HasTag(18))
		{
			return false;
		}
		if (!_combatActorInteract.CheckHandleable(_handlingCollectorId))
		{
			return false;
		}
		if (_combatActorInteract.GetHandleStateXls().HandleType != _specificHandleType)
		{
			return false;
		}
		return true;
	}

	private bool CheckInteractAttachHandleableRequired(CombatActorInteract _combatActorInteract, Entity _handlingCollector)
	{
		if (!_combatActorInteract.CheckHandleable_PlayerItemRequired(_handlingCollector))
		{
			return false;
		}
		if (!_combatActorInteract.CheckHandleable_TeamItemRequired(_handlingCollector))
		{
			return false;
		}
		if (!_combatActorInteract.CheckHandleable_TeamScore(_handlingCollector))
		{
			return false;
		}
		if (!_combatActorInteract.CheckHandleable_PlayerPassiveSkill(_handlingCollector))
		{
			return false;
		}
		if (!_combatActorInteract.CheckHandleable_SpecialPropMask(_handlingCollector))
		{
			return false;
		}
		return true;
	}

	private void HandlingTriggered(Entity _handlingCollector, HandlingInteractComponent _handlingInteractComponent)
	{
		InteractUtils.HandlingTriggered(GetWorld(), _handlingCollector.ID, mWaitingHandlingInteract.AttachedEntity.ID, mWaitingHandlingInteract.GetHandleStateXls().Id);
	}

	private void HandlingInterrupted(Entity _handlingCollector, HandlingInteractComponent _handlingInteractComponent, HandlingRecordData _handlingRecordData)
	{
		InteractUtils.HandlingInterrupt(GetWorld(), _handlingCollector.ID, _handlingRecordData.CurHandlingTargetInteractId, _handlingRecordData.CurHandlingStateId, _handlingRecordData.HandlingStartTime - _handlingRecordData.RecordedHandlingTime);
		_handlingRecordData.State = HandlingRecordDataState.Dead;
		mWaitRemoveRecordDataList.Add(_handlingRecordData);
	}

	private void HandlingSucceed(Entity _handlingCollector, HandlingInteractComponent _handlingInteractComponent, HandlingRecordData _handlingRecordData)
	{
		InteractUtils.HandlingSucceed(GetWorld(), _handlingCollector.ID, _handlingRecordData.CurHandlingTargetInteractId, _handlingRecordData.CurHandlingStateId);
		_handlingRecordData.State = HandlingRecordDataState.Dead;
		mWaitRemoveRecordDataList.Add(_handlingRecordData);
	}
}
