using CSnap.Core;
using CSnap.Gameplay;
using CustomGamePlay;
using Entitas;

namespace CSnap.Client;

public class ProjectileEntityActor : EntityActor
{
	protected override void OnInit(World world, Entity ownerEntity)
	{
		OwnerEntity.GetComponent<BaseCombatActorComponent>()?.BaseCombatActor.OnInitialize(world, OwnerEntity);
	}

	protected override void OnShutdown()
	{
	}

	public override void Execute()
	{
		base.Execute();
		OwnerEntity.GetComponent<BaseCombatActorComponent>()?.BaseCombatActor.OnExecute();
	}

	public override void MonoUpdate(float deltaTime)
	{
		base.MonoUpdate(deltaTime);
		OwnerEntity.GetComponent<BaseCombatActorComponent>()?.BaseCombatActor.OnMonoUpdate(deltaTime);
	}

	public override void NetExecute()
	{
		base.NetExecute();
		OwnerEntity.GetComponent<BaseCombatActorComponent>()?.BaseCombatActor.OnNetExecute();
	}
}
