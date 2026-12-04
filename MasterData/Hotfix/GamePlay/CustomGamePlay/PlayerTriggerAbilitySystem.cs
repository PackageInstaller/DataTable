using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class PlayerTriggerAbilitySystem : PreExecuteSystemBase<Game>
{
	public PlayerTriggerAbilitySystem()
		: base((IMatcher)null)
	{
		m_Matcher = Matcher.AllOfTags(3, 35);
	}

	public override void PreExecute()
	{
		World world = GetWorld();
		Entity[] entities = m_Context.GetEntities(m_Matcher);
		foreach (Entity entity in entities)
		{
			PlayerInputComponent component = entity.GetComponent<PlayerInputComponent, Game>();
			Entity currentRoleEntity = PawnUtil.GetCurrentRoleEntity(world, entity);
			if (currentRoleEntity != null && !PawnUtil.IsDead(currentRoleEntity))
			{
				Entity currentWeaponEntity = PawnUtil.GetCurrentWeaponEntity(currentRoleEntity, world);
				if (currentWeaponEntity != null)
				{
					PawnUtil.CheckEntitySpecialMove(world, currentRoleEntity, currentWeaponEntity, component);
				}
			}
		}
	}
}
