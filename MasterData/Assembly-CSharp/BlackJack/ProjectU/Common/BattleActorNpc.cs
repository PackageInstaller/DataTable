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

	protected override IBattleActorCompBasicCtx _0024oEC()
	{
		return new BattleActorCompBasicCtx(this, m_sourceType, BattleActorType.Npc, m_actorId);
	}

	public override bool _0024hJC()
	{
		return _0024UI();
	}

	public override IEnumerable<BattleGrid> _0024HJC(Grid2D? _1 = null)
	{
		if (!_0024hJC())
		{
			return EnumerableEmptyRefs.EmptyGrids;
		}
		if (_0024gFC()._0024iyA())
		{
			return m_compMoveable._0024VpC(_1);
		}
		BattleTeamBase battleTeamBase = _0024GFC();
		if (battleTeamBase != null && battleTeamBase._0024MHA())
		{
			return m_compMoveable._0024VpC(_1);
		}
		return m_compBufContainer._0024pqC();
	}

	public override bool _0024DkC(FightCmdType _1, out int _1)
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

	public override void _0024hEC()
	{
		base._0024hEC();
		_0024iEC();
	}
}
