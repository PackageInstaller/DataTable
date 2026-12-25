using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondInNAttRange : ActorBufActiveCondWithActionCtx
{
	private readonly bool _0024NG;

	public ActorBufActiveCondInNAttRange(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
		_0024NG = p1.CondParam1 != 0;
	}

	public override bool _0024clC(ActorBufBase p1)
	{
		if (!base._0024clC(p1))
		{
			return false;
		}
		ActorSkillBase activeSkill = _0024tj().ActiveSkill;
		if (activeSkill == null)
		{
			return false;
		}
		BattleActorBase battleActorBase = null;
		if (activeSkill._0024WtC() != p1._0024al())
		{
			battleActorBase = activeSkill._0024WtC();
			ActorSkillBase actorSkillBase = p1._0024al()._0024MJC();
			if (actorSkillBase == null)
			{
				return false;
			}
			bool flag = false;
			BattleActorBase battleActorBase2 = p1._0024al();
			BattleActorChar battleActorChar = p1._0024El()._0024Lgd();
			BattleActorChar battleActorChar2 = activeSkill._0024qDA();
			if (battleActorChar == p1._0024al() && battleActorChar2 != null)
			{
				battleActorBase2 = battleActorChar2;
				flag = true;
			}
			List<BattleGridInfo4Select> list = actorSkillBase._0024juC(battleActorBase2._0024oGC());
			bool flag2 = false;
			foreach (BattleGridInfo4Select item in list)
			{
				if (item.m_selectable)
				{
					if (battleActorBase._0024CI(item.m_battleGrid))
					{
						flag2 = true;
						break;
					}
				}
				else if (item.m_battleGrid != null && item.m_battleGrid._0024JH() != null && item.m_battleGrid._0024JH() != p1._0024al())
				{
					int p2 = 0;
					actorSkillBase._0024BCA(item.m_battleGrid, null, out p2, p4: true);
					p1._0024El()._0024Nfd($"ActorBufActiveCondInNAttRange errCode={p2} grid={item.m_battleGrid}");
				}
			}
			if (flag)
			{
				string p3 = $"ActorBufActiveCondInNAttRange checktgt={battleActorBase._0024wgC()} checkposchr={battleActorBase2._0024wgC()} cooperateTarget={battleActorChar2._0024wgC()} owner={p1._0024al()._0024wgC()} checktgtLocation={battleActorBase._0024GGC()} checkposchrLocation={battleActorBase2._0024GGC()} OwnerLocation={p1._0024al()._0024GGC()} skillId={actorSkillBase._0024wtC()} skillForm={actorSkillBase._0024HEA()} inAttackRange={flag2} \r\n";
				p1._0024El()._0024Nfd(p3);
			}
			if (!_0024NG)
			{
				return !flag2;
			}
			return flag2;
		}
		return true;
	}

	public override void _0024dlC(ActorBufBase p1)
	{
		ActorSkillBase activeSkill = _0024tj().ActiveSkill;
		if (activeSkill == null)
		{
			p1._0024El()._0024Nfd("ActorBufActiveCondInNAttRange activeSkill is null");
		}
		else if (activeSkill._0024WtC() != p1._0024al())
		{
			BattleActorBase battleActorBase = activeSkill._0024WtC();
			ActorSkillBase actorSkillBase = p1._0024al()._0024MJC();
			if (actorSkillBase != null)
			{
				BattleActorBase battleActorBase2 = p1._0024al();
				BattleActorChar battleActorChar = p1._0024El()._0024Lgd();
				BattleActorChar battleActorChar2 = activeSkill._0024qDA();
				if (battleActorChar == p1._0024al() && battleActorChar2 != null)
				{
					battleActorBase2 = battleActorChar2;
				}
				List<BattleGridInfo4Select> list = actorSkillBase._0024juC(battleActorBase2._0024oGC());
				p1._0024El()._0024Nfd($"ActorBufActiveCondInNAttRange targetSkill={actorSkillBase._0024wtC()} currGrid={battleActorBase2._0024oGC()} info4SelectsCount={list.Count} checktgt={battleActorBase._0024wgC()} checktgtGrid={battleActorBase._0024oGC()}");
				{
					foreach (BattleGridInfo4Select item in list)
					{
						BattleGrid battleGrid = item.m_battleGrid;
						if (battleGrid != null)
						{
							p1._0024El()._0024Nfd($"ActorBufActiveCondInNAttRange info4Select selectable={item.m_selectable} battleGrid={battleGrid} isEdgeGrid={battleGrid._0024kH()} ");
							if (!item.m_selectable && item.m_battleGrid._0024JH() != null && item.m_battleGrid._0024JH() != p1._0024al())
							{
								int p2 = 0;
								actorSkillBase._0024BCA(item.m_battleGrid, null, out p2, p4: true);
								p1._0024El()._0024Nfd($"ActorBufActiveCondInNAttRange errCode={p2}");
							}
						}
					}
					return;
				}
			}
			p1._0024El()._0024Nfd("ActorBufActiveCondInNAttRange targetSkill is null");
		}
		else
		{
			p1._0024El()._0024Nfd("ActorBufActiveCondInNAttRange activeSkill.GetOwner() == buf.GetOwner()");
		}
	}
}
