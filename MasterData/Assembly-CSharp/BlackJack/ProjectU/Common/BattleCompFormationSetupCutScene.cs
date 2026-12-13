using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class BattleCompFormationSetupCutScene : BattleCompFormationSetupBase
{
	public BattleCompFormationSetupCutScene(IBattleCompOwner _1, List<PlayerTeamBattleFormationInfo> _1)
		: base(_1, _1, 0u)
	{
	}

	public override bool _0024BDC()
	{
		return true;
	}

	public override bool _0024OxC(BattleTeamPlayer _1)
	{
		return true;
	}

	public override bool _0024pxC(BattleTeamPlayer _1)
	{
		return true;
	}

	protected override List<BattleTeamPlayer> _0024PxC()
	{
		return null;
	}

	protected override bool _0024qxC(BattleTeamPlayer _1)
	{
		return true;
	}
}
