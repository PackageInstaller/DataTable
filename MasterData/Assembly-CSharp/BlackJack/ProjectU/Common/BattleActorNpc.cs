using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.BattlePower;

namespace BlackJack.ProjectU.Common;

public class BattleActorNpc : BattleActorChar, IBattleActorNpc, IBattleActorChar, ICommonActorBasic, ICommonActorBattlePower, IBattleActorBase, IBattleActorUnsfae, ICommonActorPropertiesEntry, IBattleActorTalent, ICommonActorSkill, ICommonActorExtraProperties, IBattleActorBasicCtx, ICommonActorBasicCtx, IBattleActorPropertiesCalc, IPropertiesCalculater, IBattleActorPlainPropertiesEntry, IBattleActorEventPipe, IBattleActorGridCtx, IBattleActorFightCtx, IBattleActorBufContainer, IBattleActorSkill, IBattleActorPassiveSkill, ICommonActorWeapon, IProcessQueue, IBattleActorEventDispatcher, IBattleActorAI, IBattleActorEquip, ICommonActorGodDemon, IBattleActorAttackableTarget, IBattleActorMoveable, IBattleActorSkill4Char, IBattleActorCharGridCtx, IBattleActorAI4Char, IBattleActorCmdExec, IBattleActorCompOpCtx, IBattleActorAction, IBattleActorPerform, IBattleActorShield, IBattleActorManualActionCtx, IBattleActorControl, ICommonActorInnerPower, IBattleActorCountlessTies, IBattleActorCharCtx, IBattleActorSBSectOrgan, IBattleActorExtraHpBar, IBattleActorRider
{
	public BattleActorNpc(ConfigDataCharacterInfo _1)
		: base(_1)
	{
	}

	protected override IBattleActorCompBasicCtx _0024SaC()
	{
		return new BattleActorCompBasicCtx(this, m_sourceType, BattleActorType.Npc, m_actorId);
	}

	public override bool _0024KfC()
	{
		return _0024UI();
	}

	public override IEnumerable<BattleGrid> _0024lfC(Grid2D? _1 = null)
	{
		if (!_0024KfC())
		{
			return EnumerableEmptyRefs.EmptyGrids;
		}
		if (_0024kbC()._0024GyA())
		{
			return m_compMoveable._0024zKC(_1);
		}
		BattleTeamBase battleTeamBase = _0024KbC();
		if (battleTeamBase != null && battleTeamBase._0024PHA())
		{
			return m_compMoveable._0024zKC(_1);
		}
		return m_compBufContainer._0024SLC();
	}

	public override bool _0024hFC(FightCmdType _1, out int _1)
	{
		switch (_1)
		{
		case FightCmdType.Wait:
		case FightCmdType.CastSkill:
			_1 = 0;
			return true;
		case FightCmdType.CastFaBaoSkill:
			_1 = 1090;
			return false;
		default:
			_1 = 1110;
			return false;
		}
	}

	public override void _0024LaC()
	{
		base._0024LaC();
		_0024MaC();
	}
}
