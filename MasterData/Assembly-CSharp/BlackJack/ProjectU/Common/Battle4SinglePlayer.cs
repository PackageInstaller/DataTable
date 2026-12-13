using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class Battle4SinglePlayer : BattleBase
{
	private int _0024lV;

	private int _0024LV;

	public Battle4SinglePlayer(IPropertiesCalculaterPool _1 = null)
		: base(_1)
	{
	}

	protected override bool _0024bCd(BattleInitInfo _1)
	{
		if (m_battleType == BattleType.BattleType_GDTribulation && _1.m_battleParams.Count > 2)
		{
			_0024lV = _1.m_battleParams.get_Item(1);
			_0024LV = _1.m_battleParams.get_Item(2);
		}
		return base._0024bCd(_1);
	}

	protected override BattleCompFormationSetupBase _0024Xcd()
	{
		if (m_battleType == BattleType.BattleType_GDTribulation && _0024LV > 0)
		{
			return new BattleCompFormationSetupGDTribulation(this, m_playerTeamInitFormations, m_formationConfirmTimeout, _0024lV, _0024LV);
		}
		return new BattleCompFormationSetup4SinglePlayer(this, m_playerTeamInitFormations, m_formationConfirmTimeout);
	}

	protected override BattleCompFightBase _0024ycd()
	{
		return new BattleCompFight4PVE(this, m_playerTeamInputTimeout);
	}

	protected override BattleCompParticularBufProvider _0024NCd()
	{
		if (m_battleType == BattleType.BattleType_RiftReview)
		{
			return new BattleCompParticularBufProvider4RiftReview(this, m_attackCampParticularBufInfos, m_defendCampParticularBufInfos);
		}
		return base._0024NCd();
	}

	public override void _0024wDd(bool _1)
	{
		m_compReferee._0024Mad(_1);
	}

	public override bool _0024Zcd()
	{
		return false;
	}
}
