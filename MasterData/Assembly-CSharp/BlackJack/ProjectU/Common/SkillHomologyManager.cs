using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SkillHomologyManager
{
	private readonly BattleActorChar _0024Pn;

	protected readonly ISkillEnv m_skillEnv;

	public SkillHomologyManager(BattleActorChar _1, ISkillEnv _1)
	{
		_0024Pn = _1;
		m_skillEnv = _1;
	}

	public List<ActorSkillBase> _0024hY(int _1)
	{
		return ActorSkillFactory._0024yfA(_1, m_skillEnv);
	}

	private bool _0024HY(int _1, int _1)
	{
		int homologySkillParentIdByChildId = ConfigDataLoader.Instance.GetHomologySkillParentIdByChildId(_1);
		int homologySkillParentIdByChildId2 = ConfigDataLoader.Instance.GetHomologySkillParentIdByChildId(_1);
		return homologySkillParentIdByChildId == homologySkillParentIdByChildId2;
	}

	private void _0024iY(ISkill _1, int _1, bool _1)
	{
		if (_1 is ActorSkillBase actorSkillBase)
		{
			actorSkillBase._0024zsC(_1);
			actorSkillBase._0024YcA(_1);
		}
	}

	public void _0024IY(ISkill _1, LogicEvent _1)
	{
		if (ConfigDataLoader.Instance.IsHomologySkillChildId(_1._0024XsC()) && _1.m_eventId == LogicEventIDDefine.LogicEventIDDefine_HomologySyncBrotherSkillCd)
		{
			LogicEventHomologySyncBrotherSkillCd logicEventHomologySyncBrotherSkillCd = _1 as LogicEventHomologySyncBrotherSkillCd;
			if (logicEventHomologySyncBrotherSkillCd.SkillId != _1._0024XsC() && _0024HY(logicEventHomologySyncBrotherSkillCd.SkillId, _1._0024XsC()))
			{
				_0024iY(_1, logicEventHomologySyncBrotherSkillCd.Cd, logicEventHomologySyncBrotherSkillCd.IsImmuneRemoveCdOnActionExec);
			}
		}
	}

	public void _0024jY(ISkill _1, Func<int, ActorSkillBase> _1, ISkill _1)
	{
		int num = _1._0024XsC();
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
		if (!ConfigDataLoader.Instance.IsHomologySkillChildId(_1._0024XsC()))
		{
			num2 = _1._0024YsC();
		}
		foreach (int item in homologySkillChildIdsByParentId)
		{
			if (item == num)
			{
				continue;
			}
			ActorSkillBase actorSkillBase = _1(item);
			if (actorSkillBase != null)
			{
				if (num2.HasValue)
				{
					int value = num2.Value;
					_0024iY(_1, value, actorSkillBase._0024BCA());
					_0024iY(actorSkillBase, value, actorSkillBase._0024BCA());
				}
				else
				{
					_0024iY(_1, actorSkillBase._0024YsC(), actorSkillBase._0024BCA());
				}
				break;
			}
		}
	}

	public bool _0024JY(int _1, List<ActorSkillBase> _1)
	{
		List<int> homologySkillChildIdsByParentId = ConfigDataLoader.Instance.GetHomologySkillChildIdsByParentId(_1);
		if (homologySkillChildIdsByParentId == null || homologySkillChildIdsByParentId.Count == 0)
		{
			return false;
		}
		foreach (int skillId in homologySkillChildIdsByParentId)
		{
			if (_1.Exists((ActorSkillBase actorSkillBase) => actorSkillBase._0024XsC() == skillId))
			{
				return true;
			}
		}
		return false;
	}
}
