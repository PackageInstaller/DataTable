using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class CombatOBPlayerEntityFactory : BasePlayerPawnFactory
{
	public CombatOBPlayerEntityFactory()
	{
		SpawnParametersType = typeof(OBPlayerSpawnParameters);
	}

	protected override void OnInitComponent_Common(World world, Entity entity)
	{
		base.OnInitComponent_Common(world, entity);
		entity.AddTag(4);
	}

	protected override void InitEntityFullArchetype()
	{
		EntityArchetype = EntityTypeNameToArchetype("OB");
	}

	protected override void OnInitComponent_Authority(World world, Entity entity)
	{
		base.OnInitComponent_Authority(world, entity);
	}

	protected override void OnInitComponent_OnlyServer(World world, Entity entity)
	{
		base.OnInitComponent_OnlyServer(world, entity);
	}

	protected override void OnInitComponent_OnlyClient(World world, Entity entity)
	{
		base.OnInitComponent_OnlyClient(world, entity);
		entity.HasTag(1);
	}

	protected override void OnClientInitReplicationNetRole(World world, Entity entity)
	{
		if (IsEntityReplicated(entity))
		{
			entity.GetComponent<ENetRoleComponent, Game>().NetRoleType = ENetRoleType.kRoleSimulateProxy;
		}
	}
}
