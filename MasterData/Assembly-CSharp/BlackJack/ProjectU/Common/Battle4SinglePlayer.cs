using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class Battle4SinglePlayer : BattleBase
{
	private int _0024iV;

	private int _0024IV;

	public Battle4SinglePlayer(IPropertiesCalculaterPool _1 = null)
		: base(_1)
	{
	}

	protected override bool _0024zXC(BattleInitInfo _1)
	{
		if (m_battleType == BattleType.BattleType_GDTribulation && _1.m_battleParams.Count > 2)
		{
			_0024iV = _1.m_battleParams.get_Item(1);
			_0024IV = _1.m_battleParams.get_Item(2);
		}
		return base._0024zXC(_1);
	}

	protected override BattleCompFormationSetupBase _0024VXC()
	{
		if (m_battleType == BattleType.BattleType_GDTribulation && _0024IV > 0)
		{
			return new BattleCompFormationSetupGDTribulation(this, m_playerTeamInitFormations, m_formationConfirmTimeout, _0024iV, _0024IV);
		}
		return new BattleCompFormationSetup4SinglePlayer(this, m_playerTeamInitFormations, m_formationConfirmTimeout);
	}

	protected override BattleCompFightBase _0024wXC()
	{
		return new BattleCompFight4PVE(this, m_playerTeamInputTimeout);
	}

	protected override BattleCompParticularBufProvider _0024LyC()
	{
		if (m_battleType == BattleType.BattleType_RiftReview)
		{
			return new BattleCompParticularBufProvider4RiftReview(this, m_attackCampParticularBufInfos, m_defendCampParticularBufInfos);
		}
		return base._0024LyC();
	}

	public override void _0024uzC(bool _1)
	{
		m_compReferee._0024KVC(_1);
	}

	public override bool _0024XXC()
	{
		return false;
	}
}
