using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SkillHomologyManager
{
	private readonly BattleActorChar _0024un;

	protected readonly ISkillEnv m_skillEnv;

	public SkillHomologyManager(BattleActorChar _1, ISkillEnv _1)
	{
		_0024un = _1;
		m_skillEnv = _1;
	}

	public List<ActorSkillBase> _0024IY(int _1)
	{
		return ActorSkillFactory._0024aFA(_1, m_skillEnv);
	}

	private bool _0024jY(int _1, int _1)
	{
		int homologySkillParentIdByChildId = ConfigDataLoader.Instance.GetHomologySkillParentIdByChildId(_1);
		int homologySkillParentIdByChildId2 = ConfigDataLoader.Instance.GetHomologySkillParentIdByChildId(_1);
		return homologySkillParentIdByChildId == homologySkillParentIdByChildId2;
	}

	private void _0024JY(ISkill _1, int _1, bool _1)
	{
		if (_1 is ActorSkillBase actorSkillBase)
		{
			actorSkillBase._0024coC(_1);
			actorSkillBase._0024bCA(_1);
		}
	}

	public void _0024kY(ISkill _1, LogicEvent _1)
	{
		if (ConfigDataLoader.Instance.IsHomologySkillChildId(_1._0024AoC()) && _1.m_eventId == LogicEventIDDefine.LogicEventIDDefine_HomologySyncBrotherSkillCd)
		{
			LogicEventHomologySyncBrotherSkillCd logicEventHomologySyncBrotherSkillCd = _1 as LogicEventHomologySyncBrotherSkillCd;
			if (logicEventHomologySyncBrotherSkillCd.SkillId != _1._0024AoC() && _0024jY(logicEventHomologySyncBrotherSkillCd.SkillId, _1._0024AoC()))
			{
				_0024JY(_1, logicEventHomologySyncBrotherSkillCd.Cd, logicEventHomologySyncBrotherSkillCd.IsImmuneRemoveCdOnActionExec);
			}
		}
	}

	public void _0024KY(ISkill _1, Func<int, ActorSkillBase> _1, ISkill _1)
	{
		int num = _1._0024AoC();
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
		if (!ConfigDataLoader.Instance.IsHomologySkillChildId(_1._0024AoC()))
		{
			num2 = _1._0024BoC();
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
					_0024JY(_1, value, actorSkillBase._0024eCA());
					_0024JY(actorSkillBase, value, actorSkillBase._0024eCA());
				}
				else
				{
					_0024JY(_1, actorSkillBase._0024BoC(), actorSkillBase._0024eCA());
				}
				break;
			}
		}
	}

	public bool _0024lY(int _1, List<ActorSkillBase> _1)
	{
		List<int> homologySkillChildIdsByParentId = ConfigDataLoader.Instance.GetHomologySkillChildIdsByParentId(_1);
		if (homologySkillChildIdsByParentId == null || homologySkillChildIdsByParentId.Count == 0)
		{
			return false;
		}
		foreach (int skillId in homologySkillChildIdsByParentId)
		{
			if (_1.Exists((ActorSkillBase actorSkillBase) => actorSkillBase._0024AoC() == skillId))
			{
				return true;
			}
		}
		return false;
	}
}
