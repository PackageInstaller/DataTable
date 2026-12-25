using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class Battle4SinglePlayer : BattleBase
{
	private int _0024Bw;

	private int _0024cw;

	public Battle4SinglePlayer(IPropertiesCalculaterPool p1 = null)
		: base(p1)
	{
	}

	protected override bool _0024dDd(BattleInitInfo p1)
	{
		if (m_battleType == BattleType.BattleType_GDTribulation && p1.m_battleParams.Count > 2)
		{
			_0024Bw = p1.m_battleParams.get_Item(1);
			_0024cw = p1.m_battleParams.get_Item(2);
		}
		return base._0024dDd(p1);
	}

	protected override BattleCompFormationSetupBase _0024Zdd()
	{
		if (m_battleType == BattleType.BattleType_GDTribulation && _0024cw > 0)
		{
			return new BattleCompFormationSetupGDTribulation(this, m_playerTeamInitFormations, m_formationConfirmTimeout, _0024Bw, _0024cw);
		}
		return new BattleCompFormationSetup4SinglePlayer(this, m_playerTeamInitFormations, m_formationConfirmTimeout);
	}

	protected override BattleCompFightBase _0024aDd()
	{
		return new BattleCompFight4PVE(this, m_playerTeamInputTimeout);
	}

	protected override BattleCompParticularBufProvider _0024PDd()
	{
		if (m_battleType == BattleType.BattleType_RiftReview)
		{
			return new BattleCompParticularBufProvider4RiftReview(this, m_attackCampParticularBufInfos, m_defendCampParticularBufInfos);
		}
		return base._0024PDd();
	}

	public override void _0024yEd(bool p1)
	{
		m_compReferee._0024Nbd(p1);
	}

	public override bool _0024BDd()
	{
		return false;
	}
}
