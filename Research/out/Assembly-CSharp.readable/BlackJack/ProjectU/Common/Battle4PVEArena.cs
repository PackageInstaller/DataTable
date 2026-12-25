using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class Battle4PVEArena : Battle4MultiPlayer
{
	private readonly int _0024yV;

	private readonly bool _0024YV;

	public Battle4PVEArena(int p1, bool p2, IPropertiesCalculaterPool p3 = null)
		: base(BattleType.BattleType_ArenaAttack, p3)
	{
		_0024yV = p1;
		_0024YV = p2;
	}

	protected override BattleCompRebuild _0024lDd(BattleRecord p1, bool p2, bool p3, bool p4, bool p5 = false)
	{
		return new BattleCompRebuildArenaPVE(_0024YV, this, p1, p2, p3, p4, p5);
	}

	protected override BattleCompFightBase _0024aDd()
	{
		return new BattleCompFight4PVEArena(this, m_formationConfirmTimeout);
	}

	public override bool _0024BDd()
	{
		return true;
	}

	protected override BattleCompFormationSetupBase _0024Zdd()
	{
		return new BattleCompFormationSetupPVEArena(this, m_playerTeamInitFormations, _0024YV);
	}

	public override bool _0024kDd()
	{
		return _0024YV;
	}

	public int _0024aZA()
	{
		return _0024yV;
	}
}
