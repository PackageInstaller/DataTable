using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufTeleportOpponentsNearSelfAfterCastSkill(int _1, ConfigDataActorBufInfo _1, int _1, int _1) : ActorBufTriggerable(_1, _1, _1, _1)
{
	private readonly List<BattleActorBase> _0024Lj = new List<BattleActorBase>();

	protected override void _0024LFC()
	{
		List<BattleGrid> list = SkillFormHelper._0024Ay(_0024au(), m_owner._0024WbC(), m_owner._0024PbC(), _0024Au()) as List<BattleGrid>;
		foreach (BattleActorBase item in _0024ZT())
		{
			if (!(item is BattleActorChar battleActorChar) || battleActorChar._0024LI() || battleActorChar._0024FcC(FightLogicFlag.FightLogicFlag_BanTeleportNegative) || (!BattleTeamTypeRelationship._0024FyA(m_owner, battleActorChar) && item._0024FcC(FightLogicFlag.FightLogicFlag_BanEnemyTeleport)))
			{
				continue;
			}
			int num = _0024au()._0024NAd(list.Count);
			for (int i = 0; i < list.Count; i++)
			{
				int num2 = i + num;
				if (num2 >= list.Count)
				{
					num2 -= list.Count;
				}
				BattleGrid battleGrid = list.get_Item(num2);
				if (battleGrid._0024fH(battleActorChar) && battleGrid._0024jH() == null)
				{
					BattlePassiveMoveHelper._0024Zcb(_0024au(), battleActorChar, battleGrid, false, false);
					break;
				}
			}
		}
	}

	private IEnumerable<BattleActorBase> _0024ZT()
	{
		_0024Lj.Clear();
		ActorSkillBase activeSkill = _0024El()._0024SYC().ActiveSkill;
		if (activeSkill != null)
		{
			if (activeSkill._0024boC() == m_owner)
			{
				_0024Lj.AddRange(activeSkill._0024ZeA());
			}
			else
			{
				_0024Lj.Add(activeSkill._0024boC());
			}
		}
		return _0024Lj;
	}

	private IBattleActorEnv _0024au()
	{
		return ((IBattleActorCompOwner)m_owner)._0024tNC();
	}

	private int _0024Au()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}
}
