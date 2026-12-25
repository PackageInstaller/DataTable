using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class BattleCompFormationSetupCutScene : BattleCompFormationSetupBase
{
	public BattleCompFormationSetupCutScene(IBattleCompOwner p1, List<PlayerTeamBattleFormationInfo> p2)
		: base(p1, p2, 0u)
	{
	}

	public override bool _0024WeC()
	{
		return true;
	}

	public override bool _0024pyC(BattleTeamPlayer p1)
	{
		return true;
	}

	public override bool _0024PyC(BattleTeamPlayer p1)
	{
		return true;
	}

	protected override List<BattleTeamPlayer> _0024qyC()
	{
		return null;
	}

	protected override bool _0024QyC(BattleTeamPlayer p1)
	{
		return true;
	}
}
