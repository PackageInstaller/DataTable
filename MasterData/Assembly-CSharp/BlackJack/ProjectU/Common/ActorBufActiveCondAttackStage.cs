using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondAttackStage : ActorBufActiveCondWithActionCtx
{
	private readonly int _0024Rg;

	public ActorBufActiveCondAttackStage(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
		_0024Rg = p1.CondParam1;
	}

	public override bool _0024clC(ActorBufBase p1)
	{
		if (!base._0024clC(p1))
		{
			return false;
		}
		FightCtx fightCtx = _0024tj();
		if (_0024Rg == 0)
		{
			return fightCtx.AttackStage == AttackStage.NormalAttackStage_First;
		}
		if (_0024Rg == 1)
		{
			return fightCtx.AttackStage == AttackStage.NormalAttackStage_Double;
		}
		if (_0024Rg == 2)
		{
			if (fightCtx.AttackStage != AttackStage.NormalAttackStage_Fightback)
			{
				return fightCtx.AttackStage == AttackStage.NormalAttackStage_AttackFast;
			}
			return true;
		}
		if (_0024Rg == 3)
		{
			if (fightCtx.AttackStage != AttackStage.NormalAttackStage_ChasingStrike)
			{
				return fightCtx.AttackStage == AttackStage.NormalAttackStage_ChasingStrikeFast;
			}
			return true;
		}
		if (_0024Rg == 4)
		{
			return fightCtx.AttackStage == AttackStage.NormalAttackStage_AttackFast;
		}
		return false;
	}
}
