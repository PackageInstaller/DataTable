using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class BattleCompFormationSetupCutScene : BattleCompFormationSetupBase
{
	public BattleCompFormationSetupCutScene(IBattleCompOwner _1, List<PlayerTeamBattleFormationInfo> _1)
		: base(_1, _1, 0u)
	{
	}

	public override bool _0024Fzc()
	{
		return true;
	}

	public override bool _0024mSC(BattleTeamPlayer _1)
	{
		return true;
	}

	public override bool _0024MSC(BattleTeamPlayer _1)
	{
		return true;
	}

	protected override List<BattleTeamPlayer> _0024nSC()
	{
		return null;
	}

	protected override bool _0024NSC(BattleTeamPlayer _1)
	{
		return true;
	}
}
