#define LOG_WARNING
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class ServerAntiCheatSystem : ExecuteSystemBase<Game>
{
	private World _world;

	private IMatcher playerInputMatcher = CommonMatcher.AllRealPawnMatcher;

	protected override uint ExecuteFrameInterval => 2u;

	public void OnReceiveFireCommand(World world, Entity playerEntity, Entity weaponEntity)
	{
		if (!WeaponStateUtil.AmmoColdTimeCanFire(world, playerEntity, weaponEntity))
		{
			Log.Warning($"[Server] Player {playerEntity.ID} sent an invalid fire command for weapon {weaponEntity.ID}. Rejected.");
			ServerPlayerAntiCheatStateComponent component = playerEntity.GetComponent<ServerPlayerAntiCheatStateComponent>();
			component.InvalidFireAttempts++;
			_ = component.InvalidFireAttempts;
			_ = 10;
		}
	}

	public ServerAntiCheatSystem()
		: base((IMatcher)null)
	{
		_world = GetWorld();
	}

	public override void Execute()
	{
		if (_world == null)
		{
			_world = GetWorld();
		}
		m_LastExecuteFrame = _world.CommandFrame;
		Entity[] entities = m_Context.GetEntities(playerInputMatcher);
		foreach (Entity entity in entities)
		{
			if (!entity.HasComponent<ServerPlayerAntiCheatStateComponent>())
			{
				entity.AddComponent<ServerPlayerAntiCheatStateComponent>(1);
			}
			entity.GetComponent<ServerPlayerAntiCheatStateComponent, Game>();
			entity.GetComponent<PlayerInputComponent, Game>();
			Entity currentRoleEntity = PawnUtil.GetCurrentRoleEntity(_world, entity);
			VelocityComponent velocityComponent = currentRoleEntity?.GetComponent<VelocityComponent, Game>();
			AdditiveMovementComponent additiveMovementComponent = currentRoleEntity?.GetComponent<AdditiveMovementComponent, Game>();
			currentRoleEntity?.GetComponent<TransformPositionComponent, Game>();
			if (velocityComponent != null && additiveMovementComponent != null)
			{
				_ = entity.ID;
			}
		}
	}
}
