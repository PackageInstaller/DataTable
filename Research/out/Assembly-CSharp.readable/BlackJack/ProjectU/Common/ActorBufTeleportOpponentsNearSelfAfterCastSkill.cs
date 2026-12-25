using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufTeleportOpponentsNearSelfAfterCastSkill(int p1, ConfigDataActorBufInfo p2, int p3, int p4) : ActorBufTriggerable(p1, p2, p3, p4)
{
	private readonly List<BattleActorBase> _0024mj = new List<BattleActorBase>();

	protected override void _0024FlC()
	{
		List<BattleGrid> list = SkillFormHelper._0024Cy(_0024bu(), m_owner._0024oGC(), m_owner._0024hGC(), _0024Bu()) as List<BattleGrid>;
		foreach (BattleActorBase item in _0024Au())
		{
			if (!(item is BattleActorChar battleActorChar) || battleActorChar._0024LI() || battleActorChar._0024xhC(FightLogicFlag.FightLogicFlag_BanTeleportNegative) || (!BattleTeamTypeRelationship._0024bYA(m_owner, battleActorChar) && item._0024xhC(FightLogicFlag.FightLogicFlag_BanEnemyTeleport)))
			{
				continue;
			}
			int num = _0024bu()._0024Rgd(list.Count);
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
					BattlePassiveMoveHelper._0024gdb(_0024bu(), battleActorChar, battleGrid, p4: false, p5: false);
					break;
				}
			}
		}
	}

	private IEnumerable<BattleActorBase> _0024Au()
	{
		_0024mj.Clear();
		ActorSkillBase activeSkill = _0024El()._0024Wed().ActiveSkill;
		if (activeSkill != null)
		{
			if (activeSkill._0024WtC() == m_owner)
			{
				_0024mj.AddRange(activeSkill._0024cEA());
			}
			else
			{
				_0024mj.Add(activeSkill._0024WtC());
			}
		}
		return _0024mj;
	}

	private IBattleActorEnv _0024bu()
	{
		return ((IBattleActorCompOwner)m_owner)._0024OtC();
	}

	private int _0024Bu()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}
}
