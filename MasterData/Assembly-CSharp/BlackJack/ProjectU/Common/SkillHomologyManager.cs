using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SkillHomologyManager
{
	private readonly BattleActorChar _0024Un;

	protected readonly ISkillEnv m_skillEnv;

	public SkillHomologyManager(BattleActorChar p1, ISkillEnv p2)
	{
		_0024Un = p1;
		m_skillEnv = p2;
	}

	public List<ActorSkillBase> _0024lY(int p1)
	{
		return ActorSkillFactory._0024DFA(p1, m_skillEnv);
	}

	private bool _0024LY(int p1, int p2)
	{
		int homologySkillParentIdByChildId = ConfigDataLoader.Instance.GetHomologySkillParentIdByChildId(p1);
		int homologySkillParentIdByChildId2 = ConfigDataLoader.Instance.GetHomologySkillParentIdByChildId(p2);
		return homologySkillParentIdByChildId == homologySkillParentIdByChildId2;
	}

	private void _0024mY(ISkill p1, int p2, bool p3)
	{
		if (p1 is ActorSkillBase actorSkillBase)
		{
			actorSkillBase._0024XtC(p2);
			actorSkillBase._0024DCA(p3);
		}
	}

	public void _0024MY(ISkill p1, LogicEvent p2)
	{
		if (ConfigDataLoader.Instance.IsHomologySkillChildId(p1._0024wtC()) && p2.m_eventId == LogicEventIDDefine.LogicEventIDDefine_HomologySyncBrotherSkillCd)
		{
			LogicEventHomologySyncBrotherSkillCd logicEventHomologySyncBrotherSkillCd = p2 as LogicEventHomologySyncBrotherSkillCd;
			if (logicEventHomologySyncBrotherSkillCd.SkillId != p1._0024wtC() && _0024LY(logicEventHomologySyncBrotherSkillCd.SkillId, p1._0024wtC()))
			{
				_0024mY(p1, logicEventHomologySyncBrotherSkillCd.Cd, logicEventHomologySyncBrotherSkillCd.IsImmuneRemoveCdOnActionExec);
			}
		}
	}

	public void _0024nY(ISkill p1, Func<int, ActorSkillBase> p2, ISkill p3)
	{
		int num = p1._0024wtC();
		if (!ConfigDataLoader.Instance.IsHomologySkillChildId(num))
		{
			return;
		}
		int homologySkillParentIdByChildId = ConfigDataLoader.Instance.GetHomologySkillParentIdByChildId(num);
		List<int> homologySkillChildIdsByParentId = ConfigDataLoader.Instance.GetHomologySkillChildIdsByParentId(homologySkillParentIdByChildId);
		if (homologySkillChildIdsByParentId == null)
		{
			return;
		}
		int? num2 = null;
		if (!ConfigDataLoader.Instance.IsHomologySkillChildId(p3._0024wtC()))
		{
			num2 = p3._0024xtC();
		}
		foreach (int item in homologySkillChildIdsByParentId)
		{
			if (item == num)
			{
				continue;
			}
			ActorSkillBase actorSkillBase = p2(item);
			if (actorSkillBase != null)
			{
				if (num2.HasValue)
				{
					int value = num2.Value;
					_0024mY(p1, value, actorSkillBase._0024GCA());
					_0024mY(actorSkillBase, value, actorSkillBase._0024GCA());
				}
				else
				{
					_0024mY(p1, actorSkillBase._0024xtC(), actorSkillBase._0024GCA());
				}
				break;
			}
		}
	}

	public bool _0024NY(int p1, List<ActorSkillBase> p2)
	{
		List<int> homologySkillChildIdsByParentId = ConfigDataLoader.Instance.GetHomologySkillChildIdsByParentId(p1);
		if (homologySkillChildIdsByParentId == null || homologySkillChildIdsByParentId.Count == 0)
		{
			return false;
		}
		foreach (int skillId in homologySkillChildIdsByParentId)
		{
			if (p2.Exists((ActorSkillBase actorSkillBase) => actorSkillBase._0024wtC() == skillId))
			{
				return true;
			}
		}
		return false;
	}
}
