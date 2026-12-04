using CSnap.Core;
using CustomGamePlay.MessageService;
using Entitas;

namespace CustomGamePlay;

public sealed class LevelMissionCondition_MoveToTarget : LevelMissionConditionBase
{
	public override void DoHangingUp(bool _clear)
	{
		base.DoHangingUp(_clear);
		if (_clear)
		{
			mRet = false;
		}
	}

	protected override void AddListeners()
	{
		base.AddListeners();
		mWorld.GetService<IMessageSystem>("MessageService").AddListenerCB<uint, uint, EInteractHanlingEventNotifyType>(31002u, CallBack);
	}

	protected override void RemoveListeners()
	{
		mWorld.GetService<IMessageSystem>("MessageService").RemoveListenerCB<uint, uint, EInteractHanlingEventNotifyType>(31002u, CallBack);
		base.RemoveListeners();
	}

	private void CallBack(uint _interactId, uint _collectorId, EInteractHanlingEventNotifyType _eventType)
	{
		if (mHangingUp || _eventType != EInteractHanlingEventNotifyType.Succeed)
		{
			return;
		}
		Entity entity = mWorld.GetEntity(_interactId);
		if (entity == null)
		{
			return;
		}
		InteractNetDataComponent component = entity.GetComponent<InteractNetDataComponent>();
		if (component != null && CheckEventName(component.EventName))
		{
			if (entity.GetComponent<BaseCombatActorComponent>().BaseCombatActor is CombatActorInteract combatActorInteract)
			{
				lastPos = combatActorInteract.GetLogicPos();
				lastRot = combatActorInteract.GetLogicRotation();
			}
			mRet = true;
			mDirty = true;
		}
	}

	public override bool Check()
	{
		return mRet;
	}
}
