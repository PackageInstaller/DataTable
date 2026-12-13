using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufTeleportOpponentsNearSelfAfterCastSkill(int _1, ConfigDataActorBufInfo _1, int _1, int _1) : ActorBufTriggerable(_1, _1, _1, _1)
{
	private readonly List<BattleActorBase> _0024Lj = new List<BattleActorBase>();

	protected override void _0024ikC()
	{
		List<BattleGrid> list = SkillFormHelper._0024ay(_0024ZT(), m_owner._0024SFC(), m_owner._0024LFC(), _0024au()) as List<BattleGrid>;
		foreach (BattleActorBase item in _0024zT())
		{
			if (!(item is BattleActorChar battleActorChar) || battleActorChar._0024LI() || battleActorChar._0024bGC(FightLogicFlag.FightLogicFlag_BanTeleportNegative) || (!BattleTeamTypeRelationship._0024hyA(m_owner, battleActorChar) && item._0024bGC(FightLogicFlag.FightLogicFlag_BanEnemyTeleport)))
			{
				continue;
			}
			int num = _0024ZT()._0024Pfd(list.Count);
			for (int i = 0; i < list.Count; i++)
			{
				int num2 = i + num;
				if (num2 >= list.Count)
				{
					num2 -= list.Count;
				}
				BattleGrid battleGrid = list.get_Item(num2);
				if (battleGrid._0024FH(battleActorChar) && battleGrid._0024JH() == null)
				{
					BattlePassiveMoveHelper._0024bCb(_0024ZT(), battleActorChar, battleGrid, false, false);
					break;
				}
			}
		}
	}

	private IEnumerable<BattleActorBase> _0024zT()
	{
		_0024Lj.Clear();
		ActorSkillBase activeSkill = _0024El()._0024Udd().ActiveSkill;
		if (activeSkill != null)
		{
			if (activeSkill._0024ysC() == m_owner)
			{
				_0024Lj.AddRange(activeSkill._0024XeA());
			}
			else
			{
				_0024Lj.Add(activeSkill._0024ysC());
			}
		}
		return _0024Lj;
	}

	private IBattleActorEnv _0024ZT()
	{
		return ((IBattleActorCompOwner)m_owner)._0024qsC();
	}

	private int _0024au()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}
}
