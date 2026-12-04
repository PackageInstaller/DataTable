using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

public class AIBotSystem : ExecuteSystemBase<Game>, IInitializeSystem, ISystem
{
	public float outOfDateTime = 3f;

	private HashSet<uint> botList;

	private IMatcher roleMatcher;

	public AIBotSystem()
		: base((IMatcher)null)
	{
		botList = new HashSet<uint>();
		roleMatcher = Matcher.AllOfTags(1001, 46).NoneOfTags(17);
	}

	public void Initialize()
	{
		m_Matcher = Matcher<Game>.AllOf<BotTagComponent>().AnyOfTags(46);
	}

	public override void Execute()
	{
		botList.Clear();
		World world = GetWorld();
		Entity[] entities = m_Context.GetGroup(m_Matcher).GetEntities();
		foreach (Entity entity in entities)
		{
			List<AIBotEvent> botEvents = entity.GetComponent<BotTagComponent>().botEvents;
			if (PawnUtil.IsDead(entity))
			{
				botEvents.Clear();
				continue;
			}
			for (int num = botEvents.Count - 1; num >= 0; num--)
			{
				if ((float)(world.CommandFrame - botEvents[num].commandFrame) * world.ConstantCommandFrameInterval > outOfDateTime)
				{
					botEvents.RemoveRange(0, num + 1);
					break;
				}
			}
			if (PawnUtil.IsAlive(entity))
			{
				botList.Add(entity.ID);
			}
		}
		if (botList.Count <= 0)
		{
			return;
		}
		Entity[] entities2 = m_Context.GetGroup(roleMatcher).GetEntities();
		foreach (uint bot in botList)
		{
			Entity entity2 = world.GetEntity(bot);
			if (PawnUtil.IsDead(entity2))
			{
				continue;
			}
			float3 logicPosition = entity2.GetComponent<TransformPositionComponent, Game>().LogicPosition;
			RoleAvatarInfoComponent component = entity2.GetComponent<RoleAvatarInfoComponent, Game>();
			float num2 = 0f;
			float num3 = 0f;
			if (component != null)
			{
				AiRoleAttrTableInterface iConfigData = GameConfigManager.GetIConfigData<AiRoleAttrTableInterface>(world);
				num2 = iConfigData.GetAIStepSenseRange(component.AiId);
				num3 = iConfigData.GetAIFireSenseRange(component.AiId);
			}
			entities = entities2;
			foreach (Entity entity3 in entities)
			{
				if (!TeamUtils.IsTeamMate(entity3, entity2))
				{
					float3 logicPosition2 = entity3.GetComponent<TransformPositionComponent, Game>().LogicPosition;
					float num4 = math.length(logicPosition - logicPosition2);
					if (num4 < num2 && IsWalking(entity3))
					{
						entity2.GetComponent<BotTagComponent, Game>()?.AddBotEvent(new AIBotEvent
						{
							type = AIBotEventType.StepSense,
							sender = entity3.ID,
							position = logicPosition2,
							commandFrame = world.CommandFrame
						});
					}
					if (num4 < num3 && IsFiring(world, entity3))
					{
						entity2.GetComponent<BotTagComponent, Game>()?.AddBotEvent(new AIBotEvent
						{
							type = AIBotEventType.FireSense,
							sender = entity3.ID,
							position = logicPosition2,
							commandFrame = world.CommandFrame
						});
					}
				}
			}
		}
	}

	private bool IsWalking(Entity entity)
	{
		MovementFSMComponent component = entity.GetComponent<MovementFSMComponent, Game>();
		if (component != null && (component.MoveState == EMoveState.Walk || component.MoveState == EMoveState.Jump))
		{
			return true;
		}
		return false;
	}

	private bool IsFiring(World world, Entity entity)
	{
		PlayerWeaponComponent component = entity.GetComponent<PlayerWeaponComponent, Game>();
		if (component != null && component.WeaponEntityIds.Count > 0)
		{
			uint id = component.WeaponEntityIds.get_Item(0);
			Entity entity2 = world.GetEntity(id);
			if (entity2 != null && entity2.GetComponent<WeaponFSMComponent, Game>().CurrentBaseState == 5)
			{
				return true;
			}
		}
		return false;
	}
}
