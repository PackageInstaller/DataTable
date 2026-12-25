using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompSkill4FaBao : BattleActorCompSkill4Char, ILogicEventListener
{
	private IBattleActorCompBasicCtx _0024mL;

	public BattleActorCompSkill4FaBao(IBattleActorCompOwner p1)
		: base(p1)
	{
	}

	public override bool _0024coC()
	{
		if (!base._0024coC())
		{
			return false;
		}
		_0024mL = m_owner._0024PtC();
		_0024vX();
		return true;
	}

	public new LogicEventCategory _0024UPC()
	{
		return LogicEventCategory.LogicEventCategory_Battle;
	}

	public new void _0024vPC(LogicEvent p1)
	{
		if (p1.m_eventId != LogicEventIDDefine.LogicEventIDDefine_BattleStart && p1.m_eventId == LogicEventIDDefine.LogicEventIDDefine_BattleTurnEnd)
		{
			_0024srC();
		}
	}

	private void _0024vX()
	{
		foreach (ActorSkillBase skill in m_skills)
		{
			ConfigDataFaBaoSkillInfo configDataFaBaoSkillInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoSkillInfo(skill._0024wtC());
			if (configDataFaBaoSkillInfo == null)
			{
				DebugUtility._0024WDb("No fabao skill config for:{0}", skill._0024wtC());
			}
			else if (configDataFaBaoSkillInfo.InitialSkillCD > 0)
			{
				skill._0024XtC(configDataFaBaoSkillInfo.InitialSkillCD);
			}
		}
	}

	public override bool _0024siC(int p1, out int p2, List<int> p3 = null)
	{
		if (ConfigDataLoader.Instance.GetConfigDataFaBaoSkillInfo(p1) == null)
		{
			p2 = 1096;
			return false;
		}
		if (BattleAutoCastSkillManager.IsInAutoPlaying())
		{
			p2 = 0;
			return true;
		}
		if (!base._0024siC(p1, out p2, p3))
		{
			return false;
		}
		BattleTeamBase battleTeamBase = _0024mL._0024cGC();
		if (battleTeamBase._0024SvC() > 0)
		{
			p2 = 1097;
			return false;
		}
		if (battleTeamBase._0024uvC() < battleTeamBase._0024TvC(p1))
		{
			p2 = 1098;
			return false;
		}
		return true;
	}
}
