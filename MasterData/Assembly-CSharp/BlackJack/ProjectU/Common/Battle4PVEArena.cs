using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class Battle4PVEArena : Battle4MultiPlayer
{
	private readonly int _0024HV;

	private readonly bool _0024iV;

	public Battle4PVEArena(int _1, bool _1, IPropertiesCalculaterPool _1 = null)
		: base(BattleType.BattleType_ArenaAttack, _1)
	{
		_0024HV = _1;
		_0024iV = _1;
	}

	protected override BattleCompRebuild _0024jCd(BattleRecord _1, bool _1, bool _1, bool _1, bool _1 = false)
	{
		return new BattleCompRebuildArenaPVE(_0024iV, this, _1, _1, _1, _1, _1);
	}

	protected override BattleCompFightBase _0024ycd()
	{
		return new BattleCompFight4PVEArena(this, m_formationConfirmTimeout);
	}

	public override bool _0024Zcd()
	{
		return true;
	}

	protected override BattleCompFormationSetupBase _0024Xcd()
	{
		return new BattleCompFormationSetupPVEArena(this, m_playerTeamInitFormations, _0024iV);
	}

	public override bool _0024iCd()
	{
		return _0024iV;
	}

	public int _0024VYA()
	{
		return _0024HV;
	}
}
