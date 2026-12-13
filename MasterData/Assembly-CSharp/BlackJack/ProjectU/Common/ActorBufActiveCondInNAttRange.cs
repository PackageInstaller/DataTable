using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondInNAttRange : ActorBufActiveCondWithActionCtx
{
	private readonly bool _0024NG;

	public ActorBufActiveCondInNAttRange(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
		_0024NG = _1.CondParam1 != 0;
	}

	public override bool _0024iFC(ActorBufBase _1)
	{
		if (!base._0024iFC(_1))
		{
			return false;
		}
		ActorSkillBase activeSkill = _0024tj().ActiveSkill;
		if (activeSkill == null)
		{
			return false;
		}
		BattleActorBase battleActorBase = null;
		if (activeSkill._0024boC() != _1._0024al())
		{
			battleActorBase = activeSkill._0024boC();
			ActorSkillBase actorSkillBase = _1._0024al()._0024UeC();
			if (actorSkillBase == null)
			{
				return false;
			}
			bool flag = false;
			BattleActorBase battleActorBase2 = _1._0024al();
			BattleActorChar battleActorChar = _1._0024El()._0024HAd();
			BattleActorChar battleActorChar2 = activeSkill._0024NDA();
			if (battleActorChar == _1._0024al() && battleActorChar2 != null)
			{
				battleActorBase2 = battleActorChar2;
				flag = true;
			}
			List<BattleGridInfo4Select> list = actorSkillBase._0024MOC(battleActorBase2._0024WbC());
			bool flag2 = false;
			foreach (BattleGridInfo4Select item in list)
			{
				if (item.m_selectable)
				{
					if (battleActorBase._0024CI(item.m_battleGrid))
					{
						flag2 = true;
						break;
					}
				}
				else if (item.m_battleGrid != null && item.m_battleGrid._0024jH() != null && item.m_battleGrid._0024jH() != _1._0024al())
				{
					int _2 = 0;
					actorSkillBase._0024zcA(item.m_battleGrid, null, out _2, _1: true);
					_1._0024El()._0024JZC($"ActorBufActiveCondInNAttRange errCode={_2} grid={item.m_battleGrid}");
				}
			}
			if (flag)
			{
				string text = $"ActorBufActiveCondInNAttRange checktgt={battleActorBase._0024EbC()} checkposchr={battleActorBase2._0024EbC()} cooperateTarget={battleActorChar2._0024EbC()} owner={_1._0024al()._0024EbC()} checktgtLocation={battleActorBase._0024pbC()} checkposchrLocation={battleActorBase2._0024pbC()} OwnerLocation={_1._0024al()._0024pbC()} skillId={actorSkillBase._0024AoC()} skillForm={actorSkillBase._0024fEA()} inAttackRange={flag2} \r\n";
				_1._0024El()._0024JZC(text);
			}
			if (!_0024NG)
			{
				return !flag2;
			}
			return flag2;
		}
		return true;
	}

	public override void _0024jFC(ActorBufBase _1)
	{
		ActorSkillBase activeSkill = _0024tj().ActiveSkill;
		if (activeSkill == null)
		{
			_1._0024El()._0024JZC("ActorBufActiveCondInNAttRange activeSkill is null");
		}
		else if (activeSkill._0024boC() != _1._0024al())
		{
			BattleActorBase battleActorBase = activeSkill._0024boC();
			ActorSkillBase actorSkillBase = _1._0024al()._0024UeC();
			if (actorSkillBase != null)
			{
				BattleActorBase battleActorBase2 = _1._0024al();
				BattleActorChar battleActorChar = _1._0024El()._0024HAd();
				BattleActorChar battleActorChar2 = activeSkill._0024NDA();
				if (battleActorChar == _1._0024al() && battleActorChar2 != null)
				{
					battleActorBase2 = battleActorChar2;
				}
				List<BattleGridInfo4Select> list = actorSkillBase._0024MOC(battleActorBase2._0024WbC());
				_1._0024El()._0024JZC($"ActorBufActiveCondInNAttRange targetSkill={actorSkillBase._0024AoC()} currGrid={battleActorBase2._0024WbC()} info4SelectsCount={list.Count} checktgt={battleActorBase._0024EbC()} checktgtGrid={battleActorBase._0024WbC()}");
				{
					foreach (BattleGridInfo4Select item in list)
					{
						BattleGrid battleGrid = item.m_battleGrid;
						if (battleGrid != null)
						{
							_1._0024El()._0024JZC($"ActorBufActiveCondInNAttRange info4Select selectable={item.m_selectable} battleGrid={battleGrid} isEdgeGrid={battleGrid._0024JH()} ");
							if (!item.m_selectable && item.m_battleGrid._0024jH() != null && item.m_battleGrid._0024jH() != _1._0024al())
							{
								int _2 = 0;
								actorSkillBase._0024zcA(item.m_battleGrid, null, out _2, _1: true);
								_1._0024El()._0024JZC($"ActorBufActiveCondInNAttRange errCode={_2}");
							}
						}
					}
					return;
				}
			}
			_1._0024El()._0024JZC("ActorBufActiveCondInNAttRange targetSkill is null");
		}
		else
		{
			_1._0024El()._0024JZC("ActorBufActiveCondInNAttRange activeSkill.GetOwner() == buf.GetOwner()");
		}
	}
}
