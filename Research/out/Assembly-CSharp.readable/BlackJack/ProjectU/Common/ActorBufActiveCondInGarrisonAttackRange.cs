using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondInGarrisonAttackRange : ActorBufActiveCondWithActionCtx
{
	protected int m_bufFindType;

	protected readonly List<BattleGrid> m_checkGrids = new List<BattleGrid>();

	public ActorBufActiveCondInGarrisonAttackRange(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
		m_bufFindType = p1.CondParam1;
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
		BattleGrid battleGrid = activeSkill._0024CEA();
		if (battleGrid == null)
		{
			return false;
		}
		BattleActorChar battleActorChar = ((m_bufFindType == 2) ? p1._0024bl() : p1._0024al());
		if (battleActorChar == null)
		{
			return false;
		}
		m_checkGrids.Clear();
		foreach (BattleActorBase item in activeSkill._0024cEA())
		{
			if (!(item is BattleActorChar battleActorChar2) || battleActorChar2._0024iGC() || battleActorChar2._0024kkC())
			{
				continue;
			}
			BattleGrid battleGrid2 = item._0024oGC();
			if (battleGrid2 != null)
			{
				m_checkGrids.Add(battleGrid2);
				if (battleActorChar2._0024LI())
				{
					m_checkGrids.AddRange(battleGrid2._0024LH());
				}
			}
		}
		if (!m_checkGrids.Contains(battleGrid))
		{
			m_checkGrids.Add(battleGrid);
		}
		foreach (ActorBufDamageByFixedLocationAfterOtherCastSkill item2 in battleActorChar._0024ohC<ActorBufDamageByFixedLocationAfterOtherCastSkill>(BufFuncType.BufFuncType_DamageByFixedLocationAfterOtherCastSkill))
		{
			if (item2._0024WM(m_checkGrids))
			{
				return true;
			}
		}
		return false;
	}
}
