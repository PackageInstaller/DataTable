using CSnap.Core;
using CustomGamePlay;
using Entitas;

namespace CSnap.Client;

public class CompositeOrganEntityActor4Client : TPSBaseEntityActorClient
{
	private CombatActorCompositeOrgan mCombatActor;

	protected override void OnInit(World _world, Entity _ownerEntity)
	{
		base.OnInit(_world, _ownerEntity);
		mCombatActor = PawnUtil.GetCombatActor<CombatActorCompositeOrgan>(_ownerEntity);
	}

	protected override void OnShutdown()
	{
		mCombatActor = null;
		base.OnShutdown();
	}
}
