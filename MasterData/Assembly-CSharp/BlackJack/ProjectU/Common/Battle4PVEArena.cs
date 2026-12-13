using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class Battle4PVEArena : Battle4MultiPlayer
{
	private readonly int _0024EV;

	private readonly bool _0024fV;

	public Battle4PVEArena(int _1, bool _1, IPropertiesCalculaterPool _1 = null)
		: base(BattleType.BattleType_ArenaAttack, _1)
	{
		_0024EV = _1;
		_0024fV = _1;
	}

	protected override BattleCompRebuild _0024hyC(BattleRecord _1, bool _1, bool _1, bool _1, bool _1 = false)
	{
		return new BattleCompRebuildArenaPVE(_0024fV, this, _1, _1, _1, _1, _1);
	}

	protected override BattleCompFightBase _0024wXC()
	{
		return new BattleCompFight4PVEArena(this, m_formationConfirmTimeout);
	}

	public override bool _0024XXC()
	{
		return true;
	}

	protected override BattleCompFormationSetupBase _0024VXC()
	{
		return new BattleCompFormationSetupPVEArena(this, m_playerTeamInitFormations, _0024fV);
	}

	public override bool _0024gyC()
	{
		return _0024fV;
	}

	public int _0024uYA()
	{
		return _0024EV;
	}
}
