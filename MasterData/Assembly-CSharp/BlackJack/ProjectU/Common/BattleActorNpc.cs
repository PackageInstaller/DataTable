using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.BattlePower;

namespace BlackJack.ProjectU.Common;

public class BattleActorNpc : BattleActorChar, IBattleActorNpc, IBattleActorChar, ICommonActorBasic, ICommonActorBattlePower, IBattleActorBase, IBattleActorUnsfae, ICommonActorPropertiesEntry, IBattleActorTalent, ICommonActorSkill, ICommonActorExtraProperties, IBattleActorBasicCtx, ICommonActorBasicCtx, IBattleActorPropertiesCalc, IPropertiesCalculater, IBattleActorPlainPropertiesEntry, IBattleActorEventPipe, IBattleActorGridCtx, IBattleActorFightCtx, IBattleActorBufContainer, IBattleActorSkill, IBattleActorPassiveSkill, ICommonActorWeapon, IProcessQueue, IBattleActorEventDispatcher, IBattleActorAI, IBattleActorEquip, ICommonActorGodDemon, IBattleActorAttackableTarget, IBattleActorMoveable, IBattleActorSkill4Char, IBattleActorCharGridCtx, IBattleActorAI4Char, IBattleActorCmdExec, IBattleActorCompOpCtx, IBattleActorAction, IBattleActorPerform, IBattleActorShield, IBattleActorManualActionCtx, IBattleActorControl, ICommonActorInnerPower, IBattleActorCountlessTies, IBattleActorCharCtx, IBattleActorSBSectOrgan, IBattleActorExtraHpBar, IBattleActorRider
{
	public BattleActorNpc(ConfigDataCharacterInfo p1)
		: base(p1)
	{
	}

	protected override IBattleActorCompBasicCtx _0024JFC()
	{
		return new BattleActorCompBasicCtx(this, m_sourceType, BattleActorType.Npc, m_actorId);
	}

	public override bool _0024EKC()
	{
		return _0024UI();
	}

	public override IEnumerable<BattleGrid> _0024fKC(Grid2D? p1 = null)
	{
		if (!_0024EKC())
		{
			return EnumerableEmptyRefs.EmptyGrids;
		}
		if (_0024BGC()._0024cYA())
		{
			return m_compMoveable._0024uqC(p1);
		}
		BattleTeamBase battleTeamBase = _0024cGC();
		if (battleTeamBase != null && battleTeamBase._0024biA())
		{
			return m_compMoveable._0024uqC(p1);
		}
		return m_compBufContainer._0024NrC();
	}

	public override bool _0024blC(FightCmdType p1, out int p2)
	{
		switch (p1)
		{
		case FightCmdType.Wait:
		case FightCmdType.CastSkill:
			p2 = 0;
			return true;
		case FightCmdType.CastFaBaoSkill:
			p2 = 1090;
			return false;
		default:
			p2 = 1110;
			return false;
		}
	}

	public override void _0024CFC()
	{
		base._0024CFC();
		_0024DFC();
	}
}
