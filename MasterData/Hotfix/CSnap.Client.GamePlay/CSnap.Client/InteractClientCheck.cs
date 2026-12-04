using CSnap.Core;
using CSnap.Gameplay;
using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class InteractClientCheck : MonoBehaviour
{
	private uint mEntityId;

	public void Init(uint _entityId)
	{
		mEntityId = _entityId;
	}

	private void OnTriggerEnter(Collider other)
	{
		ColliderActorBinder component = other.gameObject.GetComponent<ColliderActorBinder>();
		if (null == component)
		{
			return;
		}
		EntityActor ownerEntityActor = component.OwnerEntityActor;
		if (null == ownerEntityActor)
		{
			return;
		}
		Entity ownerEntity = ownerEntityActor.OwnerEntity;
		if (ownerEntity != null)
		{
			World world = ownerEntityActor.World;
			if (world != null && ownerEntity.IsAutonomousEntity(world))
			{
				UpLoadClientInteractCheckMsg upLoadClientInteractCheckMsg = ReliableMsgManager.Alloc(ReliableEventIndex<UpLoadClientInteractCheckMsg>.Index) as UpLoadClientInteractCheckMsg;
				upLoadClientInteractCheckMsg.RequestFrame = world.CommandFrame;
				upLoadClientInteractCheckMsg.IsEnter = true;
				upLoadClientInteractCheckMsg.InteractId = mEntityId;
				upLoadClientInteractCheckMsg.TargetId = ownerEntity.ID;
				ReliableEventUtil.ClientSendReliableEvent(world, upLoadClientInteractCheckMsg);
			}
		}
	}

	private void OnTriggerExit(Collider other)
	{
		ColliderActorBinder component = other.gameObject.GetComponent<ColliderActorBinder>();
		if (null == component)
		{
			return;
		}
		EntityActor ownerEntityActor = component.OwnerEntityActor;
		if (null == ownerEntityActor)
		{
			return;
		}
		Entity ownerEntity = ownerEntityActor.OwnerEntity;
		if (ownerEntity != null)
		{
			World world = ownerEntityActor.World;
			if (world != null && ownerEntity.IsAutonomousEntity(world))
			{
				UpLoadClientInteractCheckMsg upLoadClientInteractCheckMsg = ReliableMsgManager.Alloc(ReliableEventIndex<UpLoadClientInteractCheckMsg>.Index) as UpLoadClientInteractCheckMsg;
				upLoadClientInteractCheckMsg.RequestFrame = world.CommandFrame;
				upLoadClientInteractCheckMsg.IsEnter = false;
				upLoadClientInteractCheckMsg.InteractId = mEntityId;
				upLoadClientInteractCheckMsg.TargetId = ownerEntity.ID;
				ReliableEventUtil.ClientSendReliableEvent(world, upLoadClientInteractCheckMsg);
			}
		}
	}
}
