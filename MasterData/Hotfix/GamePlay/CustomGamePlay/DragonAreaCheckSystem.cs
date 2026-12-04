using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class DragonAreaCheckSystem : ExecuteSystemBase<Game>
{
	private HashSet<uint> m_InAreaEntityLst = new HashSet<uint>();

	private HashSet<uint> toRemove = new HashSet<uint>();

	public DragonAreaCheckSystem()
		: base((IMatcher)null)
	{
		m_Matcher = Matcher.AllOfTags(1009);
	}

	private void ClearInAreaEntityLst()
	{
		World world = GetWorld();
		if (m_InAreaEntityLst.Count == 0)
		{
			return;
		}
		foreach (uint item in m_InAreaEntityLst)
		{
			world.GetEntity(item)?.RemoveTag(61);
		}
		m_InAreaEntityLst.Clear();
	}

	public override void Execute()
	{
		World world = GetWorld();
		DragonAreaStateComponent singletonComponent = world.GetSingletonComponent<DragonAreaStateComponent>();
		if (singletonComponent.TeamNum == 0)
		{
			BaseGameModeConfigData curModeConfigData = GameConfigManager.GetCurModeConfigData(world);
			singletonComponent.InitTeam(world, curModeConfigData.GroupIDs);
		}
		singletonComponent.ResetTeam();
		bool flag = false;
		Entity[] entities = m_Context.GetGroup(m_Matcher).GetEntities();
		foreach (Entity entity in entities)
		{
			InteractModelDataComponent component = entity.GetComponent<InteractModelDataComponent, Game>();
			if (component == null || component.InstanceXls == null || (component.InstanceXls.SubType != 20 && component.InstanceXls.SubType != 21))
			{
				continue;
			}
			BoundaryListenerComponent component2 = entity.GetComponent<BoundaryListenerComponent, Game>();
			toRemove.Clear();
			foreach (uint item in m_InAreaEntityLst)
			{
				if (!component2.InBoundaryList.Contains(item))
				{
					toRemove.Add(item);
				}
			}
			foreach (uint item2 in toRemove)
			{
				world.GetEntity(item2)?.RemoveTag(61);
				m_InAreaEntityLst.Remove(item2);
			}
			foreach (uint inBoundary in component2.InBoundaryList)
			{
				Entity entity2 = world.GetEntity(inBoundary);
				if (entity2 == null)
				{
					continue;
				}
				if (!m_InAreaEntityLst.Contains(inBoundary))
				{
					if (!entity2.HasTag(61))
					{
						entity2.AddTag(61);
					}
					m_InAreaEntityLst.Add(inBoundary);
				}
				if (PawnUtil.IsRole(entity2) && !PawnUtil.IsDead(entity2))
				{
					CombatActor combatActor = PawnUtil.GetCombatActor(entity2);
					if (combatActor != null)
					{
						int index = (int)((combatActor as ITeamAgentGetter).GetTeamGroupID() - 1);
						singletonComponent.TeamNumList.get_Item(index)++;
					}
				}
			}
			flag = true;
			break;
		}
		if (!flag)
		{
			ClearInAreaEntityLst();
		}
	}
}
