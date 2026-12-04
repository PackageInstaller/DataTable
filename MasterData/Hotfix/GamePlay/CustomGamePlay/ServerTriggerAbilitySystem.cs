#define LOG_PUBLISH
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class ServerTriggerAbilitySystem : PreExecuteSystemBase<Game>
{
	public ServerTriggerAbilitySystem()
		: base((IMatcher)null)
	{
		m_Matcher = CommonMatcher.AllPawnNotOBMatcher;
	}

	public override void PreExecute()
	{
		World world = GetWorld();
		Entity[] entities = m_Context.GetEntities(m_Matcher);
		foreach (Entity entity in entities)
		{
			PlayerInputComponent component = entity.GetComponent<PlayerInputComponent, Game>();
			if (component == null)
			{
				continue;
			}
			Entity currentRoleEntity = PawnUtil.GetCurrentRoleEntity(world, entity);
			if (currentRoleEntity == null)
			{
				continue;
			}
			foreach (uint skillFPredictionKey in component.SkillFPredictionKeys)
			{
				FPredictionKey fPredictionKey = skillFPredictionKey;
				bool flag = false;
				EAbilitySlotType slot = (EAbilitySlotType)fPredictionKey.Slot;
				if (slot != EAbilitySlotType.Dash && slot == EAbilitySlotType.BigSkill)
				{
					if (world.IsRunningDedicatedServer() || world.IsStandalone)
					{
						flag = true;
					}
					else
					{
						Log.Error("[ServerTriggerAbilitySystem] canTriggerAbility false");
					}
				}
				else
				{
					flag = true;
				}
				if (flag)
				{
					AbilityUtils.TryHandlePredictionKey_Server(world, currentRoleEntity.ID, skillFPredictionKey);
				}
			}
		}
	}
}
