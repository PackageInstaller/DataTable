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

	public override bool _0024hIC()
	{
		if (!base._0024hIC())
		{
			return false;
		}
		_0024LL = m_owner._0024uNC();
		_0024tX();
		return true;
	}

	public new LogicEventCategory _0024ZkC()
	{
		return LogicEventCategory.LogicEventCategory_Battle;
	}

	public new void _0024aKC(LogicEvent _1)
	{
		if (_1.m_eventId != LogicEventIDDefine.LogicEventIDDefine_BattleStart && _1.m_eventId == LogicEventIDDefine.LogicEventIDDefine_BattleTurnEnd)
		{
			_0024xLC();
		}
	}

	private void _0024tX()
	{
		foreach (ActorSkillBase skill in m_skills)
		{
			ConfigDataFaBaoSkillInfo configDataFaBaoSkillInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoSkillInfo(skill._0024AoC());
			if (configDataFaBaoSkillInfo == null)
			{
				DebugUtility._0024Pdb("No fabao skill config for:{0}", skill._0024AoC());
			}
			else if (configDataFaBaoSkillInfo.InitialSkillCD > 0)
			{
				skill._0024coC(configDataFaBaoSkillInfo.InitialSkillCD);
			}
		}
	}

	public override bool _0024AdC(int _1, out int _1, List<int> _1 = null)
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
		if (!base._0024AdC(_1, out _1, _1))
		{
			return false;
		}
		BattleTeamBase battleTeamBase = _0024LL._0024KbC();
		if (battleTeamBase._0024UPC() > 0)
		{
			_1 = 1097;
			return false;
		}
		if (battleTeamBase._0024wPC() < battleTeamBase._0024VPC(_1))
		{
			_1 = 1098;
			return false;
		}
		return true;
	}
}
