using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompSkill4FaBao : BattleActorCompSkill4Char, ILogicEventListener
{
	private IBattleActorCompBasicCtx _0024LL;

	public BattleActorCompSkill4FaBao(IBattleActorCompOwner _1)
		: base(_1)
	{
	}

	public override bool _0024DnC()
	{
		if (!base._0024DnC())
		{
			return false;
		}
		_0024LL = m_owner._0024rsC();
		_0024SX();
		return true;
	}

	public new LogicEventCategory _0024wOC()
	{
		return LogicEventCategory.LogicEventCategory_Battle;
	}

	public new void _0024WOC(LogicEvent _1)
	{
		if (_1.m_eventId != LogicEventIDDefine.LogicEventIDDefine_BattleStart && _1.m_eventId == LogicEventIDDefine.LogicEventIDDefine_BattleTurnEnd)
		{
			_0024TqC();
		}
	}

	private void _0024SX()
	{
		foreach (ActorSkillBase skill in m_skills)
		{
			ConfigDataFaBaoSkillInfo configDataFaBaoSkillInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoSkillInfo(skill._0024XsC());
			if (configDataFaBaoSkillInfo == null)
			{
				DebugUtility._0024rdb("No fabao skill config for:{0}", skill._0024XsC());
			}
			else if (configDataFaBaoSkillInfo.InitialSkillCD > 0)
			{
				skill._0024zsC(configDataFaBaoSkillInfo.InitialSkillCD);
			}
		}
	}

	public override bool _0024whC(int _1, out int _1, List<int> _1 = null)
	{
		if (ConfigDataLoader.Instance.GetConfigDataFaBaoSkillInfo(_1) == null)
		{
			_1 = 1096;
			return false;
		}
		if (BattleAutoCastSkillManager.IsInAutoPlaying())
		{
			_1 = 0;
			return true;
		}
		if (!base._0024whC(_1, out _1, _1))
		{
			return false;
		}
		BattleTeamBase battleTeamBase = _0024LL._0024GFC();
		if (battleTeamBase._0024suC() > 0)
		{
			_1 = 1097;
			return false;
		}
		if (battleTeamBase._0024TuC() < battleTeamBase._0024tuC(_1))
		{
			_1 = 1098;
			return false;
		}
		return true;
	}
}
