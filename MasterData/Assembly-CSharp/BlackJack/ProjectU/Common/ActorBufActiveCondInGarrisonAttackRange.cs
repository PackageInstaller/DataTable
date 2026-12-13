using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondInGarrisonAttackRange : ActorBufActiveCondWithActionCtx
{
	protected int m_bufFindType;

	protected readonly List<BattleGrid> m_checkGrids = new List<BattleGrid>();

	public ActorBufActiveCondInGarrisonAttackRange(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
		m_bufFindType = _1.CondParam1;
	}

	public override bool _0024EkC(ActorBufBase _1)
	{
		if (!base._0024EkC(_1))
		{
			return false;
		}
		ActorSkillBase activeSkill = _0024tj().ActiveSkill;
		if (activeSkill == null)
		{
			return false;
		}
		BattleGrid battleGrid = activeSkill._0024yeA();
		if (battleGrid == null)
		{
			return false;
		}
		BattleActorChar battleActorChar = ((m_bufFindType == 2) ? _1._0024bl() : _1._0024al());
		if (battleActorChar == null)
		{
			return false;
		}
		m_checkGrids.Clear();
		foreach (BattleActorBase item in activeSkill._0024XeA())
		{
			if (!(item is BattleActorChar battleActorChar2) || battleActorChar2._0024MFC() || battleActorChar2._0024ojC())
			{
				continue;
			}
			BattleGrid battleGrid2 = item._0024SFC();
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
		foreach (ActorBufDamageByFixedLocationAfterOtherCastSkill item2 in battleActorChar._0024sgC<ActorBufDamageByFixedLocationAfterOtherCastSkill>(BufFuncType.BufFuncType_DamageByFixedLocationAfterOtherCastSkill))
		{
			if (item2._0024WM(m_checkGrids))
			{
				return true;
			}
		}
		return false;
	}
}
